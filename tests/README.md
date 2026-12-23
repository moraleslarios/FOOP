# Pruebas

Las pruebas se agrupan por propósito, no por proyecto de producción:

| Ruta | Contenido |
|---|---|
| [`unit/`](unit/) | Pruebas unitarias. Hay un proyecto por área funcional. |
| [`integration/`](integration/) | Pruebas que requieren infraestructura HTTP o EF Core. |
| [`support/`](support/) | Utilidades compartidas para proyectos de prueba. |

Ejecutar la suite incluida en la solución:

```powershell
dotnet test MoralesLarios.OOFP.sln -c Release
```

Las pruebas que requieren servicios locales se identifican con
`Category=RequiresLocalServer`; CI las excluye mediante su filtro.
