# Hermes

**Un entorno de escritorio propio para Windows.**

Hermes es un shell de escritorio que se ejecuta sobre Windows y aporta una experiencia visual y de productividad coherente: escritorio, Dock, Inicio, Notch, centro de control, notificaciones, widgets, explorador y configuración propios. Windows continúa siendo la base del sistema; Hermes no pretende reemplazar el núcleo ni reimplementar innecesariamente funciones nativas que ya funcionan bien.

> **Estado del proyecto:** definición de producto y experiencia. La especificación recoge decisiones conversacionales confirmadas y separa explícitamente los puntos pendientes. No implica que las funciones estén implementadas.

## Principios

- Identidad visual y de interacción propia de Hermes.
- Fluidez y respuesta inmediata; los efectos nunca deben perjudicar el rendimiento.
- Integración no invasiva con Windows y restauración segura del estado del sistema al cerrar Hermes.
- Organización flexible sin imponer flujos de trabajo.
- Personalización profunda de la experiencia, no un sistema completo de temas.
- Privacidad, funcionamiento local y mínimo uso de recursos.
- Accesibilidad, teclado y ratón como ciudadanos de primera clase.

## Experiencia

- **Escritorio:** minimalista, informativo y configurable, con widgets opcionales.
- **Dock:** barra inferior flotante, múltiples Docks personales, aplicaciones ancladas, carpetas, accesos e indicadores de ventanas y notificaciones.
- **Inicio:** lanzador compacto, buscador amplio, grupos y sección plegable de todas las aplicaciones.
- **Notch:** barra modular superior con hora, fecha opcional, widgets y eventos del sistema.
- **Centro de control:** panel combinado con controles rápidos y notificaciones/historial.
- **Ventanas:** comportamiento tradicional de Windows; Hermes aporta transiciones suaves sin alterar innecesariamente la interacción.
- **Explorador:** experiencia propia compatible con archivos, rutas, unidades y ubicaciones de Windows.
- **Configuración:** centro propio, ordenado y separado de la configuración nativa de Windows.

## Documentación

- [Visión y alcance](docs/PRODUCT_VISION.md)
- [Especificación de experiencia e interacción](docs/UX_SPEC.md)
- [Arquitectura y criterios técnicos](docs/ARCHITECTURE.md)
- [Evaluación comparativa de tecnologías](docs/STACK_EVALUATION.md)
- [Prototipo WinUI 3 (rama experimental)](https://github.com/haukcode/Hermes/tree/prototype/winui3-vertical-slice/prototype/WinUI3)
- [Hoja de ruta](docs/ROADMAP.md)
- [FluidWin como referencia](docs/FLUIDWIN_REFERENCE.md)
- [Auditoría técnica de FluidWin](docs/FLUIDWIN_TECHNICAL_AUDIT.md)
- [Decisiones y estado](docs/DECISIONS.md)

## Relación con FluidWin

FluidWin es la referencia de partida para estudiar soluciones ya probadas en Windows: Dock, Notch, notificaciones, controles de audio, búsqueda, animaciones, multimonitor y restauración segura del sistema. Hermes tiene una identidad, alcance y decisiones de producto propios. No se deben trasladar automáticamente sus diseños, prioridades, limitaciones ni funciones.

La rama `main` contiene la nueva base documental de Hermes. El código original de FluidWin se conserva sin modificaciones en `fluidwin-archive-2026-12-04`; la rama `hermes-shell-rebuild` mantiene el punto de reconstrucción inicial.

## Estado de implementación

Todavía no se declara ninguna característica como implementada por el mero hecho de estar especificada aquí. Cada módulo pasará por definición, prototipo, implementación, pruebas y validación en Windows real.

## Idioma

La documentación principal se mantiene en español durante la definición del producto. La estrategia de localización se decidirá antes de una versión pública.
