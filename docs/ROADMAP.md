# Hermes — Hoja de ruta

La hoja de ruta está organizada por reducción de riesgo y validación. No equivale a fechas ni a promesas de entrega.

## Fase 0 — Replanteamiento y especificación
- [x] Establecer Hermes como proyecto propio, separado de la identidad FluidWin.
- [x] Consolidar visión, módulos y experiencia conversada.
- [x] Separar requisitos confirmados de ideas y decisiones pendientes.
- [ ] Validar el documento funcional completo con el usuario.
- [ ] Definir el alcance del primer prototipo.

## Fase 1 — Auditoría de la referencia
- [x] Inventariar el código, dependencias y módulos de FluidWin (auditoría estática; falta compilación/ejecución en Windows).
- [x] Mapear cada módulo a los requisitos de Hermes.
- [x] Clasificar: reutilizar, adaptar, reescribir o descartar.
- [x] Revisar riesgos de integración, recuperación y licencia; la validación de accesibilidad en Windows sigue pendiente.
- [x] Documentar una propuesta preliminar de arquitectura basada en la auditoría.
- [x] Comparar stacks/frameworks y documentar recomendación preliminar (ver `docs/STACK_EVALUATION.md`).
- [ ] Validar la recomendación mediante un prototipo vertical en Windows.
- [ ] Scaffold WinUI 3 creado en la rama `prototype/winui3-vertical-slice`; pendiente compilar y probar en Windows real.

## Fase 2 — Sistema visual y prototipo
- [ ] Definir tokens visuales, tipografía, iconografía, superficies y motion.
- [ ] Diseñar en Figma los flujos principales.
- [ ] Prototipar Dock, selector de Docks, Inicio y Notch.
- [ ] Validar multimonitor y estados interactivos mediante simulación.
- [ ] Acordar dimensiones y comportamiento del Dock, aún pendientes.

## Fase 3 — Base técnica
- [ ] Crear solución y estructura modular aprobadas.
- [ ] Implementar configuración persistente y migrable.
- [ ] Implementar ciclo de vida, salida de emergencia y restauración segura.
- [ ] Añadir diagnóstico local y pruebas automatizadas.
- [ ] Establecer mediciones de rendimiento.

## Fase 4 — Shell esencial
- [ ] Escritorio y Dock.
- [ ] Múltiples Docks y sincronización multimonitor.
- [ ] Inicio y búsqueda integrada.
- [ ] Ventanas, miniaturas y transiciones.
- [ ] Configuración y personalización esencial.

## Fase 5 — Información y controles
- [ ] Notch y barra superior.
- [ ] Notificaciones e historial.
- [ ] Centro de control.
- [ ] Audio y reproductor multimedia.
- [ ] Widgets.

## Fase 6 — Herramientas y robustez
- [ ] Explorador de archivos.
- [ ] Accesibilidad y localización.
- [ ] Rendimiento, estabilidad y compatibilidad.
- [ ] Instalación, actualización, desinstalación y documentación de usuario.

## Regla de avance

Cada módulo debe tener criterios de aceptación, pruebas y estado verificable. No marcar como terminado un diseño, simulación o documento cuando la integración real todavía no existe.
