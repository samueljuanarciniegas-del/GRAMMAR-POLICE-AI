# Grammar Police AI

Plugin independiente para **GTA V Legacy + LSPDFR + RAGE Plugin Hook**. Incluye radio PTT en español, interpretación de órdenes con Gemini y adaptador de respaldo para Policing Redefined.

## Funciones
- CTRL DERECHO para pulsar y hablar.
- Reconocimiento de voz de Windows en español (System.Speech).
- Gemini interpreta órdenes en español natural.
- Solicitud de patrulla local/estatal/femenina, SWAT, K-9, ambulancia, bomberos y control animal.
- Solicitud de pánico, grupo de apoyo, transporte policial y grúa.
- Cancelación global de refuerzos mediante la API detectada de Policing Redefined.
- Integración de PR por reflexión en tiempo de ejecución; no se incluye la DLL de PR.

## Configurar la API de Gemini (sin variables de Windows)
1. Inicia el plugin una vez para que cree el archivo:
   `GTA V\\Plugins\\GrammarPoliceAI\\settings.ini`
2. Cierra el juego y abre `settings.ini` con Bloc de notas.
3. En la sección `[Gemini]`, pega tu clave después de `ApiKey=`.
4. Guarda el archivo y vuelve a iniciar GTA V.

Ejemplo:
```ini
[Gemini]
ApiKey=PEGA_AQUI_TU_API

[Radio]
Language=es-ES
PushToTalkKey=RCONTROL
SpeakResponses=true
```

Obtén tu clave en Google AI Studio. No la pegues en chats ni la subas a GitHub. El archivo `settings.ini` se crea localmente y no contiene una clave real por defecto.

Si dejas `PEGA_AQUI_TU_API`, el plugin inicia la radio, pero las órdenes de lenguaje natural responderán que falta configurar la clave. Los comandos locales 10-4 y estado siguen disponibles.

## Requisitos
- Windows 10/11, GTA V Legacy, LSPDFR, RAGE Plugin Hook y Policing Redefined.
- PolicingRedefined.dll instalado en Plugins/LSPDFR.
- .NET Framework 4.8 y reconocimiento de voz de Windows es-ES.

## Compilación
La acción de GitHub compila Release x64 contra el paquete oficial RAGE Plugin Hook SDK 1.124.0 y publica la DLL como artefacto. Para compilar localmente, abre `src/GrammarPoliceAI/GrammarPoliceAI.csproj`, configura la ruta de `RagePluginHook.dll` y compila Release x64.

## Limitaciones conocidas
- Consultas de matrículas y aceptación de callouts aún no están conectadas.
- La cancelación retira todas las unidades de respaldo activas; no cancela una unidad individual.
- La compatibilidad de las firmas de Policing Redefined depende de la versión instalada y debe verificarse dentro del juego. Una compilación correcta no demuestra por sí sola el funcionamiento en GTA V.

No incluye ni redistribuye la DLL de Policing Redefined ni recursos propietarios de terceros.
