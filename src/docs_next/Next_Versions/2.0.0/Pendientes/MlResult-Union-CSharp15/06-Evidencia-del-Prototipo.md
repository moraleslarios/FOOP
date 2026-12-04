# 06 · Evidencia del prototipo

> Parte del [estudio `MlResult<T>` con *unions* de C# 15](README.md).
> **Entorno:** Windows · SDK `11.0.100` · `net11.0` · C# 15 por defecto · `Release` · 2026-11-12.
> **Ubicación:** dos proyectos desechables en `%TEMP%` (`spike-union` y `spike-union2`). **No** están en el repositorio ni en la solución;
> el código esencial se reproduce aquí para poder repetir las pruebas.

---

## Índice

1. [Union declarada con casos envoltorio](#1-union-declarada-con-casos-envoltorio)
2. [El caso T como tipo de la union es incorrecto](#2-el-caso-t-como-tipo-de-la-union-es-incorrecto)
3. [Asignaciones por operación](#3-asignaciones-por-operación)
4. [Operador implícito, extensiones y Task](#4-operador-implícito-extensiones-y-task)
5. [System.Text.Json](#5-systemtextjson)
6. [Jerarquía closed](#6-jerarquía-closed)
7. [PublicApiAnalyzers](#7-publicapianalyzers)
8. [Qué NO se ha probado](#8-qué-no-se-ha-probado)
9. [Cómo repetirlo](#9-cómo-repetirlo)

---

## 1. Union declarada con casos envoltorio

```csharp
public record OkA<T>(T Value);
public record FailA(string Msg);

public union MlA<T>(OkA<T>, FailA)
{
    public bool IsSuccess => this is OkA<T>;
    public bool IsFailure => !IsSuccess;
}

static string Describe(MlA<int> r) => r switch
{
    OkA<int> ok => "Ok " + ok.Value,
    FailA f     => "Fail " + f.Msg,
    null        => "NULL (default)",
};
```

| Comprobación | Resultado |
| --- | --- |
| `MlA<int> a1 = new OkA<int>(5)` | `Ok 5` |
| `MlA<int> a2 = new FailA("boom")` | `Fail boom` |
| `MlA<int> a3 = default` | `NULL (default)` · `a3.Value is null` = `True` |
| `a1.Equals((MlA<int>)new OkA<int>(5))` | `True` (igualdad por `ValueType`) |
| `default.Equals(default)` | `True` |
| `Unsafe.SizeOf<MlA<int>>()` | **8** bytes |

**Conclusión.** La *union* con casos envoltorio es válida, exhaustiva y de 8 bytes; `default` es un **tercer
estado** (`Value` nulo) que el `switch` solo atrapa con la rama `null`.

---

## 2. El caso T como tipo de la union es incorrecto

```csharp
public union MlV<T>(T, FailA);

object raro = new FailA(new[] { "soy un valor valido, no un fallo" });
MlV<object> v = raro;                                  // un ÉXITO cuyo valor es un FailA
v switch { FailA f => "interpretado como FALLO", object o => "valor", null => "null" }
```

| Resultado | Valor |
| --- | --- |
| Salida | `interpretado como FALLO` |

**Conclusión.** Con `T = object` la *union* **no distingue** un valor de un fallo: el patrón de tipo examina el
tipo en tiempo de ejecución. `MlResult<object>` se usa **58 veces** y `MlResult.Empty()` lo devuelve, así que
`union MlResult<T>(T, MlErrorDetails)` **no es válida**. Hay que envolver los casos ([`02`](02-Opciones-de-Diseno.md#1-por-qué-no-vale-la-union-obvia)).

Con `union MlB<T>(T, FailA)` y `T = string` sí funciona (`T:hola` / `Fail:x`), y un `MlB<object>` construido
directamente con un `FailA` tipado se clasifica como fallo: el defecto aparece **solo cuando el valor llega ya
tipado como `object`**, lo que en una librería genérica ocurre con facilidad.

---

## 3. Asignaciones por operación

Medido con `GC.GetAllocatedBytesForCurrentThread()`, 1.000.000 de iteraciones, tras calentamiento,
`ProjectReference` al `Core` real:

```csharp
Console.WriteLine("MlResult<int>.Valid actual  : " + Medir(() => MlResult.Valid(1)));
Console.WriteLine("solo new MlErrorDetails()   : " + Medir(() => new MlErrorDetails()));
Console.WriteLine("union Ok<T> (caja del caso) : " + Medir(() => { MlU<int> x = new OkA<int>(1); return x.Value; }));
```

| Operación | Bytes/op |
| --- | --- |
| `MlResult.Valid(1)` **actual** | **184** |
| de los cuales, solo `new MlErrorDetails()` | **152** |
| `MlResult.Fail<int>(MlError.FromErrorMessage("e"))` **actual** | **392** |
| *Union* con caso `OkA<int>` (24 B) | **24** |
| *Union* con caso `FailA(string[])` | **56** |

**Conclusión.**

- **152 de los 184 B** (83 %) de cada éxito son un `MlErrorDetails` vacío que nadie lee: se elimina **sin *unions***
  (opción C).
- La *union* baja el éxito a **24 B**. El `Fail` de la tabla **no es comparable**: la *union* del prototipo guarda
  un `string[]`, no un `MlErrorDetails`; una *union* real conservaría el coste de `MlErrorDetails`.

---

## 4. Operador implícito, extensiones y Task

```csharp
public union MlC<T>(OkA<T>, FailA)
{
    public static implicit operator MlC<T>(T value) => new OkA<T>(value);
}

MlC<int> c1 = 7;               // operador del usuario  → Ok 7
MlC<int> c2 = new FailA("e");  // conversión de union   → Fail e
```

| Comprobación | Resultado |
| --- | --- |
| `T → MlC<T>` por operador del usuario + conversión de *union* a la vez | ✅ `Ok 7` / `Fail e` |
| Extensión `Task<MlA<TA>>.MapAsync<TA,TB>` con `switch` exhaustivo | ✅ `Ok 6` |
| `Task<MlA<int>>` | ✅ |

**No se probaron** los otros 8 operadores implícitos de `MlResult<T>` (ver [§8](#8-qué-no-se-ha-probado)).

---

## 5. System.Text.Json

| Entrada | Salida |
| --- | --- |
| `JsonSerializer.Serialize(MlA<int>(OkA<int>(5)))` | `{"Value":5}` |
| *union* de clase personalizada con `OkA<int>(1)` | `{"Value":1}` |
| `Deserialize<MlA<int>>("{\"Value\":{\"Value\":5}}")` | **`JsonException`**: *JSON value type 'Object' is ambiguous for union type `MlA`1[System.Int32]` because multiple case types can use this value type. Specify a custom type classifier…* |

**Conclusión.** El serializador escribe **solo el contenido del caso activo**, sin envoltorio ni discriminador, y
**no puede deserializar** una *union* cuyos casos son objetos sin un clasificador. Un `MlResult` persistido o
transportado cambia de forma (ruptura silenciosa **RA-7**). La documentación indica que
`[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]` resuelve el caso estructural; **no se
ha probado**.

---

## 6. Jerarquía closed

```csharp
public closed record MlH<T>
{
    public static MlH<T> From(T v) => new OkH<T>(v);
    public static implicit operator MlH<T>(T v) => new OkH<T>(v);
}
public sealed record OkH<T>(T Value)    : MlH<T>;
public sealed record FailH<T>(string Msg) : MlH<T>;

static string DescribeH(MlH<int> r) => r switch
{
    OkH<int> o   => "Ok " + o.Value,
    FailH<int> f => "Fail " + f.Msg,        // sin rama default ni aviso
};
```

| Comprobación | Resultado |
| --- | --- |
| `switch` sobre los dos casos **sin `default`** | ✅ compila sin avisos · `Ok 9` / `Fail err` |
| `new OkH<int>(9) == h1` | ✅ `True` (igualdad de `record` conservada) |
| `MlH<int>? hn = null; hn is null` | ✅ `True` (sigue siendo una referencia) |
| Operador implícito `T → MlH<T>` | ✅ `Ok 11` |
| `closed abstract record …` | ❌ error del compilador: **`closed` ya es abstracta**; el prototipo se corrigió a `closed record` |

---

## 7. PublicApiAnalyzers

`Microsoft.CodeAnalysis.PublicApiAnalyzers` **5.6.0** (la versión del repositorio) sobre una *union* pública:

| Símbolo informado (`RS0016`) |
| --- |
| `MlU<T>` |
| `MlU<T>.MlU(OkA<T>! value) -> void` |
| `MlU<T>.MlU(FailA! value) -> void` |
| `MlU<T>.Value.get -> object?` |
| **`MlU<T>.MlU() -> void`** (constructor sin parámetros público: crea el estado `default`) |

**Conclusión.** El analizador **entiende** los tipos *union* (no falla ni los ignora) y trata sus miembros generados
como API pública. Una *union* añade a `PublicAPI.Unshipped.txt` un constructor por caso, `Value` y el
constructor vacío.

---

## 8. Qué NO se ha probado

| Pendiente | Por qué importa | Se cubre en |
| --- | --- | --- |
| Los **8 operadores implícitos** distintos de `T` (`MlErrorDetails`, `List<MlError>`, `MlError[]`, `MlError`, 4 tuplas) junto a la conversión de *union* | Pueden crear ambigüedad (`CS0121`) | MU-01 |
| `MlResultCompilationTests` con la nueva representación | Exigen `CS0457`/`CS0121` exactos | MU-01 |
| FluentAssertions `BeEquivalentTo`, Moq `ReturnsAsync`, Mapster, EF Core con la nueva representación | Compatibilidad con herramientas de terceros | MU-01 (criterio G-4) |
| `[JsonUnion]` + `JsonUnionTypeStructuralClassifier` y `InferClosedTypePolymorphism` con tipos genéricos | Forma del JSON | MU-B5 / MU-A5 |
| *Union* personalizada sin *boxing* (A2) | Es la única opción de **0 B** | MU-A11 |
| `MlErrorDetails` compartido (opción C): coste final y mutabilidad de `Metadata` | Valor de la mejora sin ruptura | MU-C1 |
| Compilar `Core` y los otros 13 proyectos con la nueva representación | Es lo que determina el coste real de A | MU-01 (criterio G-1) |

---

## 9. Cómo repetirlo

```powershell
# 1) Crear una carpeta fuera del repositorio y un proyecto net11.0
dotnet new console -n spike-union -f net11.0
# 2) Pegar los fragmentos de las secciones 1, 2, 4 y 6 en Program.cs
dotnet run -c Release
# 3) Para las asignaciones: añadir un ProjectReference a
#    src/MoralesLarios.OOFP.Core/MoralesLarios.OOFP.Core.csproj y pegar la sección 3.
#    Para la comprobación de PublicApiAnalyzers, añadir el paquete 5.6.0 con PrivateAssets="all"
#    y dos ficheros PublicAPI.Shipped.txt / PublicAPI.Unshipped.txt (con `#nullable enable`) como AdditionalFiles.
```

> ⚠️ Si el prototipo vive **dentro** de `src/`, heredará `Directory.Build.props` y `Directory.Packages.props`
> (gestión central de paquetes: un `PackageReference` con `Version` fallaría): crearlo **fuera** del repositorio.
