# 05 · Rupturas y migración

> Parte del [estudio `MlResult<T>` con *unions* de C# 15](README.md).
> **Estado:** este documento **solo lista** las rupturas previstas. **No se ha cambiado código**, así que **no** se ha tocado
> [`oofp-upgrade-2.prompt.md`](../../../../Copilot/.github/prompts/oofp-upgrade-2.prompt.md): la regla del repositorio exige registrar una ruptura
> *en la misma tanda que el código que la introduce*, no antes.

---

## Índice

1. [Impacto por área del repositorio](#1-impacto-por-área-del-repositorio)
2. [Rupturas previstas](#2-rupturas-previstas)
3. [Puentes y mitigaciones](#3-puentes-y-mitigaciones)
4. [Versionado y calendario](#4-versionado-y-calendario)
5. [Registro en el prompt de migración](#5-registro-en-el-prompt-de-migración)
6. [Prueba de aceptación: ¿migraría sin incidencias?](#6-prueba-de-aceptación-migraría-sin-incidencias)

---

## 1. Impacto por área del repositorio

Cifras de [`01`](01-Contexto-y-Medicion.md#22--superficie-y-uso). **A** = *union* `struct` · **B** = `closed` · **C** = sin *unions*.

| Área | Qué usa de `MlResult` | Impacto A | Impacto B | Impacto C |
| --- | --- | --- | --- | --- |
| **`Core`** (5.182 usos, 28 ficheros) | todo: 20 ficheros `MlResult*.cs`, ≈ 1.123 extensiones, reflexión en `MlResultConversions.cs:1109` | 🔴 núcleo reescrito; extensiones compilan pero hay que revisar `null`/`default` | 🟡 `MlResult.cs`, `Match`, reflexión | 🟢 un constructor |
| **`Http`** | `Task<MlResult<T>>` en `IRestClientFp`, `ICompositeKeyRestClientFp`, `IHttpApiInvoker`… (decenas de firmas) | 🟠 recompilar; revisar `?`/`default` | 🟢 recompilar | 🟢 ninguno |
| **`Application`** | `ICrudServiceFp` (decenas de firmas), servicios con `Task<MlResult<TDto>>` | 🟠 | 🟢 | 🟢 |
| **`AspNetCore.Results` / `Controllers`** | `MlResultActionResultExtensions` y variantes *Legacy*: `this MlResult<T>` → `IActionResult`; el JSON de salida | 🟠 el contenido de `ProblemDetails` no cambia, pero revisar `switch`/`is null` | 🟢 | 🟢 |
| **`EntityFrameworkCore`** | repositorios que devuelven `MlResult<…>`, `TryCommitAsync` | 🟠 | 🟢 | 🟢 |
| **`Validation*`** | adaptadores a `MlResult<T>` | 🟡 | 🟢 | 🟢 |
| **`Logging`** | `MlResultLog*Extensions` (`Func<MlResult<string>, ILogger, …>`) | 🟡 | 🟢 | 🟢 |
| **Pruebas** (1.604 usos, 66 ficheros; 1.814 pruebas) | `BeEquivalentTo`, `ReturnsAsync(x.ToMlResultValid())`, `MlResultCompilationTests` | 🟠 | 🟡 | 🟢 |
| **Documentación** (3.927 menciones, 74 ficheros) | descripción de igualdad, `null`, `with` | 🟠 ≈ 25 ficheros | 🟡 ≈ 15 ficheros | 🟢 ≈ 1 |
| **Consumidor 1.x → 2.x** | el prompt de migración | 🔴 8-10 puntos | 🟡 3-4 puntos | 🟢 0 |

---

## 2. Rupturas previstas

> Los números `MIG-nn` **se asignarán al implementar**, a continuación del último vigente (**MIG-92** a día de hoy).
> Tipos de ruptura según la regla del repositorio: **compilación**, **silenciosa** ⚠️ (compila igual y cambia el
> comportamiento), **binaria** y **`[Obsolete]`**.

### 2.1 · Opción B (`closed`)

| ID provisional | Tipo | Qué cambia | Qué debe hacer el consumidor | Patrón de detección |
| --- | --- | --- | --- | --- |
| **RB-1** | ⚠️ silenciosa | `r.GetType()` ya no es `MlResult<T>`: es `MlValid<T>` o `MlFailed<T>` | Comparar con `is MlResult<T>` o usar `IsSuccess`; no `GetType() ==` | `GetType\(\)\s*==\s*typeof\(MlResult`, `typeof\(MlResult<` |
| **RB-2** | compilación | Retirados `IsSuccess.init`, `SuccessValue.init`, `FailureDetails.init`; no hay `with` válido sobre ellos | Construir con `MlResult<T>.Valid(...)`/`Fail(...)` | `with\s*\{[^}]*(IsSuccess\|SuccessValue\|FailureDetails)` |
| **RB-3** | ⚠️ silenciosa | Reflexión por nombre (`GetProperty("SuccessValue")`, `GetProperties()`) sobre el tipo en ejecución | Usar `TryGetValue`/`TryGetErrors` o patrones | `GetProperty\("SuccessValue"\)`, `nameof\(MlResult<[^>]+>\.SuccessValue\)` |
| **RB-4** | ⚠️ silenciosa | Serialización/deserialización directa de `MlResult<T>`: pasa a ser abstracta y requiere `InferClosedTypePolymorphism` | Configurar el polimorfismo o no serializar el resultado | `JsonSerializer\.[A-Za-z]+<MlResult` |
| **RB-5** | ✅ aditiva | Tipos nuevos `MlValid<T>` y `MlFailed<T>` y `switch` exhaustivo opcional | Opcional | — |

### 2.2 · Opción A (*union* `struct`)

| ID provisional | Tipo | Qué cambia | Qué debe hacer el consumidor | Patrón de detección |
| --- | --- | --- | --- | --- |
| **RA-1** | **binaria** | `MlResult<T>` pasa de `class` a `struct` | Recompilar **todo** contra la nueva versión (no vale mezclar versiones) | toda referencia a `MoralesLarios.OOFP.*` |
| **RA-2** | compilación | `==` y `!=` desaparecen | `a.Equals(b)` o comparar por patrón | `MlResult<[^>]+>\s+\w+\s*(==\|!=)`, `(==\|!=)\s*\w*[rR]esult` |
| **RA-3** | compilación | `null` deja de ser un valor: `is null`, `== null`, `as MlResult<T>`, `ReferenceEquals` | `default`/`IsFailure` según D-03 | `\bis null\b` sobre un `MlResult`, `ReferenceEquals\(`, `as MlResult<` |
| **RA-4** | ⚠️ silenciosa | `default(MlResult<T>)`, campos sin inicializar y `new MlResult<T>[n]` pasan a ser el estado «no inicializado» (**D-03**) | Inicializar siempre; el valor `default` es un **fallo** | `default\(MlResult<`, `MlResult<[^>]+>\[\]`, campos `MlResult<…>` sin valor |
| **RA-5** | compilación | `FailIfEmpty` y `EmptyToFailed` dejan de devolver `MlResult<…>?` (**D-04**) | Adaptar la comprobación al nuevo contrato | `FailIfEmpty`, `EmptyToFailed` |
| **RA-6** | compilación | Desaparecen `with`, `EqualityContract`, constructor de copia y los tres `init` | Construir con las fábricas | `with\s*\{`, `EqualityContract` |
| **RA-7** | ⚠️ silenciosa | **Forma del JSON**: se escribe solo el caso activo (`{"Value":5}`), sin discriminador; no deserializa sin clasificador | Configurar `[JsonUnion]` o un convertidor; revisar los contratos persistidos | `JsonSerializer`, `System.Text.Json` sobre `MlResult` |
| **RA-8** | ⚠️ silenciosa | **Semántica de copia**: un `struct` se copia por valor; ya no hay identidad de referencia | Sustituir `Assert.Same`/`ReferenceEquals` | `Assert\.Same`, `BeSameAs`, `ReferenceEquals` |
| **RA-9** | ⚠️ silenciosa | `BeEquivalentTo` sobre el nuevo tipo compara `Value` (más estricto) y la ambigüedad de conversiones puede cambiar (`CS0457`/`CS0121`) | Revisar las pruebas que dependían de la comparación por `IsSuccess` | `BeEquivalentTo` con `MlResult`, `CS0457`, `CS0121` |
| **RA-10** | compilación | Aparecen `MlValid<T>` y `MlFailed` (y desaparece `MlResult<T>()` como estado vacío público) | Opcional; adaptar `switch` | — |
| **RA-11** | ⚠️ silenciosa | Reflexión por nombre de `SuccessValue` | `TryGetValue`/patrones | `GetProperty\("SuccessValue"\)` |

> 🔑 **Las rupturas silenciosas (⚠️) son el verdadero coste de la migración**: no las detecta el compilador. Cada una
> debe llegar al prompt con su **patrón de búsqueda** (Fase 5, punto 4), no solo con su descripción.

---

## 3. Puentes y mitigaciones

| Ruptura | ¿Puente `[Obsolete]` posible? | Mitigación |
| --- | --- | --- |
| RA-1 (`class` → `struct`) | **No.** Es una ruptura binaria sin puente. | Versión mayor; recompilación total. |
| RA-2 (`==`/`!=`) | 🔶 **Sí, probablemente**: declarar `operator ==`/`!=` en el cuerpo de la *union* (los miembros del cuerpo son los de un `struct`). **Sin prototipar.** | Spike MU-01. |
| RA-4 (`default`) | **No** hay puente; es semántica. | Documentar D-03; ningún analizador detecta `default`, así que se cubre con pruebas. |
| RA-5 (`?`) | Sí: mantener `EmptyToFailed` como puente con el nuevo contrato (política de G5). | `[Obsolete]` con mensaje de migración. |
| RB-1 / RB-3 (reflexión) | No. | Patrón de búsqueda y nota explícita en el prompt. |
| RB-2 / RA-6 (`init`) | No (es retirada). | Registro como ruptura de compilación. |

---

## 4. Versionado y calendario

| Escenario | Opción | Versión | Efecto |
| --- | --- | --- | --- |
| **E-1** | C | 2.0.0 | Sin ruptura: no necesita registro. |
| **E-2** | B antes de publicar | **2.0.0** | Los 17 paquetes siguen **sin publicar**: **ningún consumidor** sufre la ruptura; el prompt 1.x → 2.x la incluye. |
| **E-3** | A antes de publicar | **2.0.0** | Igual que E-2, pero el prompt de migración crece con 8-10 puntos y se retrasa la publicación de ≈ 13-18 j. |
| **E-4** | B o A después de publicar | **3.0.0** | Obliga a un **segundo** prompt de migración (2.x → 3.x) y a que los consumidores que ya migraron vuelvan a hacerlo. |

> 🔑 **Argumento de calendario.** Si hay que romper `MlResult`, E-2/E-3 son **estrictamente más baratos** que E-4.
> Pero esa ventaja solo se materializa si el spike (MU-01) y las decisiones D-01…D-07 se cierran **antes de publicar**.
> Si no hay margen, lo prudente es publicar 2.0.0 con la opción C y dejar B/A para 3.0.0.

---

## 5. Registro en el prompt de migración

Cuando se implemente la opción elegida, **cada** ruptura de §2 debe quedar en los **seis sitios** de
[`oofp-upgrade-2.prompt.md`](../../../../Copilot/.github/prompts/oofp-upgrade-2.prompt.md) y en
[`oofp-upgrade-2.renames.md`](../../../../Copilot/.github/prompts/oofp-upgrade-2.renames.md):

| # | Sitio | Contenido para este cambio |
| --- | --- | --- |
| 1 | Fila de la tabla de la §3.3 | una fila por ruptura (`MIG-93` en adelante) con el tipo de ruptura |
| 2 | Subsección `#### N` | antes/después en código, acción del consumidor y **cómo detectarla** |
| 3 | Barrido de la Fase 5, punto 4 | los patrones `grep` de la columna «Patrón de detección» |
| 4 | Lista de la Fase 6, punto 5 | los números nuevos |
| 5 | Tabla del apéndice de versiones | los números en la fila de la versión |
| 6 | Anexo de renombrados | solo si se renombra algo (p. ej. si `MlValid<T>` sustituyera a un tipo existente) |

Comprobación: `cd src; powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\check-migration-prompt.ps1 -BaseRef origin/<rama>`.

---

## 6. Prueba de aceptación: ¿migraría sin incidencias?

Antes de dar por cerrada la migración, comprobar con un **consumidor mínimo 1.x** que use:

1. `MlResult<T>` en campos, parámetros y retornos, `Task<MlResult<T>>` y `MlResult<object>`.
2. `result == otro`, `result is null`, `default(MlResult<int>)` y un campo sin inicializar.
3. `FailIfEmpty`/`EmptyToFailed`.
4. Reflexión por nombre de `SuccessValue`.
5. `JsonSerializer` sobre un `MlResult`.
6. Pruebas con `BeEquivalentTo`, `Should().Be`, Moq `ReturnsAsync`.

> *«Si un agente aplicara hoy este prompt a un proyecto 1.x que usa este miembro, ¿acabaría compilando y
> comportándose igual sin que nadie le avise de nada más?»* Si alguno de los seis casos no se resuelve solo con
> el prompt, **el prompt está incompleto** y la migración no se da por terminada.
