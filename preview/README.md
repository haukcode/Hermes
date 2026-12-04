# Hermes — Preview interactiva de escritorio

**Estado:** maqueta interactiva de experiencia. No es todavía un shell de Windows ni sustituye la barra de tareas.

## Ejecutar

No requiere instalar dependencias:

1. Abre la carpeta `preview`.
2. Haz doble clic en `index.html`.
3. Se abrirá en tu navegador predeterminado.

También puedes abrir `index.html` desde Visual Studio Code con cualquier servidor estático, pero no es necesario.

## Qué puedes probar

- **Inicio:** pulsa el botón fijo de la izquierda del Dock. Usa el buscador y despliega «Todas las aplicaciones».
- **Aplicaciones:** pulsa un icono del Dock o de Inicio para abrir una ventana simulada. Ciérrala con la X.
- **Notch:** pulsa la hora o la campana para abrir el panel combinado de controles y notificaciones.
- **Controles:** alterna Wi-Fi/Bluetooth/No molestar/Luz nocturna y mueve los controles de volumen y brillo (valores simulados).
- **Múltiples Docks:** gira la rueda del ratón sobre el Dock para recorrer Trabajo, Creatividad y Personal. El contenido y el acento cambian; Inicio permanece fijo.
- **Hora:** muestra la hora y fecha local del equipo.

## Límites explícitos

- Las aplicaciones no se ejecutan realmente.
- Los controles de sistema, notificaciones, volumen, brillo y conectividad son datos/interacciones simulados.
- No se modifica la barra de tareas ni ninguna configuración de Windows.
- Esta preview valida principalmente composición visual y flujos básicos. Las dimensiones y detalles visuales aún pueden ajustarse tras la revisión del usuario.
- No implica aprobación de WinUI 3, HTML u otra tecnología para la arquitectura final de Hermes.

## Siguiente validación

Revisar con el usuario la forma general del Dock, Inicio y Notch antes de trasladar estos comportamientos a una implementación nativa de Windows.
