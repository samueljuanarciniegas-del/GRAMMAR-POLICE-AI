# Grammar Police AI

Plugin independiente para **GTA V Legacy + LSPDFR + RAGE Plugin Hook**. Incluye radio PTT en español, interpretación opcional con Gemini y adaptador de respaldo para Policing Redefined.

## Funciones conectadas en esta versión
- CTRL DERECHO para pulsar y hablar.
- Reconocimiento de voz de Windows en español (System.Speech).
- Gemini interpreta órdenes en español natural.
- Despacho de patrulla local/estatal/femenina, SWAT, K-9, ambulancia, bomberos y control animal.
- Solicitud de pánico, grupo de apoyo, transporte policial y menú de grúa.
- Cancelación global de refuerzos con DismissAllBackupUnits.
- Integración de PR resuelta por reflexión en tiempo de ejecución, sin empaquetar ni exigir referencia de compilación a PolicingRedefined.dll.
- Las llamadas al juego se ejecutan dentro de GameFiber y se desactiva dispatchAnim para no bloquear la fibra.

## Requisitos
- Windows 10/11, GTA V Legacy, LSPDFR, RAGE Plugin Hook y Policing Redefined.
- PolicingRedefined.dll instalado en Plugins/LSPDFR.
- .NET Framework 4.8 y reconocimiento de voz Windows es-ES.
- Variable de entorno GEMINI_API_KEY con una clave de Google AI Studio para interpretar frases libres.

## Compilar
1. Define RAGE_PLUGIN_HOOK_DIR con la carpeta que contiene RagePluginHook.dll.
2. Abre src/GrammarPoliceAI/GrammarPoliceAI.csproj.
3. Compila Release x64.
4. Copia GrammarPoliceAI.dll a la carpeta Plugins de RAGE Plugin Hook.

El plugin crea Plugins/GrammarPoliceAI/settings.ini. La tecla predeterminada es CTRL DERECHO.

## Pendiente / limitaciones
- Consultas de matrículas y aceptación de callouts requieren APIs independientes y no están conectadas.
- La cancelación llama DismissAllBackupUnits y retira todas las unidades activas/responding; no cancela una unidad individual.
- El adaptador valida en ejecución los nombres y firmas de BackupAPI. Si tu versión de PR usa una API diferente, el error queda en RagePluginHook.log.
- Aún debe compilarse contra tu RagePluginHook.dll y probarse dentro de GTA V con tu instalación exacta. La CI usa stubs y no demuestra compatibilidad real en el juego.

## Documentación oficial
- https://policing-redefined.netlify.app/docs/developer-docs/pr/backup-api/
- https://policing-redefined.netlify.app/docs/developer-docs/pr/backup-dispatch-api/

No incluye ni redistribuye la DLL de Policing Redefined ni recursos propietarios de terceros.
