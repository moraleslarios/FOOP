# Usar en Visual Studio 2026 skills instaladas desde VS Code

Visual Studio 2026 admite Agent Skills en directorios personales como `%USERPROFILE%\.copilot\skills`. La ruta de VS Code `%USERPROFILE%\.vscode\agent-plugins\...` no es una ruta de descubrimiento documentada para Visual Studio. La guía oficial describe cada skill como una carpeta con `SKILL.md`; copiar la carpeta de la skill elegida conserva los recursos asociados.

## Procedimiento

1. Localizar las carpetas que contienen `SKILL.md` bajo `C:\Users\pakoo\.vscode\agent-plugins\github.com\dotnet\skills\plugins`.
2. Copiar cada carpeta de skill (no la carpeta raíz `plugins`, ni los manifiestos o configuración LSP del plugin) a `%USERPROFILE%\.copilot\skills\<nombre>`.
3. Verificar el frontmatter YAML: `name` y `description`; el nombre de la carpeta debe coincidir con `name`.
4. Abrir una sesión nueva de Agent mode en Visual Studio y probar una petición relacionada. La selección de skills relevantes es automática.

La documentación consultada no establece enlaces simbólicos como método compatible. Revisar scripts, herramientas y requisitos externos incluidos por cada skill antes de usarla. Los metadatos de VS Code no necesariamente son interpretados por Visual Studio.

## Fuentes oficiales

- Visual Studio, Agent Skills: https://learn.microsoft.com/en-us/visualstudio/ide/copilot-agent-skills?view=visualstudio
- Especificación de Agent Skills: https://agentskills.io/specification
- Skills en VS Code: https://code.visualstudio.com/docs/agent-customization/agent-skills
- Plugins en VS Code: https://code.visualstudio.com/docs/agent-customization/agent-plugins
- Matriz de funciones de GitHub Copilot: https://docs.github.com/en/copilot/reference/copilot-feature-matrix
- Plugins de Copilot CLI: https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-plugin-reference
