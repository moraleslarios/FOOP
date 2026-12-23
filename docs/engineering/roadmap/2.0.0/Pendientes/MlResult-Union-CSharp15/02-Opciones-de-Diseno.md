# 02 · Opciones de diseño

> Parte del [estudio `MlResult<T>` con *unions* de C# 15](README.md).
> Leyenda de verificación: ✅ comprobado con el prototipo · 🔶 deducido de la documentación, **sin prototipar** (lo cubre el spike de la fase 0).

---

## Índice

1. [Por qué no vale la *union* «obvia»](#1-por-qué-no-vale-la-union-obvia)
2. [Opción C · mejora sin *unions*](#2-opción-c--mejora-sin-unions)
3. [Opción B · jerarquía `closed`](#3-opción-b--jerarquía-closed)
4. [Opción A1 · *union* declarada](#4-opción-a1--union-declarada)
5. [Opción A2 · *union* personalizada sin *boxing*](#5-opción-a2--union-personalizada-sin-boxing)
6. [Opción D · *union* personalizada de clase (descartada)](#6-opción-d--union-personalizada-de-clase-descartada)
7. [Mapeo miembro a miembro](#7-mapeo-miembro-a-miembro)
8. [Comparativa de semántica](#8-comparativa-de-semántica)

---

## 1. Por qué no vale la *union* «obvia»

La traducción literal del tipo actual es:

```csharp
public union MlResult<T>(T, MlErrorDetails);   // ❌ NO usar
```

Es **incorrecta** por dos motivos. El primero está **comprobado** en el prototipo
([`06`](06-Evidencia-del-Prototipo.md#2-el-caso-t-como-tipo-de-la-union-es-incorrecto)); el segundo se **deduce**
de la definición (dos casos del mismo tipo):

| Problema | Ejemplo | Resultado |
| --- | --- | --- |
| ✅ **`T = object`** (hay **58** usos de `MlResult<object>`, y `MlResult.Empty()` lo devuelve) | `MlResult<object> r = (object)new MlErrorDetails(...)` | el `switch` lo interpreta como **fallo**, aunque el llamante quería un **éxito** cuyo valor es un `MlErrorDetails` (en el prototipo, con un tipo de error equivalente) |
| 🔶 **`T = MlErrorDetails`** | `MlResult<MlErrorDetails>` | los dos casos son el mismo tipo: **no se puede distinguir** éxito de fallo |

> 🔑 Una *union* de **tipos** (no «etiquetada») no distingue casos que comparten tipo. Para modelar éxito/fallo hay
> que **envolver** cada caso en su propio tipo. Es la misma conclusión de la especificación: *«"Discriminated
> unions" can be expressed in terms of "type unions" by using fresh type declarations as case types»*.

Los casos envoltorio propuestos (decisión **D-05**):

```csharp
public sealed record MlValid<T>(T Value);
public sealed record MlFailed(MlErrorDetails Details);      // sin T: un fallo no transporta valor
```

---

## 2. Opción C · mejora sin *unions*

**Idea.** Mantener `record MlResult<T>` tal cual y atacar el único coste medible: el `MlErrorDetails` que se
construye en cada éxito.

```csharp
internal MlResult(T t) => (SuccessValue, FailureDetails, IsSuccess)
                        = (t, MlErrorDetails.EmptyShared, true);   // en vez de new MlErrorDetails()
```

| Requisito | Detalle |
| --- | --- |
| `MlErrorDetails.EmptyShared` | instancia **inmutable** (sin `Errors` ni `Metadata` mutables expuestos). **Hay que verificar** si `MlErrorDetails.Metadata` (`Dictionary<string, object>`) es mutable: si lo es, compartirlo permitiría que un consumidor lo contamine para **todos** los éxitos. |
| Alternativa | `FailureDetails` perezoso: `null` en éxito y `new()` solo si alguien lo lee (rompe el contrato de no nulidad si se expone). |
| Resultado esperado | de **184 B** a **~32 B** por éxito (el objeto `MlResult` solo). |
| Rupturas | **Ninguna** si nadie muta `FailureDetails` de un éxito (es `internal protected` y `MlResult` no tiene derivados). |

🔶 El valor exacto tras el cambio **no está medido** (se midió el estado actual y el coste de `new MlErrorDetails()`).

---

## 3. Opción B · jerarquía `closed`

**Idea.** Conservar `MlResult<T>` como **clase** (referencia, `null`, igualdad, firmas de las ≈ 1.123 extensiones) y
cerrar su jerarquía en dos casos.

```csharp
public closed record MlResult<T>
{
    public abstract bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public static MlResult<T> Valid(T t)               => new MlValid<T>(t);
    public static MlResult<T> Fail(MlError error)      => new MlFailed<T>(MlErrorDetails.FromError(error));
    public static implicit operator MlResult<T>(T t)   => Valid(t);          // ✅ coexiste con closed
    // … resto de fábricas y operadores implícitos, sin cambios de firma …
}

public sealed record MlValid<T>(T Value)               : MlResult<T> { public override bool IsSuccess => true;  }
public sealed record MlFailed<T>(MlErrorDetails Details): MlResult<T> { public override bool IsSuccess => false; }
```

| Rasgo | Resultado |
| --- | --- |
| **Exhaustividad** ✅ | `r switch { MlValid<int> v => …, MlFailed<int> f => … }` **sin `default`** y sin aviso. Verificado. |
| **`null`** ✅ | `MlResult<int>? x = null; x is null` sigue funcionando: sigue siendo una referencia. |
| **Igualdad** ✅ | `new MlValid<int>(9) == r` es `true`: la igualdad de `record` se conserva. |
| **Estados ilegales** | Desaparecen: `MlValid<T>` no tiene `FailureDetails` y `MlFailed<T>` no tiene `SuccessValue`. Los `init` públicos de `IsSuccess`/`SuccessValue`/`FailureDetails` se retiran. |
| **`MlFailed<T>` lleva `T`** | Por la regla *«todos los parámetros de tipo de la derivada deben usarse en la base»*, el caso de fallo **no puede** ser no genérico. Cada `Map` sobre un fallo ya hoy crea un `MlResult<TResult>` nuevo, así que **no empeora**. |
| **Asignación** | `MlValid<int>`: **24 B** (medido con el equivalente `OkA<int>`). `MlFailed<T>`: el `MlErrorDetails` + 24 B. |
| **JSON** 🔶 | `[JsonPolymorphic(InferClosedTypePolymorphism = true)]` da discriminadores deterministas, incluidas las especializaciones genéricas (documentado; **sin prototipar** con `MlValid<T>`). |
| **Reflexión** | `result.GetType() == typeof(MlResult<T>)` pasa a ser **falso** (el tipo en tiempo de ejecución es `MlValid<T>`/`MlFailed<T>`). La reflexión por nombre de `SuccessValue` ([`MlResultConversions.cs:1109`](../../../../../../src/MoralesLarios.OOFP.Core/Types/MlResultConversions.cs)) hay que rehacerla. |
| **Superficie pública** | Aparecen **2 tipos públicos nuevos** (`MlValid<T>`, `MlFailed<T>`) y `MlResult<T>` pasa a ser `abstract` (implícito en `closed`). Los constructores ya eran `internal`: nadie podía instanciarla ni derivarla desde fuera. |
| **Evolución** | Añadir un tercer caso (p. ej. `MlPending<T>`) **romperá** los `switch` exhaustivos de los consumidores. Es una decisión consciente de contrato. |

---

## 4. Opción A1 · *union* declarada

```csharp
public union MlResult<T>(MlValid<T>, MlFailed)
{
    public bool IsSuccess => this is MlValid<T>;
    public bool IsFailure => !IsSuccess;                    // ⚠️ true también en default → ver D-03

    public static MlResult<T> Valid(T t)           => new MlValid<T>(t);
    public static MlResult<T> Fail(MlError error)  => new MlFailed(MlErrorDetails.FromError(error));

    public static implicit operator MlResult<T>(T t) => new MlValid<T>(t);   // ✅ prioridad sobre la conversión de union
}
```

| Rasgo | Resultado |
| --- | --- |
| **Tipo** | `struct` de **8 bytes** (un solo `object?`) ✅ (`Unsafe.SizeOf` = 8). |
| **Exhaustividad** ✅ | `switch` sobre `MlValid<T>`, `MlFailed` y **`null`** (el `default`). |
| **`default`** ✅ | `default(MlResult<int>)` tiene `Value == null`; el `switch` cae en la rama `null`. **El compilador no avisa** si falta, porque ningún caso es anulable. Es un **tercer estado** que hoy no existe. |
| **Igualdad** ✅ | `Equals` funciona (`ValueType.Equals` → `Value.Equals`), pero **desaparecen `==` y `!=`** (hoy son del `record`): el código `a == b` deja de compilar (`CS0019`). |
| **Operadores implícitos** | ✅ el de `T` coexiste con la conversión de *union* y tiene prioridad. 🔶 Los otros **8** (`MlErrorDetails`, `List<MlError>`, `MlError[]`, `MlError`, 4 tuplas) **no se han prototipado**. |
| **Asignación** | `MlValid<T>`: **24 B** (el caso se empaqueta); la *union* en sí es un `struct` de 8 B. |
| **`PublicApiAnalyzers` 5.6.0** ✅ | Entiende la *union*: informa `RS0016` del tipo, de un constructor por caso, de `Value.get -> object?` y de un **constructor sin parámetros público** (`MlResult<T>.MlResult() -> void`). Ese constructor permite `new MlResult<int>()` (el estado `default`) desde fuera. |
| **`MlResult<T>?`** | Pasa a `Nullable<MlResult<T>>`: **ruptura** en `FailIfEmpty` y `EmptyToFailed`. |
| **`with`, `EqualityContract`, `<Clone>$`, `PrintMembers`** | Desaparecen (no hay `record`). No hay usos de `with` sobre `MlResult` en el código. |

---

## 5. Opción A2 · *union* personalizada sin *boxing*

🔶 **No prototipada.** Una `struct` propia con `[Union]` que guarda el valor en su campo tipado y expone
`HasValue` y `TryGetValue(out T)`/`TryGetValue(out MlErrorDetails)`: el compilador usa esos métodos en lugar de
`Value`, de modo que el éxito **no** asigna nada en el montículo.

```csharp
[System.Runtime.CompilerServices.Union]
public readonly struct MlResult<T> : MlResult<T>.IUnionMembers
{
    private readonly T?             _value;
    private readonly MlErrorDetails? _failure;     // null ⇒ éxito (o default, ver D-03)
    private readonly bool           _isSuccess;

    public interface IUnionMembers
    {
        static MlResult<T> Create(MlValid<T> v)  => /* … */;
        static MlResult<T> Create(MlFailed   f)  => /* … */;
        object? Value { get; }
        bool HasValue { get; }
        bool TryGetValue(out MlValid<T> value);
        bool TryGetValue(out MlFailed   value);
    }
    // …
}
```

| Rasgo | Resultado |
| --- | --- |
| **Éxito sin asignaciones** | Si los casos son `struct` (`readonly record struct MlValid<T>`), el `TryGetValue` los devuelve por valor: **0 B** por éxito (frente a 184 B hoy). |
| **Obligaciones de *bien formado*** | *Soundness*, *stability*, *creation equivalence* y *access pattern consistency* ([`01`](01-Contexto-y-Medicion.md#11--tipos-union)): si se incumplen, los patrones se comportan de forma errática y **el compilador no avisa**. |
| **Tamaño** | `sizeof(T) + 8 + 1` con relleno: copiar un `MlResult<BigStruct>` pasa a costar. |
| **`Value`** | Sigue devolviendo `object?`: acceder a él **empaqueta**; el rendimiento depende de que los consumidores usen patrones (que llaman a `TryGetValue`) y no `Value`. |
| **Coste** | El más alto: es código de **infraestructura** delicado que sostener durante toda la vida de la librería. |

---

## 6. Opción D · *union* personalizada de clase (descartada)

`[Union] sealed class MlResult<T> : IUnion` con `object? Value`: mantiene la semántica de referencia, pero:

- pierde el tipado de `T` (todo pasa por `object?`),
- añade una **segunda asignación** (el contenedor + el caso),
- su patrón `null` es **ambiguo** (coincide con la referencia nula **y** con un `Value` nulo), lo que la propia
  especificación califica de confuso y produce avisos `CS8655` desconcertantes,
- una clase derivada de una *union* de clase **hereda** la condición de *union* con un conjunto de casos distinto.

`closed` (opción B) cubre mejor el mismo objetivo.

---

## 7. Mapeo miembro a miembro

| Miembro actual | Opción C | Opción B (`closed`) | Opción A1/A2 (*union*) |
| --- | --- | --- | --- |
| `bool IsSuccess { get; init; }` | igual | `abstract bool IsSuccess { get; }` (sin `init`) | propiedad calculada `this is MlValid<T>` |
| `bool IsFailure` | igual | igual | calculada; **`true` también en `default`** |
| `T SuccessValue` (`internal protected`) | igual | `MlValid<T>.Value` (el acceso interno se hace por patrón) | `MlValid<T>.Value` |
| `MlErrorDetails FailureDetails` (`internal protected`) | igual (compartido en éxito) | `MlFailed<T>.Details` | `MlFailed.Details` |
| `Valid(T)`, `Fail(...)` ×10, `ValidAsync`, `FailAsync` ×10 | igual | igual (cambia el cuerpo) | igual (cambia el cuerpo) |
| Operadores implícitos ×9 | igual | igual | 🔶 deben convivir con la conversión de *union* |
| `Discard` / `_` (`new(default!)`) | igual | `MlValid<T>(default!)` | `new MlValid<T>(default!)` |
| `TryGetValue(out T)` / `TryGetErrors(out …)` | igual | por patrón | por patrón o `TryGetValue` del acceso sin *boxing* |
| `==`, `!=`, `Equals`, `GetHashCode` | igual | **igual** (de `record`) | `Equals` por `ValueType`; **`==`/`!=` retirados** |
| `ToString()` (vía `Match`) | igual | igual | igual |
| `EqualityContract`, `<Clone>$`, `PrintMembers` | igual | de cada caso | **desaparecen** |
| `with { … }` | igual | de cada caso | **desaparece** |
| `MlResult<T>?` | referencia anulable | referencia anulable | **`Nullable<struct>`** |
| `null` (como «sin resultado») | válido | válido | **no existe**; es `default` |

---

## 8. Comparativa de semántica

| Cuestión | Hoy (`record`) | C | B (`closed`) | A1 (*union* decl.) | A2 (personalizada) |
| --- | --- | --- | --- | --- | --- |
| Tipo | clase | clase | clase | **struct** | **struct** |
| Estados ilegales representables | sí (`with`/`init`) | sí | **no** | **no** | **no** |
| Estado «no inicializado» | `null` | `null` | `null` | **`default`** (silencioso) | **`default`** (a definir) |
| `switch` exhaustivo del compilador | no | no | **sí** | **sí** | **sí** |
| Firma de las ≈ 1.123 extensiones | — | igual | **igual** | igual (compila distinto) | igual |
| `==` / `!=` | sí | sí | sí | **no** | a definir |
| Bytes por éxito | 184 | ~32 | ~24 | ~24 + 8 (struct) | **0** |
| Superficie pública nueva | — | `EmptyShared` | `MlValid<T>`, `MlFailed<T>` | `MlValid<T>`, `MlFailed` | `MlValid<T>`, `MlFailed`, `IUnionMembers` |
| Complejidad de mantenimiento | baja | baja | **baja** | media | **alta** |
