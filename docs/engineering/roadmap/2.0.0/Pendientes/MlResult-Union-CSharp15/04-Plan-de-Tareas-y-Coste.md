# 04 · Plan de tareas y coste

> Parte del [estudio `MlResult<T>` con *unions* de C# 15](README.md).
> **Unidad:** jornada (j) · XS < 2 h · S ½ j · M 1 j · L 2 j · XL 3 j o más.
> **Riesgo:** 🟢 bajo · 🟡 medio · 🟠 alto · 🔴 muy alto (rompe compatibilidad).
> **Confianza de las cifras:** ±40 %, calculadas por analogía con las medidas de [`01`](01-Contexto-y-Medicion.md#2-estado-actual-de-mlresult-medido). El **spike** las sustituye por cifras firmes.

---

## Índice

1. [Principios del plan](#1-principios-del-plan)
2. [Mapa de historias](#2-mapa-de-historias)
3. [Fase 0 · spike y puerta de decisión](#3-fase-0--spike-y-puerta-de-decisión)
4. [Plan de la opción C](#4-plan-de-la-opción-c)
5. [Plan de la opción B](#5-plan-de-la-opción-b)
6. [Plan de la opción A](#6-plan-de-la-opción-a)
7. [Resumen de coste](#7-resumen-de-coste)
8. [Riesgos y mitigaciones](#8-riesgos-y-mitigaciones)
9. [Definición de terminado (DoD)](#9-definición-de-terminado-dod)

---

## 1. Principios del plan

1. **Medir antes de decidir.** Ninguna opción A/B arranca sin los *benchmarks* de línea base (MU-02) y el spike (MU-01).
2. **Red de seguridad primero.** Las 1.814 pruebas y `MlResultLawsTests` deben estar en verde **antes** de tocar la representación; no se modifica una prueba existente para «hacerla pasar» sin justificarlo.
3. **Cambio de representación aislado.** El 100 % del código funcional pasa por `Match` ([`MlResultMatchExtensions.cs`](../../../../../../src/MoralesLarios.OOFP.Core/Types/MlResultMatchExtensions.cs) 42-171) y `SuccessValue`/`FailureDetails` solo están en 7 y 5 ficheros: se cambia **ahí** y el resto debe seguir compilando.
4. **Una ruptura, un registro.** Cada ruptura se anota en los 6 sitios del prompt de migración **en el mismo cambio**, según las [reglas del repositorio](../../../../../../.github/instructions/oofp-registro-rupturas.instructions.md).
5. **Commits** *Conventional Commits* en castellano, con `!` si rompen, y verificación previa del prompt ([regla](../../../../../../.github/instructions/commits-conventional-y-registro.instructions.md)).

---

## 2. Mapa de historias

| ID | Historia | Opciones | Esfuerzo | Riesgo |
| --- | --- | --- | --- | --- |
| **MU-01** | Spike en rama aislada y puerta de decisión | A, B | M (1 j) | 🟢 |
| **MU-02** | *Benchmarks* de línea base | A, B, C | S (½ j) | 🟢 |
| **MU-C1** | `MlErrorDetails` vacío compartido e inmutable | C | S (½ j) | 🟢 |
| **MU-B1** | Jerarquía `closed` y casos `MlValid<T>`/`MlFailed<T>` | B | M (1 j) | 🟡 |
| **MU-B2** | Migrar `Match`, `TryGet*` y la reflexión por nombre | B | S (½ j) | 🟡 |
| **MU-B3** | Retirar los `init` públicos y revisar igualdad | B | S (½ j) | 🟠 |
| **MU-B4** | `PublicAPI`, analizadores y compilación de toda la solución | B | S (½ j) | 🟡 |
| **MU-B5** | Serialización `System.Text.Json` con `InferClosedTypePolymorphism` | B | S (½ j) | 🟡 |
| **MU-B6** | Pruebas nuevas y adaptación de las existentes | B | M (1 j) | 🟡 |
| **MU-B7** | Documentación y guías | B | M (1 j) | 🟢 |
| **MU-B8** | Registro de rupturas en el prompt de migración | B | M (1 j) | 🟡 |
| **MU-A1** | Núcleo: *union* y casos, fábricas y operadores | A | L (2 j) | 🔴 |
| **MU-A2** | Semántica de `default`, `null` y `Nullable` (D-03, D-04) | A | M-L (1-2 j) | 🔴 |
| **MU-A3** | Compilación del resto de `Core` (extensiones) | A | M-L (1-2 j) | 🟠 |
| **MU-A4** | Compilación de los otros 13 proyectos de producción | A | M-L (1-3 j) | 🟠 |
| **MU-A5** | Serialización y contrato de `System.Text.Json` | A | M (1 j) | 🟠 |
| **MU-A6** | `PublicAPI` y analizadores | A | S (½ j) | 🟡 |
| **MU-A7** | Pruebas: leyes, `default`, compilación Roslyn, `BeEquivalentTo` | A | L (2 j) | 🟠 |
| **MU-A8** | Documentación | A | M-L (1-2 j) | 🟢 |
| **MU-A9** | Registro de rupturas en el prompt de migración | A | M (1-1,5 j) | 🟠 |
| **MU-A10** | *Benchmarks* posteriores y análisis | A | S-M (½-1 j) | 🟢 |
| **MU-A11** | (solo A2) Unión personalizada: `TryGetValue`/`HasValue` y pruebas de buena formación | A2 | L (2-3 j) | 🔴 |

---

## 3. Fase 0 · spike y puerta de decisión

### MU-01 · Spike en rama aislada · **M (1 j)** · 🟢

**Qué.** En una rama descartable, aplicar la opción **B** y la opción **A1** al `MlResult<T>` **real** (solo
`MlResult.cs`, `MlResult.TryGet.cs`, `MlResultMatchExtensions.cs` y la reflexión de
`MlResultConversions.cs`) y **compilar `Core` y `Core.Tests.Unit`**, contando errores.

**Criterios de aceptación**

- [ ] Se obtiene, por opción, el **número de errores de compilación** en `Core`, en los otros 13 proyectos de producción y en las pruebas.
- [ ] Se comprueban los **8 operadores implícitos** restantes (`MlErrorDetails`, `List<MlError>`, `MlError[]`, `MlError`, 4 tuplas) junto con la conversión de *union* (hoy solo está probado el de `T`).
- [ ] Se ejecuta `MlResultCompilationTests` y se anota qué diagnósticos cambian.
- [ ] Se prueba `BeEquivalentTo`, Moq `ReturnsAsync(x.ToMlResultValid())` y Mapster con la nueva representación.
- [ ] Se prueba `System.Text.Json` con `MlValid<T>`/`MlFailed<T>`: opción B con `InferClosedTypePolymorphism`, opción A1 con `JsonUnionTypeStructuralClassifier`.
- [ ] Se prototipa **A2** (unión sin *boxing*) en un `MlResult<int>` aislado y se mide.
- [ ] Se rehace el *benchmark* de MU-02 con cada opción.

### Criterios de salida (puerta de decisión)

| # | Pregunta | Umbral para continuar con A |
| --- | --- | --- |
| G-1 | Errores de compilación fuera de `Core` | **≤ 150** en producción + pruebas (por encima, el coste de A4 y A7 se dispara) |
| G-2 | Pruebas existentes en rojo tras el cambio mínimo | **≤ 5 %** y todas explicables |
| G-3 | Operadores implícitos | los **9** conviven sin ambigüedad nueva |
| G-4 | Herramientas | Moq, Mapster y FluentAssertions funcionan **sin** adaptadores |
| G-5 | Ganancia medida frente a la opción C | **≥ 2×** en el *benchmark* de una cadena de 5 `Bind` con éxito |
| G-6 | JSON | un `MlResult` serializado se puede **deserializar** sin romper los contratos de `Http` |

| Resultado de la puerta | Decisión |
| --- | --- |
| G-1…G-6 todos cumplidos **y** el propietario acepta D-01, D-03, D-04 | **Opción A** (B si prefiere conservar la clase) |
| Alguno falla, pero B compila con ≤ 20 errores y G-6 se cumple | **Opción B** |
| B también falla | **Solo C** y se cierra el estudio |

### MU-02 · *Benchmarks* de línea base · **S (½ j)** · 🟢

**Qué.** Ampliar [`Benchmarks/Program.cs`](../../../../../../src/MoralesLarios.OOFP.Benchmarks/Program.cs) (51 líneas hoy) con BenchmarkDotNet:
`Valid`, `Fail`, cadena de 5 `Bind`, cadena de 5 `Map`, `Match`, `Task<MlResult<T>>` con `BindAsync`; con
`[MemoryDiagnoser]`. Debe ejecutarse **antes** de cualquier cambio y de nuevo tras cada opción. Se solapa con
[G6-US-01](../general_old_version/Epica-G6-Pruebas-Calidad-y-Rendimiento.md): ejecutarlo una sola vez.

- [ ] Resultados guardados en el repositorio con la versión del SDK y el *hardware*.
- [ ] Reproduce los **184 B** del `Valid` actual medidos en el prototipo (±5 %).

---

## 4. Plan de la opción C

| ID | Tarea | Esfuerzo |
| --- | --- | --- |
| **MU-C1** | `MlErrorDetails.EmptyShared` inmutable; usarlo en el constructor de éxito de `MlResult<T>`; **verificar** que `Metadata` no se puede mutar (`Dictionary` expuesto) o exponer una vista de solo lectura; prueba que demuestre que `Valid` ya no asigna un `MlErrorDetails`; *benchmark* antes/después | **S (½ j)** |

**Criterios de aceptación**

- [ ] `MlResult.Valid(1)` asigna **≤ 40 B** (hoy 184 B).
- [ ] `FailureDetails` de un éxito **no es mutable por el consumidor** (prueba).
- [ ] Las 1.814 pruebas siguen en verde y no desciende la cobertura (`coverage-baseline.json`).
- [ ] Sin ruptura: **no** requiere MIG (si se hace inmutable un `Metadata` que antes era mutable, **sí**: registrar como silenciosa).

---

## 5. Plan de la opción B

| ID | Tarea | Esfuerzo | Notas |
| --- | --- | --- | --- |
| **MU-B1** | `closed record MlResult<T>`, `MlValid<T>` y `MlFailed<T>`; fábricas, `IsSuccess`/`IsFailure`, operadores implícitos, `Discard`/`_` y `ToString` | **M (1 j)** | Constructores `internal`; `ToString` sigue vía `Match` |
| **MU-B2** | `Match`/`TryGetValue`/`TryGetErrors` por patrón; **reemplazar** la reflexión por nombre de `MlResultConversions.cs:1109-1115` | **S (½ j)** | El `GetProperties()` + `nameof(SuccessValue)` falla en ejecución, no en compilación |
| **MU-B3** | Retirar `IsSuccess.init`, `SuccessValue.init` y `FailureDetails.init`; revisar igualdad (`MlFailed<T>` compara `Errors` por referencia si es una `List`) | **S (½ j)** | Ruptura pequeña registrable |
| **MU-B4** | Regenerar `PublicAPI.Unshipped.txt` de `Core` y de los proyectos con `MlResult` en su API; compilar la solución con 0 errores y 0 `CS1591` | **S (½ j)** | Usar el *code fix* RS0016 |
| **MU-B5** | `[JsonPolymorphic(InferClosedTypePolymorphism = true)]` y pruebas de ida y vuelta | **S (½ j)** | Documentar la forma del JSON |
| **MU-B6** | Pruebas de exhaustividad (`switch` sin `default` compila sin avisos), de `null`, de igualdad y de las rupturas registradas | **M (1 j)** | Reejecutar `MlResultCompilationTests` |
| **MU-B7** | Actualizar `README` y guías que describen la representación o la igualdad (≈ 15 de los 74 ficheros) | **M (1 j)** | El resto solo menciona el tipo |
| **MU-B8** | Prompt de migración: 3-4 puntos (ver [`05`](05-Rupturas-y-Migracion.md#2-rupturas-previstas)) en los 6 sitios | **M (1 j)** | Edición con verificación de recuento de líneas |

**Total B: ≈ 6-8 j.** Las historias B1-B8 suman **6 j**; con la fase 0 completa (MU-01 + MU-02 = 1,5 j) son **7,5 j**. El rango baja hacia 6 j si el spike y los *benchmarks* se comparten con la evaluación de A.

**Criterios de aceptación de la opción B**

- [ ] `MlResult<T>` es `closed`; los constructores siguen siendo `internal`.
- [ ] La firma de **todas** las extensiones es idéntica (verificado con `PublicAPI` diff: solo cambian las líneas propias de `MlResult<T>`).
- [ ] Un `switch` sobre `MlValid<T>`/`MlFailed<T>` compila **sin rama `_` y sin avisos**.
- [ ] `r with { IsSuccess = true }` **no compila**.
- [ ] 1.814 pruebas en verde; cobertura sin descensos; build en Release con 0 errores y 0 `CS1591`.
- [ ] El *benchmark* muestra **≤ 40 B** por `Valid`.
- [ ] Rupturas registradas en los 6 sitios del prompt y `check-migration-prompt.ps1` en verde.

---

## 6. Plan de la opción A

| ID | Tarea | Esfuerzo |
| --- | --- | --- |
| **MU-A1** | Núcleo: `union MlResult<T>(MlValid<T>, MlFailed)`; fábricas; 9 operadores; `Match`; `TryGet*`; `ToString`; reflexión | **L (2 j)** |
| **MU-A2** | Semántica de `default` (D-03): `IsFailure` en `default`, mensaje «resultado no inicializado»; rama `null` en cada `switch` interno; rediseño de `FailIfEmpty`/`EmptyToFailed` (D-04); tolerancia a `default` en `Map` | **M-L (1-2 j)** |
| **MU-A3** | Corregir los errores del resto de `Core` (`==`, `is null`, `?`, `ReferenceEquals`) | **M-L (1-2 j)** |
| **MU-A4** | Corregir los otros 13 proyectos de producción (1.964 usos en 147 ficheros) | **M-L (1-3 j)** |
| **MU-A5** | `System.Text.Json`: clasificador estructural o convertidor propio; documentar el cambio de forma | **M (1 j)** |
| **MU-A6** | `PublicAPI` (1.950 líneas con `MlResult<`): regenerar y revisar el diff | **S (½ j)** |
| **MU-A7** | Pruebas: `MlResultLawsTests`, `default`, `MlResultCompilationTests`, `BeEquivalentTo`, 1.604 usos | **L (2 j)** |
| **MU-A8** | Documentación (74 ficheros, 3.927 menciones; ≈ 25 requieren reescritura) | **M-L (1-2 j)** |
| **MU-A9** | Prompt de migración: 8-10 puntos en 6 sitios + anexo | **M (1-1,5 j)** |
| **MU-A10** | *Benchmarks* posteriores | **S-M (½-1 j)** |
| **MU-A11** | **Solo A2:** `TryGetValue`/`HasValue`/`IUnionMembers`, pruebas de buena formación, *benchmark* de 0 B | **L (2-3 j)** |

**Total A1: ≈ 13-18 j · Total A2: ≈ 15-21 j** (las historias A1-A10 suman 11-17 j; A11 añade 2-3 j; más 1,5 j de fase 0).

**Criterios de aceptación de la opción A**

- [ ] Los 17 paquetes compilan en Release con 0 errores y 0 `CS1591`; 1.814 pruebas en verde.
- [ ] `default(MlResult<T>)` tiene semántica **documentada y probada** (D-03).
- [ ] Ningún `switch` interno omite la rama `null`.
- [ ] `FailIfEmpty` y `EmptyToFailed` tienen el nuevo contrato (D-04), con puente `[Obsolete]` si procede.
- [ ] El *benchmark* de 5 `Bind` con éxito mejora **≥ 2×** respecto a C (criterio G-5).
- [ ] Rupturas registradas en los 6 sitios del prompt y en el anexo de renombrados.
- [ ] Un consumidor mínimo **1.x → 2.x** compila y se comporta igual aplicando el prompt (prueba de aceptación de las reglas del repositorio).

---

## 7. Resumen de coste

| Opción | Fase 0 | Implementación | Total | Riesgo | Rupturas MIG |
| --- | --- | --- | --- | --- | --- |
| **C** | ½ j (MU-02) | ½ j | **≈ 0,5-1 j** | 🟢 | 0 |
| **B** | 1,5 j | 6 j | **≈ 6-8 j** (7,5 j sumando todo) | 🟡 | 3-4 |
| **A1** | 1,5 j | 11-17 j | **≈ 13-18 j** (12,5-18,5 j sumando todo) | 🔴 | 8-10 |
| **A2** | 1,5 j | 13-20 j | **≈ 15-21 j** (14,5-21,5 j sumando todo) | 🔴 | 8-10 |

**Distribución del coste de A1** (≈ 15 j de punto medio): núcleo y semántica 3 j (20 %), compilación del resto de la
solución 3,5 j (23 %), pruebas 2 j (13 %), JSON y `PublicAPI` 1,5 j (10 %), documentación 1,5 j (10 %), prompt de
migración 1,3 j (9 %), *benchmarks* y spike 2,2 j (15 %).

> 🔑 **Más de la mitad del coste de A no es «escribir la *union*»**, sino absorber la ruptura en 14 proyectos de
> producción, 1.604 usos en pruebas y 74 documentos. Por eso la opción B, que **no cambia el tipo** de
> `MlResult<T>`, es 2-3 veces más barata.

---

## 8. Riesgos y mitigaciones

| ID | Riesgo | Prob. | Impacto | Mitigación |
| --- | --- | --- | --- | --- |
| **R-01** | El `default` de la *union* llega a producción como éxito silencioso | media | 🔴 | D-03: `default` = fallo explícito; `switch` internos con rama `null`; prueba que recorre arrays y campos sin inicializar |
| **R-02** | La reflexión por nombre de `SuccessValue` falla **en ejecución** | alta | 🟠 | MU-B2/MU-A1 la reescriben primero; prueba específica de `MlResultConversions` |
| **R-03** | Herramientas de terceros (Mapster, Moq, FluentAssertions) no entienden la nueva forma | media | 🟠 | Criterio G-4 del spike antes de comprometerse |
| **R-04** | Errores de compilación fuera de `Core` mucho mayores de lo estimado | media | 🟠 | Criterio G-1 del spike; si se supera, optar por B |
| **R-05** | Cambios de última hora en el compilador de C# 15 (la función es muy reciente) | baja | 🟠 | Fijar el SDK (`global.json`, ver G1) y reejecutar el spike en cada actualización |
| **R-06** | El cambio de forma JSON rompe a un consumidor | media | 🟠 | MU-A5 y registro como ruptura **silenciosa** con patrón de búsqueda |
| **R-07** | Un editor edita mal el prompt de migración (fichero de ~3.000 líneas) | media | 🟠 | Verificar recuento de líneas antes y después y usar anclas únicas (regla del repositorio §6/§7) |
| **R-08** | Sobreinversión frente al beneficio real | media | 🟡 | Ejecutar **primero** C y exigir G-5 (≥ 2× frente a C) |
| **R-09** | Compartir un `MlErrorDetails` mutable (opción C) contamina todos los éxitos | media | 🟠 | Inmutabilidad verificada por prueba en MU-C1 |

---

## 9. Definición de terminado (DoD)

- [ ] D-01 a D-07 resueltas y reflejadas en este documento.
- [ ] MU-01 ejecutada y la puerta de decisión registrada (cifras, no estimaciones).
- [ ] Todas las historias de la opción elegida completadas con sus criterios de aceptación.
- [ ] Build `Release` con `--no-incremental`: **0 errores y 0 `CS1591`**; pruebas en verde.
- [ ] Cobertura sin descensos respecto a `coverage-baseline.json`.
- [ ] Rupturas registradas en los **6 sitios** del prompt de migración y en el anexo de renombrados; `check-migration-prompt.ps1` sin errores.
- [ ] Documento de épica actualizado y archivado en `Realizados/Core/` al terminar.
- [ ] Commits *Conventional Commits* con `!` donde corresponda; **sin `git push` sin confirmación**.
