# 01 · Contexto y medición

> Parte del [estudio `MlResult<T>` con *unions* de C# 15](README.md).
> **Fecha:** 2026-11-12 · **SDK:** `11.0.100` · **Destino:** `net11.0` (único *target framework* de la solución)

---

## Índice

1. [Qué ofrece C# 15](#1-qué-ofrece-c-15)
2. [Estado actual de MlResult (medido)](#2-estado-actual-de-mlresult-medido)
3. [Fuentes y skills utilizadas](#3-fuentes-y-skills-utilizadas)

---

## 1. Qué ofrece C# 15

Verificado en Microsoft Learn (*What's new in C# 15*, *Union types*, especificación `unions` y
`closed-hierarchies`, *Compiler breaking changes since C# 14* y *What's new in .NET libraries for .NET 11*).
`union` y `closed` **no** requieren `LangVersion=preview` y el SDK 11.0.100 los compila.

### 1.1 · Tipos *union*

```csharp
public union Pet(Cat, Dog, Bird);
```

| Característica | Comportamiento |
| --- | --- |
| **Qué genera el compilador** | Un **`struct`** marcado con `[Union]` que implementa `IUnion`, con **un constructor público por caso** y una propiedad `public object? Value { get; }`. |
| **Almacenamiento** | **Un único campo `object?`.** Los casos que son tipos valor (`int`, `struct`) se **empaquetan (*boxing*)**. |
| **Conversiones** | Conversión implícita desde **cada caso** hacia la *union*. Un operador implícito escrito por el usuario **tiene prioridad** sobre la conversión de *union*. Una conversión de *union* **no es una conversión implícita estándar**: no puede encadenarse con otra definida por el usuario. |
| **Pattern matching** | Un patrón de tipo sobre una *union* **desenvuelve** su contenido: `pet is Dog d` examina `pet.Value`. `var`, `_`, patrones posicionales y de propiedad **sin tipo**, y patrones de lista **no** desenvuelven. |
| **Exhaustividad** | Un `switch` que cubre todos los casos es exhaustivo **sin rama `_`**. Añadir un caso nuevo produce **aviso** (CS8509) en cada `switch` consumidor. |
| **`null`** | Una *union* `struct` por defecto (`default`) contiene `Value == null`. Si **ningún** caso es anulable, el compilador asume por defecto «no nulo» y **no avisa** de que falta la rama `null`: el `switch` lanzaría `SwitchExpressionException`. |
| **Miembros en el cuerpo** | Se permiten métodos, propiedades calculadas y constructores que deleguen con `this(...)`. **No** se permiten campos de instancia, propiedades automáticas ni constructores públicos de un parámetro. |
| **`record`** | `record union` **no existe**: una *union* declarada es un `struct` plano, **sin igualdad, clonación ni deconstrucción propias** (la igualdad por defecto es la de `ValueType`). |
| **Uniones personalizadas** | Cualquier `class` o `struct` con `[Union]` que siga el *patrón básico* (un constructor público de un parámetro por caso + `Value`) es una *union*. Con `HasValue` y `TryGetValue(out T)` por caso se obtiene **acceso sin *boxing***. Un proveedor `IUnionMembers` permite constructores privados y fábricas. |
| **Genéricas** | Permitidas: `union Option<T>(None, Some<T>)`. Un parámetro de tipo **nunca** es una *union*, ni siquiera acotado a una. |
| **Palabras clave contextuales** | `union` y `closed` son contextuales en declaraciones de tipo. Un tipo del consumidor llamado `union` o `closed` debe escaparse con `@`. |

### 1.2 · Jerarquías cerradas (`closed`)

```csharp
public closed record class GateState;
public record class Closed : GateState;
public record class Open(float Percent) : GateState;
```

| Característica | Comportamiento |
| --- | --- |
| **Regla** | Una clase `closed` solo puede ser derivada **directamente** dentro de **su propio ensamblado**. |
| **Implícitamente `abstract`** | Un `closed` explícitamente `abstract` o `sealed` es **error**. |
| **Exhaustividad** | Un `switch` que cubre todos los descendientes directos es exhaustivo sin `default`. Una clase derivada **no** es `closed` salvo que se declare. |
| **Genéricos** | Una clase genérica que deriva de una `closed` debe **usar todos sus parámetros de tipo** en la base (`MlFailed<T> : MlResult<T>` es válido; `MlFailed : MlResult<T>` con `T` libre no lo es). |
| **Coste de evolución** | Según la propia especificación (*Drawbacks*), **añadir un descendiente a una clase `closed` ya publicada puede ser un cambio de ruptura**. |
| **`System.Text.Json` 11** | `InferClosedTypePolymorphism` deduce los tipos derivados (incluidas las especializaciones genéricas) y asigna **discriminadores deterministas**. |

### 1.3 · `System.Text.Json` de .NET 11 con *unions*

| Estado de la *union* | JSON |
| --- | --- |
| Caso `string` con `"hola"` | `"hola"` |
| Caso `int` con `42` | `42` |
| *Union* `struct` por defecto | `null` |
| Caso `record` | el contenido del `record`, **sin envoltorio ni discriminador** |

La **deserialización** elige el caso por el tipo de *token* JSON; dos casos `object` son ambiguos y exigen
`[JsonUnion(TypeClassifier = …)]` (hay un `JsonUnionTypeStructuralClassifier` integrado) o un clasificador propio.
**Comprobado en el prototipo:** sin clasificador, deserializar lanza
`JsonException: JSON value type 'Object' is ambiguous for union type …`.

### 1.4 · Cambios de ruptura del compilador relevantes

De *Compiler breaking changes since C# 14* (hasta .NET 11 GA) los únicos que pueden afectar a esta librería:

| Cambio | ¿Afecta? |
| --- | --- |
| `union` y `closed` pasan a palabras clave contextuales | **No hoy:** la solución ya compila en C# 15 con 0 errores. **Sí** a consumidores con tipos llamados así. |
| `with(...)` en expresiones de colección | No (no se usa `with` como método). |
| Resto (`ref readonly`, `nameof(this.)`, punteros, `safe`) | No. |

---

## 2. Estado actual de MlResult (medido)

### 2.1 · Declaración

[`MlResult.cs`](../../../../../../src/MoralesLarios.OOFP.Core/Types/MlResult.cs) (488 líneas):

```csharp
public partial record MlResult<T>
{
    internal protected T              SuccessValue   { get; init; }
    internal protected MlErrorDetails FailureDetails { get; init; }
    public bool IsSuccess { get; init; }
    public bool IsFailure => !IsSuccess;
    // 4 constructores internos · 10 fábricas Fail · 10 FailAsync · Valid/ValidAsync
    // 9 operadores implícitos · ToString() vía Match
}
```

| Rasgo | Valor | Consecuencia para una *union* |
| --- | --- | --- |
| Tipo | `record` de **referencia** | Una *union* declarada es un `struct`: cambia la semántica de `null`, `==` y copia. |
| Estado | **3 campos** (`SuccessValue`, `FailureDetails`, `IsSuccess`) para **2 estados válidos** | Una *union* representa solo los estados válidos. |
| **Setters `init` públicos** | `IsSuccess.init`, `SuccessValue.init`, `FailureDetails.init` figuran en `PublicAPI.Unshipped.txt` | Hoy `r with { IsSuccess = true }` permite **construir estados ilegales**. Una *union* o una jerarquía `closed` lo impiden. |
| Éxito | construye `new MlErrorDetails()` en **cada** `Valid` | **152 B** de los **184 B** por éxito (medido). |
| Operadores implícitos | 9 (`T`, `MlErrorDetails`, `List<MlError>`, `MlError[]`, `MlError`, 4 tuplas) | Deben convivir con las conversiones de *union*. |
| Igualdad | la del `record` (`==`, `!=`, `Equals`, `EqualityContract`, `<Clone>$`) | Una *union* declarada la pierde. |

### 2.2 · Superficie y uso

| Medida | Valor |
| --- | --- |
| Ficheros `.cs` en `Core` | **48** (38.219 líneas) |
| Ficheros `Types/MlResult*.cs` | **20** (Bind 12.799 líneas · Map 8.379 · Tap 2.251 · Several 1.652 · Conversions 1.342 …) |
| Líneas de `Core/PublicAPI.Unshipped.txt` | **2.215**, de ellas **1.950** mencionan `MlResult<` y **1.342** `Task<MlResult<` |
| Miembros propios de `MlResult<T>` en `PublicAPI` | **54** (12 de instancia, 3 *overrides*, 35 estáticos, 4 de `record`) |
| Métodos de extensión sobre `MlResult<T>` / `Task<MlResult<T>>` | **≈ 1.123** en 13 ficheros (43 son puentes `[Obsolete]`) |
| Usos de `MlResult<` en producción, **Core** | **5.182** en 28 ficheros |
| Usos de `MlResult<` en producción, **resto** | **1.964** en 147 ficheros |
| Usos de `Task<MlResult<` en producción | **3.487** en 77 ficheros |
| Usos de `MlResult<` en pruebas | **1.604** en 66 ficheros (1.814 pruebas en total) |
| `MlResult<object>` / `MlResult<EmptyValue>` | **58** en 5 ficheros / **54** en 7 ficheros |
| Proyectos que referencian `Core` directamente | **14 de 36** (el resto, de forma transitiva) |
| Documentación (`.md`, sin `docs_next`) que menciona `MlResult` | **3.927** apariciones en 74 ficheros |

### 2.3 · Lo bien encapsulado y lo que no

| Aspecto | Hallazgo |
| --- | --- |
| ✅ **Representación interna** | `SuccessValue` aparece en solo **7 ficheros** (33 usos) y `FailureDetails` en **5** (18 usos). **Todo** el código funcional (Bind, Map, Tap…) pasa por `Match`: sus primitivas están en [`MlResultMatchExtensions.cs`](../../../../../../src/MoralesLarios.OOFP.Core/Types/MlResultMatchExtensions.cs) (líneas 42-171). Cambiar la representación **no obliga a reescribir** las 1.123 extensiones. |
| ✅ **Red de seguridad** | Existen [`MlResultLawsTests`](../../../../../../src/MoralesLarios.OOFP.Core.Tests.Unit/Types/MlResultLawsTests.cs) (leyes de functor y mónada) y 1.814 pruebas. |
| ⚠️ **Reflexión** | [`MlResultConversions.cs:1109-1115`](../../../../../../src/MoralesLarios.OOFP.Core/Types/MlResultConversions.cs) localiza por **nombre** la propiedad `SuccessValue` (`nameof(MlResult<object>.SuccessValue)` + `GetProperties`) para extraer un valor desde un `object`. Cualquier cambio de representación la rompe **en tiempo de ejecución**. |
| ⚠️ **Resultados anulables** | `FailIfEmpty` y el puente `EmptyToFailed` devuelven `MlResult<IEnumerable<T>>?` (`null` = «no hay fallo»). Con un `struct` el `?` pasa a `Nullable<T>`. |
| ⚠️ **Tolerancia a `null`** | [`MlResultMapExtensions.cs:7616` y `7639`](../../../../../../src/MoralesLarios.OOFP.Core/Types/MlResultMapExtensions.cs) comprueban `partialResult is null` cuando un delegado de usuario devuelve `null`. Con un `struct` el caso equivalente es `default`. |
| ⚠️ **Pruebas de compilación** | [`MlResultCompilationTests`](../../../../../../src/MoralesLarios.OOFP.Core.Tests.Unit/Types/MlResultCompilationTests.cs) compila fragmentos con Roslyn y exige los diagnósticos `CS0457` y `CS0121` (ambigüedad de conversiones implícitas). **Su resultado cambia** con las conversiones de *union*. |
| ⚠️ **Aserciones estructurales** | Las pruebas usan `result.Should().BeEquivalentTo(expected)` (FluentAssertions) en decenas de sitios; hoy solo compara las **propiedades públicas** (`IsSuccess`, `IsFailure`), así que **cambia lo que verifican** con otra representación. |
| ✅ **Serialización** | **No** hay serialización directa de `MlResult` en el código; el riesgo de JSON afecta solo a consumidores. |

### 2.4 · Coste de asignación medido

Prototipo [`06-Evidencia-del-Prototipo.md`](06-Evidencia-del-Prototipo.md#3-asignaciones-por-operación),
`Release`, 1.000.000 de iteraciones:

| Operación | Bytes por operación |
| --- | --- |
| `MlResult.Valid(1)` **actual** | **184** |
| de los cuales, solo `new MlErrorDetails()` | **152** |
| `MlResult.Fail<int>(error)` **actual** | **392** |
| *Union*/`closed` con caso `OkA<int>` | **24** |

> 🔑 El 83 % del coste de un éxito es un objeto que **nadie lee** en la ruta de éxito. Eso se arregla sin
> *unions* (opción C).

---

## 3. Fuentes y skills utilizadas

| Fuente | Uso |
| --- | --- |
| [*What's new in C# 15*](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15) | Panorama de `union`, `closed` y el resto de novedades |
| [*Union types*](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union) | Sintaxis, conversiones, patrones, exhaustividad, `null`, uniones personalizadas |
| [Especificación `unions`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/unions) | Reglas formales, cuestiones abiertas (clases como *union*, prioridad de conversiones) |
| [Especificación `closed-hierarchies`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/closed-hierarchies) | Restricción de ensamblado, parámetros de tipo, exhaustividad, coste de evolución |
| [*Compiler breaking changes since C# 14*](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/breaking-changes/compiler%20breaking%20changes%20-%20dotnet%2011) | Palabras clave contextuales y demás cambios |
| [*What's new in .NET libraries for .NET 11*](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries) | Serialización de *unions* y `InferClosedTypePolymorphism` en `System.Text.Json` |
| **Prototipo propio** | Comprobación empírica en SDK 11.0.100 ([`06`](06-Evidencia-del-Prototipo.md)) |

**Sobre las *skills* instaladas.** El *plugin* `dotnet11` de las *skills* globales contiene solo
`process-api-net11` y `system-text-json-net11`. **Ninguna cubre *unions* ni `closed`**; por eso el estudio se
apoya en la documentación oficial y en el prototipo. De ellas, solo `system-text-json-net11` es pertinente
(requisito de SDK 11 y API de `JsonSerializerOptions`); la regla de «ejecutar el ejemplo en `net11.0` antes de
afirmar» se ha seguido para todas las afirmaciones del documento [`06`](06-Evidencia-del-Prototipo.md).
