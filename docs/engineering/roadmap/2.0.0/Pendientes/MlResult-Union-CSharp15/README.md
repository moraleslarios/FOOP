# Estudio · `MlResult<T>` basado en tipos *union* de C# 15

> **Versión destino:** por decidir (**2.0.0** antes de publicar, o **3.0.0**) · ver [decisión D-01](#5-decisiones-abiertas-del-propietario)
> **Tipo de documento:** estudio de viabilidad, ventajas, inconvenientes, tareas y coste · **no implementa código**
> **Fecha de la medición:** 2026-11-12 · SDK `11.0.100` · `net11.0` · C# 15
> **Estado:** ⬜ No iniciada (propuesta pendiente de decisión del propietario)
> **Esfuerzo estimado:** de **S** (≈ ½-1 j) a **XL** (≈ 13-18 j) según la opción elegida · **Riesgo:** de 🟢 a 🔴

Este estudio responde a una pregunta concreta: **¿qué costaría migrar el `MlResult<T>` actual (un `record`
de referencia con `IsSuccess` + `SuccessValue` + `FailureDetails`) a un `MlResult<T>` basado en los
tipos *union* de C# 15, qué se ganaría y qué se perdería?**

Las cifras del repositorio se han **medido**, y las afirmaciones sobre el comportamiento del compilador y de
`System.Text.Json` se han **comprobado con un prototipo ejecutado** en este equipo (SDK 11.0.100), no solo
leído en la documentación. El código y los resultados del prototipo están en
[`06-Evidencia-del-Prototipo.md`](06-Evidencia-del-Prototipo.md).

---

## Índice

1. [Resumen ejecutivo y recomendación](#1-resumen-ejecutivo-y-recomendación)
2. [Las opciones evaluadas](#2-las-opciones-evaluadas)
3. [Estimación de coste comparada](#3-estimación-de-coste-comparada)
4. [Mapa de documentos](#4-mapa-de-documentos)
5. [Decisiones abiertas del propietario](#5-decisiones-abiertas-del-propietario)
6. [Relación con otras épicas y orden recomendado](#6-relación-con-otras-épicas-y-orden-recomendado)
7. [Definición de terminado del estudio](#7-definición-de-terminado-del-estudio)

---

## 1. Resumen ejecutivo y recomendación

| Pregunta | Respuesta |
| --- | --- |
| ¿Es técnicamente posible? | **Sí.** C# 15 incluye `union` y `closed` sin `LangVersion=preview`; el SDK instalado los compila y `System.Text.Json` de .NET 11 los entiende. |
| ¿Es barato? | **Depende de la variante.** Una *union* declarada (struct) toca la superficie pública completa: **≈ 13-18 jornadas**. Una jerarquía `closed` mantiene `MlResult<T>` como clase y cuesta **≈ 6-8 jornadas**. |
| ¿Es la mejor idea? | **No como sustitución directa.** La *union* clásica `union MlResult<T>(T, MlErrorDetails)` es **incorrecta** cuando `T` es `object` (hay 58 usos de `MlResult<object>`): confunde un valor con un fallo. Hay que envolver los casos, y aun así aparecen `default`, `==`, `null` y `Nullable<T>` como puntos de ruptura. |
| ¿Dónde está el mayor beneficio medible? | En **asignaciones**: un `Valid` cuesta hoy **184 B**, de los cuales **152 B** son un `MlErrorDetails` vacío que se crea en cada éxito. Se puede reducir a ~32 B **sin** *unions* (opción C) y a 24 B con *union*/`closed`. |
| ¿Qué recomiendo? | **1.** Hacer ya la opción C (barata, sin ruptura). **2.** Decidir entre B y A solo tras un **spike de 1 jornada** con criterios de salida medibles ([`04-Plan-de-Tareas-y-Coste.md`](04-Plan-de-Tareas-y-Coste.md#3-fase-0--spike-y-puerta-de-decisión)). **3.** Si el propietario quiere exhaustividad por compilador, **preferir la opción B (`closed`)**: da el 80 % de la ventaja con un tercio del coste y sin romper la firma de las ≈ 1.123 extensiones. |

> 🔑 **Argumento de calendario.** Los 17 paquetes siguen en `2.0.0` **sin publicar**. Si hay que romper `MlResult`,
> el momento más barato para hacerlo es **antes** de publicar (cero consumidores afectados); después exige
> `3.0.0` y un segundo prompt de migración. Ver [D-01](#5-decisiones-abiertas-del-propietario).

---

## 2. Las opciones evaluadas

Detalle de diseño en [`02-Opciones-de-Diseno.md`](02-Opciones-de-Diseno.md).

| Opción | Qué es | `MlResult<T>` pasa a ser | Rompe consumidores | Ganancia principal |
| --- | --- | --- | --- | --- |
| **C** · *Sin unions* | Mantener el `record` y compartir un `MlErrorDetails` vacío inmutable en los éxitos | clase (igual) | ❌ no | −152 B por éxito |
| **B** · *Jerarquía `closed`* | `closed record MlResult<T>` con casos `MlValid<T>` y `MlFailed<T>` | clase `closed` | ⚠️ poco (reflexión, `GetType()`) | exhaustividad + estados ilegales eliminados |
| **A1** · *Union declarada* | `union MlResult<T>(MlValid<T>, MlFailed)` | **struct** | ✅ mucho | exhaustividad, 8 B por valor |
| **A2** · *Union personalizada sin *boxing** | `[Union] struct` propio con `TryGetValue`/`HasValue` | **struct** | ✅ mucho | **0 B** por éxito |
| **D** · *Union personalizada de clase* | `[Union] class` con `Value` `object?` | clase | ⚠️ medio | casi ninguna (pierde el tipado de `T`) |

La opción **D** se **descarta** en el estudio: obliga a `object? Value`, añade una asignación extra por
caso y, según la propia especificación, el `null` de una *union* de clase es ambiguo y la herencia de una
*union* de clase deriva en comportamientos confusos.

---

## 3. Estimación de coste comparada

Unidad: **jornada (j)**. Detalle por historia en [`04-Plan-de-Tareas-y-Coste.md`](04-Plan-de-Tareas-y-Coste.md).

| Opción | Esfuerzo | Riesgo | Rupturas MIG previstas | Cobertura de confianza |
| --- | --- | --- | --- | --- |
| **C** | **≈ 0,5-1 j** | 🟢 | 0 (aditiva) | alta |
| **B** | **≈ 6-8 j** | 🟡 | 3-4 (silenciosas) | media |
| **A1** | **≈ 13-18 j** | 🔴 | 8-10 (compilación, binaria y silenciosas) | media-baja |
| **A2** | **≈ 15-21 j** | 🔴 | 8-10 | baja |

> ⚠️ Estimaciones **por analogía con las medidas reales** del repositorio (ver
> [`01-Contexto-y-Medicion.md`](01-Contexto-y-Medicion.md#2-estado-actual-de-mlresult-medido)), con una
> incertidumbre de ±40 %. El **spike** de la fase 0 existe precisamente para convertir estos rangos en
> cifras firmes antes de comprometerse.

---

## 4. Mapa de documentos

| Documento | Contenido |
| --- | --- |
| [`01-Contexto-y-Medicion.md`](01-Contexto-y-Medicion.md) | Qué ofrece C# 15, qué skills y fuentes se han usado, y el estado **medido** de `MlResult<T>` |
| [`02-Opciones-de-Diseno.md`](02-Opciones-de-Diseno.md) | Las opciones A1, A2, B, C y D con código esquemático y mapeo miembro a miembro |
| [`03-Ventajas-e-Inconvenientes.md`](03-Ventajas-e-Inconvenientes.md) | Todas las ventajas y todos los inconvenientes, separados por opción y con su evidencia |
| [`04-Plan-de-Tareas-y-Coste.md`](04-Plan-de-Tareas-y-Coste.md) | Historias de usuario, esfuerzo, riesgo, orden, criterios de salida del spike y DoD |
| [`05-Rupturas-y-Migracion.md`](05-Rupturas-y-Migracion.md) | Rupturas previstas, impacto por proyecto, puentes y registro en el prompt de migración |
| [`06-Evidencia-del-Prototipo.md`](06-Evidencia-del-Prototipo.md) | Código y salida del prototipo ejecutado (semántica, `default`, JSON, `closed`, asignaciones) |

---

## 5. Decisiones abiertas del propietario

| ID | Decisión | Opciones | Recomendación |
| --- | --- | --- | --- |
| **D-01** | ¿En qué versión? | **(a)** 2.0.0, antes de publicar · **(b)** 3.0.0 | **(a)** si se elige B; **(b)** si se elige A. C va en 2.0.0 sin discusión |
| **D-02** | ¿Qué variante? | A1 · A2 · **B** · C | Ejecutar **C** ya y decidir B/A tras el spike |
| **D-03** | Semántica de `default(MlResult<T>)` (solo A) | fallo «no inicializado» · éxito vacío · prohibirlo con analizador | fallo «no inicializado» con mensaje explícito |
| **D-04** | `FailIfEmpty` / `EmptyToFailed` devuelven `MlResult<IEnumerable<T>>?` (solo A) | `Nullable<MlResult<…>>` · cambiar el contrato a `MlResult<…>` siempre | cambiar el contrato y registrar la ruptura |
| **D-05** | Nombre de los casos | `MlValid<T>`/`MlFailed` · `Ok<T>`/`Fail` · `Valid<T>`/`Failed` | `MlValid<T>` y `MlFailed` (prefijo `Ml` como el resto; evita colisión con `MlResult.Valid`) |
| **D-06** | ¿Mantener `IsSuccess`, `IsFailure` y `Match` como API principal? | sí · solo patrones | **sí**: la librería es *fluent*, los patrones son un complemento |
| **D-07** | ¿Se publican los casos como API pública? | sí · no | **sí**: sin ellos el consumidor no puede hacer `switch` exhaustivo |

---

## 6. Relación con otras épicas y orden recomendado

| Épica | Relación |
| --- | --- |
| [G6 · Pruebas, calidad y rendimiento](../general_old_version/Epica-G6-Pruebas-Calidad-y-Rendimiento.md) | 🎯 **Prerrequisito.** Aporta la red de seguridad (leyes de `MlResult`, cobertura) y los *benchmarks* que este estudio necesita para medir antes/después. |
| [Serialización y errores HTTP](../Epica-Serializacion-y-Errores-Http.md) | Debe ir **antes** si se elige A: `System.Text.Json` serializa una *union* como su caso activo, sin discriminador. |
| [Validación](../Epica-Validacion.md) (`MlError.Target`) | Independiente: cambia `MlError`, no `MlResult`. Conviene terminarla antes para no tocar dos veces los mismos tipos. |
| [G5 · Cierre del renombrado y puentes](../general_old_version/Epica-G5-Cierre-Renombrado-y-Puentes.md) | La política de puentes `[Obsolete]` de G5 se aplicaría a cualquier miembro retirado. |

```mermaid
graph LR
    G6["G6 · red de seguridad<br/>y benchmarks"] --> C["Opción C<br/>(sin ruptura)"]
    C --> S["Spike 1 j<br/>(A vs B)"]
    S -->|exhaustividad sin romper| B["Opción B · closed<br/>6-8 j · 🟡"]
    S -->|struct + 0 B| A["Opción A · union<br/>13-21 j · 🔴"]
    S -->|no compensa| X["Cerrar el estudio<br/>(solo C)"]
```

---

## 7. Definición de terminado del estudio

- [x] Semántica de *union* y `closed` verificada en la documentación oficial de Learn (C# 15, .NET 11).
- [x] Estado actual de `MlResult<T>` medido con cifras reproducibles.
- [x] Prototipo ejecutado en SDK 11.0.100: genéricos, `default`, `==`, JSON, `closed`, asignaciones y `PublicApiAnalyzers`.
- [x] Ventajas e inconvenientes enumerados con su evidencia.
- [x] Plan de tareas con esfuerzo por opción y criterios de salida del spike.
- [x] Rupturas previstas listadas para el prompt de migración (sin registrarlas: no hay código cambiado).
- [ ] Decisiones **D-01 a D-07** tomadas por el propietario.
- [ ] Spike de la fase 0 ejecutado y opción elegida.
