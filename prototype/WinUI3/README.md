# Hermes — Prototipo vertical WinUI 3

**Estado:** scaffold experimental. No es todavía una implementación validada ni una decisión definitiva de arquitectura.

## Qué incluye

- Aplicación de control WinUI 3.
- Enumeración de monitores mediante Win32 `EnumDisplayMonitors` y `GetMonitorInfo`.
- Ventanas independientes para simular Dock y Notch.
- Posicionamiento de superficies en el monitor seleccionado.
- Presentadores sin borde ni barra de título.
- Superficie XAML con Acrylic como prueba visual inicial.
- Manifiesto con nivel de ejecución `asInvoker`; no solicita administrador.

## Qué no hace

- No oculta ni modifica la barra de tareas de Windows.
- No captura entradas globales ni instala hooks.
- No cambia el z-order de otras aplicaciones.
- No implementa todavía transparencia real de ventana, zonas de activación, detección dinámica de cambios de pantalla, ni restauración de estado global.
- No implementa Dock, Inicio o Notch funcionales.

## Requisitos de desarrollo

- Windows 10 2004 (build 19041) o posterior; validar en Windows 11 durante el prototipo.
- .NET 10 SDK.
- Visual Studio 2026 con la carga de trabajo de desarrollo de aplicaciones de Windows, o las herramientas equivalentes para compilar WinUI 3.
- Windows App SDK 2.7.0 estable.
- Arquitectura inicial: x64.

## Compilar en Windows

Desde esta carpeta:

```powershell
dotnet restore .\Hermes.Prototype.csproj
dotnet build .\Hermes.Prototype.csproj -c Debug
dotnet run --project .\Hermes.Prototype.csproj
```

El proyecto está configurado como unpackaged y self-contained para evitar depender de una instalación global del runtime Windows App SDK durante la prueba. Esto aumenta el tamaño del resultado de compilación. No representa una decisión de distribución para Hermes.

## Pruebas manuales pendientes

1. Abrir Dock y Notch en el monitor principal.
2. Abrir ambas superficies y comprobar que se mantienen independientes.
3. Cambiar el monitor seleccionado y abrir las superficies en cada pantalla.
4. Probar monitores con coordenadas negativas (pantalla situada a la izquierda o arriba de la principal).
5. Desconectar y reconectar un monitor con la aplicación abierta.
6. Cambiar escalado DPI y resolución.
7. Cerrar cada superficie, cerrar la aplicación y verificar que no quedan ventanas residuales.
8. Registrar CPU, memoria y GPU en reposo y durante movimiento/animación.

## Limitaciones conocidas

Las coordenadas obtenidas por las APIs Win32 son coordenadas de monitor en píxeles. La relación entre estas coordenadas, el espacio de coordenadas de las ventanas WinUI y el escalado DPI debe validarse en hardware real. El prototipo evita asumir que una primera implementación equivale a soporte multimonitor completo.

## Referencias

- [WinUI 3: múltiples ventanas](https://learn.microsoft.com/windows/apps/develop/ui/multiple-windows)
- [Windowing en WinUI y Windows App SDK](https://learn.microsoft.com/windows/apps/develop/ui/windowing-overview)
- [Windows App SDK: despliegue unpackaged](https://learn.microsoft.com/windows/apps/package-and-deploy/unpackage-winui-app)
