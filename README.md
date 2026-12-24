# Grammar Police AI

Plugin original para **GTA V Legacy + LSPDFR + RAGE Plugin Hook**. Replica el flujo de uso de GrammarPolice: radio de patrulla, pulsar-para-hablar, reconocimiento de voz y comunicación con despacho. Gemini se utiliza como intérprete opcional de frases en español.

> **Estado: prototipo inicial de radio/PTT. Aún no se ha compilado ni probado dentro de GTA V; no lo instales como reemplazo final todavía.** No es todavía un reemplazo completo de Grammar Police. Los refuerzos todavía no se envían a Policing Redefined: su interfaz debe verificarse contra la versión instalada antes de conectar acciones reales.

## Incluye en esta etapa
- Plugin cargado por RAGE Plugin Hook.
- PTT con CTRL DERECHO.
- Reconocimiento de voz en español mediante Microsoft System.Speech.
- Respuestas de central en notificación de GTA.
- Interpretación de transcripciones con Gemini 2.5 Flash.
- Validación de intenciones permitidas antes de procesarlas.
- La API key se lee desde GEMINI_API_KEY; no se guarda en GitHub.

## Requisitos
- Windows 10/11, GTA V Legacy, LSPDFR y RAGE Plugin Hook.
- Visual Studio 2022 y .NET Framework 4.8 Developer Pack.
- Reconocimiento de voz de Windows compatible con el idioma es-ES.
- Clave de Google AI Studio para Gemini (sujeta a cuotas y límites).

## Compilar
1. Define RAGE_PLUGIN_HOOK_DIR con la carpeta que contiene RagePluginHook.dll.
2. Define GEMINI_API_KEY con tu clave de Google AI Studio. Sin clave funcionan solo las respuestas locales.
3. Abre src/GrammarPoliceAI/GrammarPoliceAI.csproj.
4. Compila en Release x64.
5. Copia GrammarPoliceAI.dll a la carpeta Plugins de RAGE Plugin Hook.

El plugin crea Plugins/GrammarPoliceAI/settings.ini en el primer inicio. La tecla predeterminada es CTRL DERECHO.

## Pendiente antes de considerarlo reemplazo
- Integración real con Policing Redefined, UltimateBackup y StopThePed.
- Códigos 10 configurables, consultas de matrículas y aceptar callouts.
- Cancelación real de refuerzos y estado de unidades.
- Overlay/menú de radio, animación de radio y personalización de voz.
- Pruebas de carga, compatibilidad y compilación con tu instalación real de RPH.

No copia código ni recursos propietarios de GrammarPolice. Es una implementación independiente basada en comportamientos documentados y APIs públicas.


## Inspeccionar tu versión de Policing Redefined

Para obtener las firmas exactas de la API de la DLL instalada:

1. Descarga el repositorio y extrae el ZIP.
2. Ejecuta `tools/InspectPolicingRedefined.bat`.
3. Cuando lo pida, arrastra `PolicingRedefined.dll` a la ventana y pulsa Enter.
4. Envíame el archivo `tools/PolicingRedefined-API.txt` que se genera.

El informe solo lee los nombres y firmas públicas de la DLL; no modifica el juego ni el plugin.

## Validación automática

GitHub Actions ejecuta una compilación de comprobación en Windows usando una referencia simulada de RAGE Plugin Hook. Esto valida la sintaxis y las referencias usadas por el código, pero **no sustituye** la compilación final contra tu `RagePluginHook.dll` ni una prueba dentro de GTA V.
