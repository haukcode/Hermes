# FluidWin — Referencia técnica y funcional

## Propósito de esta referencia

FluidWin se utiliza como fuente de aprendizaje y punto de partida técnico. Hermes no es un cambio de nombre de FluidWin. Su visión, prioridades, diseño, organización de producto y decisiones deben responder a los requisitos definidos para Hermes.

## Capacidades observadas en la documentación de FluidWin

- Dock con aplicaciones ancladas, indicadores de ventanas, miniaturas y menús contextuales.
- Notch para hora, notificaciones, volumen, música y temporizador.
- Centro de control con Wi-Fi, Bluetooth, tema, silencio, temporizador, micrófono, notificaciones y otros controles.
- Mezclador de volumen y controles por aplicación.
- Animaciones de minimizar, restaurar, abrir, cerrar y mover ventanas.
- Búsqueda de aplicaciones, archivos, carpetas, ajustes y cálculos.
- Vista general de ventanas y ajuste de ventanas (snap).
- Menús contextuales integrados con opciones de Windows.
- Configuración por módulos y personalización.
- Soporte multimonitor, DPI y restauración del estado de Windows al cerrar o fallar.
- Código C++ y enfoque no invasivo sobre Windows.

## Elementos que pueden servir de referencia

| Área | Aprendizaje que conviene investigar |
|---|---|
| Dock | Ciclo de vida de aplicaciones, miniaturas, comandos y estados de ventana |
| Notch | Eventos del sistema, superficies compactas y expansiones contextuales |
| Centro de control | Integración con conectividad, audio y controles de Windows |
| Ventanas | Animaciones, z-order, restauración y compatibilidad con aplicaciones |
| Búsqueda | Uso del índice de Windows y apertura de resultados |
| Multimonitor | Enumeración de pantallas, DPI mixtos y cambios dinámicos |
| Recuperación | Restauración tras cierre, fallo o terminación forzada |
| Rendimiento | Carga diferida, trabajo en reposo y diagnóstico |

## Diferencias de producto que deben respetarse

- Hermes tendrá múltiples Docks personales, cambio mediante rueda del ratón y sincronización entre monitores.
- El Dock de Hermes permanece abajo y tiene una forma rectangular suavemente redondeada.
- El Inicio de Hermes es único en todos los Docks; solo cambia su color global.
- Hermes tendrá un Inicio con cuadrícula, grupos y «Todas las aplicaciones» plegable.
- El Notch de Hermes prioriza hora centrada, widgets laterales configurables y expansión selectiva.
- El Centro de control y el historial de notificaciones estarán integrados en un mismo panel con secciones plegables.
- Hermes incluye un explorador propio y una configuración propia claramente separada de Windows.
- Hermes conserva las ventanas tradicionales y no convierte escritorios virtuales en eje central.
- La apariencia y los flujos deben derivarse de las decisiones de Hermes, no de capturas ni convenciones de FluidWin.

## Estado de reutilización

No se ha aprobado todavía la reutilización directa de archivos o módulos. Primero debe hacerse una auditoría del código fuente, dependencias, licencias y acoplamientos. Una función documentada no demuestra que su implementación sea segura o reutilizable.
