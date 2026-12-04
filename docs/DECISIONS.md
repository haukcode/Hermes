# Hermes — Decisiones y estado

Este registro diferencia decisiones confirmadas de propuestas y cuestiones abiertas. Una recomendación técnica no se convierte en decisión hasta que el usuario la aprueba.

## Decisiones confirmadas

| ID | Decisión | Estado |
|---|---|---|
| H-001 | Hermes es un shell propio que funciona sobre Windows; Windows sigue siendo la base tecnológica. | Confirmada |
| H-002 | Hermes se diseña desde cero y no conserva la identidad de FluidWin. FluidWin queda como referencia técnica/funcional. | Confirmada |
| H-003 | El Dock va siempre abajo, con forma rectangular alargada y esquinas ligeramente redondeadas. | Confirmada |
| H-004 | El Dock se oculta con aplicaciones maximizadas o a pantalla completa y reaparece desde una zona de activación inferior. | Confirmada |
| H-005 | El Dock admite múltiples configuraciones personales, cambio mediante rueda y sincronización entre monitores. | Confirmada |
| H-006 | Inicio es idéntico en todos los Docks; solo su color puede personalizarse globalmente. | Confirmada |
| H-007 | El Dock ofrece modo de pantalla principal o todas las pantallas; se adapta a desconexiones/reconexiones. | Confirmada |
| H-008 | Inicio incluye búsqueda, aplicaciones ancladas, grupos y sección plegable «Todas las aplicaciones». | Confirmada |
| H-009 | El Notch tiene hora centrada, fecha opcional y widgets laterales reordenables. | Confirmada |
| H-010 | Notificaciones importantes expanden el Notch; normales son discretas y silenciosas solo quedan en el historial. | Confirmada |
| H-011 | Centro de control y notificaciones comparten panel con secciones plegables y scroll vertical. | Confirmada |
| H-012 | Ventanas mantienen el comportamiento tradicional de Windows; Hermes personaliza transiciones. | Confirmada |
| H-013 | Escritorios virtuales nativos se conservan, sin convertirlos en función central propia. | Confirmada |
| H-014 | Hermes tendrá un explorador propio compatible con rutas, unidades y ubicaciones de Windows. | Confirmada |
| H-015 | Configuración de Hermes será propia, ordenada y separada de la configuración nativa de Windows. | Confirmada |
| H-016 | Widgets serán opcionales, configurables y eficientes. | Confirmada |

## Requisitos confirmados que necesitan definición detallada

- Tamaño de iconos, altura, espaciado y márgenes internos del Dock.
- Catálogo inicial definitivo de widgets.
- Perfiles y nombres de niveles de notificación por aplicación.
- Catálogo y orden inicial de controles del Centro de control.
- Opciones finales de personalización y accesibilidad.

## Decisiones técnicas pendientes

- Versión mínima de Windows.
- Lenguaje/framework y arquitectura de interfaz.
- Qué partes de FluidWin se reutilizan, adaptan, reescriben o descartan.
- Instalación, actualización, firma y distribución.
- Formato y ubicación de configuración.
- Estrategia de pruebas automatizadas y compatibilidad.

## Propuestas, no decisiones

- Mantener C++/Win32 como candidato para integración de bajo nivel por ser la tecnología de FluidWin.
- Evaluar WinUI 3 + C# como interfaz principal, con una capa Win32/COM/WinRT y C++ solo para subsistemas justificados; la recomendación sigue pendiente de prototipo.
- Preferir APIs documentadas y evitar inyección en procesos de terceros.
- No incluir telemetría por defecto.
- Implementar una salida de emergencia independiente del hilo principal.

Estas propuestas requieren evaluación y aprobación cuando se concrete la arquitectura.
