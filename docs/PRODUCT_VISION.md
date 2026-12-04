# Hermes — Visión y alcance del producto

## 1. Propósito

Crear un entorno de escritorio moderno y personal para Windows que unifique las interacciones cotidianas bajo una identidad visual consistente. Hermes debe sentirse como un entorno completo, no como una colección de utilidades independientes.

Windows sigue proporcionando el sistema operativo, compatibilidad de aplicaciones, archivos, dispositivos y servicios. Hermes construye una capa de experiencia sobre esa base.

## 2. Objetivos

1. Hacer que iniciar, encontrar y cambiar entre aplicaciones sea rápido y claro.
2. Dar al usuario control sobre la organización de aplicaciones y espacios de trabajo sin imponer categorías.
3. Integrar información y controles frecuentes de forma discreta.
4. Mantener una interfaz limpia, configurable y coherente.
5. Ofrecer transiciones expresivas, pero nunca a costa de la latencia o estabilidad.
6. Aprovechar servicios de Windows cuando sean fiables, en lugar de duplicarlos.

## 3. No objetivos

- No reemplazar el kernel, el inicio de sesión ni los componentes esenciales de Windows.
- No forzar un modelo de escritorios virtuales o flujos de trabajo separados.
- No convertir el escritorio en un dashboard recargado.
- No duplicar controles nativos sin aportar una mejora clara.
- No imponer temas completos ni una estética rígida.
- No introducir servicios de pago, telemetría invasiva o dependencias online innecesarias.

## 4. Pilares de experiencia

### Identidad
Dock, Inicio, Notch, paneles, ventanas de Hermes, iconografía y animaciones deben compartir un mismo lenguaje visual.

### Rapidez
La interfaz debe responder inmediatamente a clics, teclado y gestos. Las animaciones se interrumpen o adaptan cuando una acción nueva lo requiere; nunca bloquean la interacción.

### Organización flexible
El usuario decide qué aplicaciones, carpetas y accesos aparecen en cada Dock. La estructura no se reorganiza por frecuencia de uso sin permiso.

### Integración con Windows
Hermes debe coexistir con aplicaciones tradicionales, escalado, múltiples monitores, sesiones y cambios de resolución. Debe tener rutas de salida y recuperación seguras.

### Privacidad y eficiencia
Preferir APIs locales y servicios existentes de Windows. Explicar claramente cualquier acceso, permiso o conexión externa que eventualmente se necesite.

## 5. Usuarios y escenarios principales

- Abrir aplicaciones y cambiar entre sus ventanas desde el Dock.
- Mantener Docks distintos para conjuntos de aplicaciones sin perder una identidad común.
- Encontrar aplicaciones, archivos, carpetas y ajustes desde Inicio.
- Consultar notificaciones y actuar sobre ellas sin interrumpir el trabajo.
- Ajustar audio, conectividad y otros controles desde el Notch.
- Organizar archivos con una experiencia propia y compatibilidad con Windows.
- Personalizar apariencia, widgets, comportamiento y distribución de pantallas.

## 6. Criterios de éxito

- Acciones frecuentes más rápidas o igual de rápidas que en Windows.
- Consumo de CPU, RAM y GPU medido y acotado, también en reposo.
- No perder ventanas, archivos ni configuración ante fallos o cierre forzado.
- Comportamiento consistente en distintos DPI, orientaciones y configuraciones multimonitor.
- Todas las funciones esenciales accesibles por teclado y ratón.
- Las funciones documentadas tienen pruebas y estado verificable.
