# 03 · Ventajas e inconvenientes

> Parte del [estudio `MlResult<T>` con *unions* de C# 15](README.md).
> **Opciones** (ver [`02`](02-Opciones-de-Diseno.md)): **C** mejora sin *unions* · **B** jerarquía `closed` · **A1** *union* declarada · **A2** *union* personalizada sin *boxing*.
> **Evidencia:** ✅ comprobado con el prototipo · 📖 documentación oficial de Learn · 📏 medida del repositorio · 🔶 deducción sin comprobar.

---

## Índice

1. [Ventajas](#1-ventajas)
2. [Inconvenientes](#2-inconvenientes)
3. [Lo que se consigue sin *unions*](#3-lo-que-se-consigue-sin-unions)
4. [Balance por opción](#4-balance-por-opción)

---

## 1. Ventajas

| ID | Ventaja | Aplica a | Evidencia |
| --- | --- | --- | --- |
| **V-01** | **Exhaustividad comprobada por el compilador.** Un `switch` sobre los casos no necesita rama `_` y, si algún día se añade un caso, **cada `switch` consumidor recibe un aviso**. Hoy nada impide olvidar el caso de fallo. | B, A1, A2 | ✅ 📖 |
| **V-02** | **Estados ilegales irrepresentables.** Hoy `MlResult<T>` guarda `SuccessValue`, `FailureDetails` e `IsSuccess` (3 campos para 2 estados válidos) y `PublicAPI.Unshipped.txt` expone sus tres `init`: `r with { IsSuccess = true }` fabrica un éxito sin valor. Con casos cada variante lleva **solo lo suyo**. | B, A1, A2 | 📏 ✅ |
| **V-03** | **Pattern matching idiomático**, sin pasar por `Match`: `r switch { MlValid<T> v => …, MlFailed f => … }`, patrones de propiedad, `is not`, `and`/`or`. Interopera con código C# corriente. | B, A1, A2 | ✅ |
| **V-04** | **Menos asignaciones en la ruta de éxito.** 184 B → **24 B** (casos de referencia) → **0 B** (A2 con casos `struct`). | B, A1 (24 B) · A2 (0 B) | ✅ 📏 |
| **V-05** | **Se retiran miembros de `record` de la superficie pública**: `EqualityContract`, `<Clone>$`, `PrintMembers`, el constructor de copia y los tres `init`. Menos API que documentar, versionar y mantener (hoy 54 líneas de `PublicAPI` son propias del tipo). | A1, A2 (todos); B (los `init`) | 📏 |
| **V-06** | **El contrato queda escrito en el tipo.** Los casos son parte de la API: `MlValid<T>` y `MlFailed` autodocumentan qué puede ser un resultado; ayudan al IDE, a los analizadores y a los LLM que generan código. | B, A1, A2 | 📖 |
| **V-07** | **Evolución controlada.** Añadir un caso (p. ej. `MlPending<T>` o un fallo parcial) hace que el compilador **localice** todos los `switch` afectados, en vez de dejar que fallen en ejecución. | B, A1, A2 | 📖 |
| **V-08** | **Conversiones implícitas con menos código**: la conversión de *union* desde cada caso se genera sola. | A1, A2 | ✅ |
| **V-09** | **Integración con `System.Text.Json` 11.** Las *unions* tienen soporte nativo y las jerarquías `closed` se serializan con discriminadores deterministas (`InferClosedTypePolymorphism`), incluidos los genéricos. | B (🔶 sin prototipar), A1/A2 (con clasificador) | 📖 ✅ |
| **V-10** | **Alineación con la dirección del lenguaje.** C# 15 convierte el *Result/Option* en ciudadano de primera clase; la librería deja de «simular» un tipo suma con un `bool`. | B, A1, A2 | 📖 |
| **V-11** | **`struct` de 8 bytes**: sin cabecera de objeto ni indirección extra del contenedor. | A1, A2 | ✅ |
| **V-12** | **Se conserva `IsSuccess`, `IsFailure` y `Match`** como API *fluent* (calculadas): la ventaja es **aditiva** para quien quiera patrones. | B, A1, A2 | ✅ |
| **V-13** | **Oportunidad de limpiar.** Cambiar la representación obliga a revisar la reflexión por nombre de `MlResultConversions.cs:1109`, la tolerancia a `null` de `Map` y las pruebas `BeEquivalentTo` que hoy solo comparan `IsSuccess`. | B, A1, A2 | 📏 |

> 🔑 **V-02 es la ventaja más infravalorada.** Hoy un consumidor puede violar el invariante del tipo central de la
> librería con una expresión `with` que **compila sin avisos**.

---

## 2. Inconvenientes

### 2.1 · Comunes a toda migración a *unions*

| ID | Inconveniente | Aplica a | Evidencia |
| --- | --- | --- | --- |
| **I-01** | **La *union* «obvia» es incorrecta.** `union MlResult<T>(T, MlErrorDetails)` confunde un valor con un fallo cuando `T = object` (58 usos) y es ambigua con `T = MlErrorDetails`. Obliga a **envolver los casos** y a publicar **2 tipos nuevos**. | A1, A2 | ✅ 📏 |
| **I-02** | **Rompe la compatibilidad de la API central.** Aparecen 2 tipos públicos y desaparecen `init`, `EqualityContract`, etc. Aunque la firma de las ≈ 1.123 extensiones no cambia, el **código del consumidor** que usaba esos miembros deja de compilar. | A, B (menos) | 📏 |
| **I-03** | **Hay que decidir y mantener la semántica de los casos publicados.** Una vez publicados `MlValid<T>`/`MlFailed`, **añadir** un caso es una ruptura (así lo dice la especificación de `closed` y se aplica igual a una *union* cerrada). | B, A1, A2 | 📖 |
| **I-04** | **Ecosistema inmaduro.** C# 15 acaba de salir (2026-11). `PublicApiAnalyzers` 5.6.0 sí entiende las *unions* ✅, pero **no se ha probado** con Mapster, Moq `ReturnsAsync`, FluentAssertions `BeEquivalentTo`, EF Core ni los analizadores de terceros. La especificación aún lista **cuestiones abiertas** (acceso a `Value`, sintaxis de los casos, *unions* de clase). | B (menos), A1, A2 | 📖 🔶 |
| **I-05** | **Coste de pruebas y de documentación.** 1.604 usos en pruebas, 3.927 menciones en 74 documentos y [`MlResultCompilationTests`](../../../../../../src/MoralesLarios.OOFP.Core.Tests.Unit/Types/MlResultCompilationTests.cs) (`CS0457`/`CS0121`) **cambian de significado**. | A, B (menos) | 📏 |
| **I-06** | **Coste del prompt de migración.** Cada ruptura exige **6 sitios** de registro en [`oofp-upgrade-2.prompt.md`](../../../../../../.github/prompts/oofp-upgrade-2.prompt.md) más el anexo de renombrados. | A, B | 📏 |
| **I-07** | **Estilo de la librería.** OOFP es *fluent* (`Bind`, `Map`, `Match`). El `switch` exhaustivo solo beneficia a quien lo usa; **la mayoría del código consumidor no cambia de estilo**, así que parte de la ventaja V-01 queda sin cobrar. | todas | 🔶 |
| **I-08** | **Palabras clave contextuales** `union` y `closed`: un consumidor con un tipo llamado así debe escaparlo (`@union`). La solución actual ya compila en C# 15 con 0 errores, así que la librería **no** está afectada. | todas | 📖 |

### 2.2 · Específicos de la *union* `struct` (A1 y A2)

| ID | Inconveniente | Evidencia |
| --- | --- | --- |
| **I-10** | **`default(MlResult<T>)` es un tercer estado silencioso.** `Value` es `null`; si ningún caso es anulable el compilador **no avisa** de que falta la rama `null` y el `switch` lanzaría `SwitchExpressionException`. Afecta a campos sin inicializar, `new T[n]`, `default`, `Unsafe.As`… Hay que **definir su semántica** (D-03). | ✅ 📖 |
| **I-11** | **Desaparecen `==` y `!=`.** Hoy son del `record`; con un `struct` plano `a == b` deja de compilar (`CS0019`). `Equals` funciona pero por `ValueType`. | 📖 🔶 |
| **I-12** | **`MlResult<T>?` cambia de significado.** `FailIfEmpty`/`EmptyToFailed` devuelven `MlResult<IEnumerable<T>>?` con `null` = «no hay fallo»; con un `struct` es `Nullable<…>` (otra firma, otra forma de comprobarlo). Hay que rediseñar el contrato (D-04). | 📏 |
| **I-13** | **`null` deja de existir como valor.** [`MlResultMapExtensions.cs:7616/7639`](../../../../../../src/MoralesLarios.OOFP.Core/Types/MlResultMapExtensions.cs) tolera un delegado que devuelve `null`; con un `struct` el equivalente es `default`. | 📏 |
| **I-14** | **Ruptura binaria total.** Pasar de `class` a `struct` cambia la convención de llamada de **1.950 líneas** de `PublicAPI` que mencionan `MlResult<`: **todos** los consumidores y los 17 paquetes deben recompilarse a la vez. | 📏 |
| **I-15** | **Copia de un `struct` genérico.** En A2, `MlResult<BigStruct>` mide `sizeof(T)+9`; pasarlo por valor por 5-10 niveles de `Bind` copia ese tamaño cada vez (hoy se copia una referencia de 8 B). | 🔶 |
| **I-16** | **Un constructor público sin parámetros.** El analizador lo registra como API (`MlResult<T>() -> void`): `new MlResult<int>()` crea el estado `default` desde fuera. | ✅ |
| **I-17** | **Conversiones no encadenables.** Una conversión de *union* no es «estándar»: no puede combinarse con otra definida por el usuario. Los 8 operadores implícitos distintos de `T` y sus tuplas **no se han probado** y las pruebas de ambigüedad pueden dar resultados nuevos. | 📖 🔶 |
| **I-18** | **Serialización.** `System.Text.Json` escribe **solo el caso activo**, sin envoltorio ni discriminador (`{"Value":5}`), y **no puede deserializar** sin clasificador. Cualquier `MlResult` persistido o transportado cambia de forma. | ✅ |
| **I-19** | **`Value` es `object?`.** Acceder a él **empaqueta** en A2; en A1 los casos de referencia ya son una asignación por éxito. | 📖 |

### 2.3 · Específicos de A2 (*union* personalizada sin *boxing*)

| ID | Inconveniente | Evidencia |
| --- | --- | --- |
| **I-20** | **Infraestructura delicada.** El compilador **asume** *soundness*, *stability*, *creation equivalence* y *access pattern consistency*; si se incumple, los patrones se comportan mal **sin aviso**. | 📖 |
| **I-21** | **Mantener `TryGetValue`/`HasValue`** por cada caso nuevo; olvidarlo degrada en silencio a `Value` (con *boxing*). | 📖 |

### 2.4 · Específicos de B (`closed`)

| ID | Inconveniente | Evidencia |
| --- | --- | --- |
| **I-30** | **`MlFailed<T>` debe llevar `T`** (regla de parámetros de tipo de las derivadas de una `closed`). Es un parámetro «fantasma» sin valor. | 📖 |
| **I-31** | **El tipo en tiempo de ejecución cambia.** `GetType() == typeof(MlResult<T>)` es falso; la reflexión por nombre de `SuccessValue` hay que rehacerla. | 📏 |
| **I-32** | **Hereda la nulabilidad de referencia.** `MlResult<T>` sigue pudiendo ser `null`: no mejora ese punto. | ✅ |
| **I-33** | **Exige que el consumidor conozca `MlValid<T>`/`MlFailed<T>`** para sacar partido a la exhaustividad. | 🔶 |
| **I-34** | **La serialización polimórfica de `closed` está documentada pero no se ha prototipado** con tipos genéricos de esta librería. | 🔶 |

---

## 3. Lo que se consigue sin *unions*

Para no atribuir a las *unions* lo que no es suyo:

| Beneficio | ¿Exige *unions*? | Cómo se consigue sin ellas |
| --- | --- | --- |
| Quitar 152 B de cada éxito | **No** | Opción C: `MlErrorDetails` vacío compartido e inmutable |
| Cerrar los `init` públicos que permiten estados ilegales | **No** | Retirarlos o hacerlos `internal` (ruptura pequeña, registrable como MIG) |
| `Match` exhaustivo | **Ya existe** | `Match(valid, fail)` obliga a dar las dos ramas **por firma** |
| Exhaustividad en `switch` | **Sí** | solo con `closed` o *union* |
| Eliminar `default`/`null` como estado | **Sí** | solo con *union* `struct` (y trae su propio `default`) |

> 🔑 **El único beneficio exclusivo de las *unions*/`closed` es la exhaustividad por compilador en `switch` y la
> integración nativa con `System.Text.Json`.** Todo lo demás se puede obtener sin ellas.

---

## 4. Balance por opción

| Criterio | C | B (`closed`) | A1 | A2 |
| --- | --- | --- | --- | --- |
| Ventajas obtenidas | V-04 | V-01 · V-02 · V-03 · V-04 · V-06 · V-07 · V-09 · V-10 · V-12 · V-13 | V-01…V-13 (excepto V-09 completa) | V-01…V-13 y 0 B |
| Inconvenientes | ninguno propio | I-02 (menor) · I-03 · I-05 · I-06 · I-30 · I-31 · I-32 · I-34 | I-01 · I-02 · I-03 · I-04 · I-05 · I-06 · I-10…I-19 | A1 + I-15 · I-20 · I-21 |
| Rompe el binario | no | **sí** (tipo `abstract` + 2 nuevos) pero sin cambiar firmas | **sí, total** | **sí, total** |
| Coste | **≈ 0,5-1 j** | **≈ 6-8 j** | **≈ 13-18 j** | **≈ 15-21 j** |
| Relación ventaja/coste | 🟢 excelente | 🟢 buena | 🟠 discutible | 🔴 solo si el 0 B es un requisito |

**Conclusión.** La opción **B** concentra casi todas las ventajas exclusivas (exhaustividad, estados ilegales,
JSON) con un tercio del coste de la *union* `struct`, porque **conserva** `MlResult<T>` como clase y por tanto la
firma de 1.950 líneas de API y la semántica de `null` y `==`. La opción **A** solo compensa si el objetivo
principal es **cero asignaciones** (A2) y se asume el tercer estado `default`.
