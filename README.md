# Grammar Police AI

Plugin original para GTA V Legacy + LSPDFR + RAGE Plugin Hook. Busca reproducir el flujo práctico de GrammarPolice (radio, comunicaciones por voz, códigos y despacho) y ampliarlo con interpretación contextual mediante Google Gemini.

> Estado: estructura inicial. Todavía no es una versión lista para instalar ni una integración verificada con Policing Redefined.

## Objetivos
- Plugin cargado por RAGE Plugin Hook, no una aplicación independiente.
- Comunicación de radio con pulsar-para-hablar (PTT).
- Reconocimiento de comandos en español.
- Códigos 10 configurables.
- Solicitud/cancelación de refuerzos y despacho.
- Adaptadores independientes para Policing Redefined, UltimateBackup y StopThePed.
- Gemini interpreta el texto reconocido y devuelve una intención estructurada; el plugin valida la intención antes de ejecutar acciones.
- Configuración local. La API key nunca debe subirse a GitHub.

## Requisitos
- Windows 10/11, Visual Studio 2022 y .NET Framework 4.8 Developer Pack.
- GTA V Legacy, LSPDFR y RAGE Plugin Hook.
- RagePluginHook.dll de la instalación local de RPH.

Define la variable de entorno RAGE_PLUGIN_HOOK_DIR apuntando a la carpeta que contiene RagePluginHook.dll.

## Compilar
1. Instala el .NET Framework 4.8 Developer Pack.
2. Configura RAGE_PLUGIN_HOOK_DIR.
3. Abre src/GrammarPoliceAI/GrammarPoliceAI.csproj en Visual Studio.
4. Compila en Release.
5. Copia el ensamblado a la carpeta de plugins de RAGE Plugin Hook.

La compilación requiere la DLL local de RAGE Plugin Hook; no se incluye aquí.

## Gemini
Copia config/appsettings.example.json a config/appsettings.json y coloca tu clave en el archivo local. Ese archivo está ignorado por Git.

La primera integración de Gemini procesa texto de una transcripción. Esto no es captura de micrófono ni audio en tiempo real: el motor de voz/PTT es un módulo separado que debe integrarse y probarse en Windows. Las API y sus cuotas pueden cambiar.

## Integraciones
Las APIs y versiones de Policing Redefined, UltimateBackup y StopThePed deben comprobarse contra los archivos realmente instalados. No se invocan métodos internos inventados. Cada integración se implementará como adaptador.

## Seguridad
- Gemini nunca ejecuta código ni nombres de métodos.
- Las respuestas se validan contra una lista cerrada de intenciones.
- Las acciones de juego se ejecutan en el hilo/fibra de RPH.
- Las llamadas de red no deben bloquear el hilo del juego.
- Si Gemini no está disponible, los comandos locales deben seguir funcionando.

Proyecto independiente. No incluye ni copia código o recursos propietarios de GrammarPolice; se basa en comportamientos documentados y APIs públicas.
