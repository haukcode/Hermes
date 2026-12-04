# Hermes — Arquitectura y criterios técnicos

## Estado

Este documento define restricciones y preguntas técnicas; **no aprueba todavía una arquitectura concreta**. La implementación debe comenzar después de una auditoría técnica del código de referencia y una validación de los requisitos prioritarios.

## 1. Modelo de producto

Hermes es una aplicación/shell de escritorio que se ejecuta sobre Windows. Debe integrarse con el sistema mediante APIs documentadas siempre que sea posible y evitar modificar archivos del sistema operativo.

El cierre normal, un fallo o una terminación forzada no deben dejar la sesión en un estado visual roto. La restauración segura de la barra de tareas, ventanas, foco, transparencia, áreas reservadas y demás estados que Hermes altere es un requisito crítico.

## 2. Principios de arquitectura

- Separar servicios del sistema, estado de usuario, lógica de producto y presentación.
- Mantener módulos desacoplados: Dock, Inicio, Notch, notificaciones, Centro de control, widgets, ventanas, explorador y configuración.
- Un estado de configuración central, versionado y migrable.
- Distinguir estado global de Hermes, estado por monitor y estado por Dock.
- La sincronización entre monitores debe derivarse de una fuente de estado coherente.
- La interfaz debe recuperarse ante desconexión/reconexión de pantallas, cambios de DPI, resolución, orientación, suspensión y reanudación.
- Procesos de fondo mínimos; no hacer trabajo intensivo en reposo.
- Registrar errores útiles sin recolectar datos personales innecesarios.

## 3. Integración con Windows

Investigar y documentar las APIs soportadas para:
- enumeración y cambios de monitores, DPI y áreas de trabajo;
- ventanas, foco, z-order, miniaturas y ciclo de vida;
- aplicaciones instaladas y accesos directos;
- notificaciones y acciones compatibles;
- audio, dispositivos de entrada/salida y mezclador por aplicación;
- búsqueda/indexación de archivos;
- shell namespaces, rutas y operaciones del explorador;
- preferencias de accesibilidad y movimiento reducido;
- inicio de sesión, inicio automático y apagado/cierre de sesión.

No usar inyección en procesos de terceros ni modificar archivos protegidos de Windows como atajo de implementación. Cualquier excepción requiere evaluación de seguridad y aprobación explícita.

## 4. Candidatos tecnológicos

La comparación inicial está documentada en `docs/STACK_EVALUATION.md`.

**Recomendación preliminar, pendiente de validación:** WinUI 3 + C# para la interfaz y lógica de producto, con una capa Windows.Platform que use Win32/COM/WinRT. C++ se reservaría para subsistemas aislados cuando una prueba demuestre una necesidad concreta. WPF + C# permanece como alternativa de respaldo; C++ nativo como referencia para integración y composición de bajo nivel.

Esta recomendación no constituye una decisión de arquitectura aprobada. Antes de elegir stack:
1. Validar el prototipo vertical en Windows real.
2. Comprobar ventanas/superficies múltiples, transparencia, foco, z-order, DPI y multimonitor.
3. Medir consumo y respuesta en reposo y con animaciones.
4. Verificar cierre, recuperación y despliegue sin privilegios innecesarios.
5. Registrar la versión mínima de Windows y las dependencias requeridas.

## 5. Seguridad y recuperación

- No solicitar privilegios de administrador salvo necesidad demostrada y aprobada.
- No modificar permanentemente configuraciones de Windows sin consentimiento informado.
- Guardar el estado original antes de alterar cualquier configuración del sistema.
- Implementar restauración idempotente: ejecutarla más de una vez no debe empeorar el estado.
- Diseñar un mecanismo de salida de emergencia independiente del hilo de interfaz.
- Si Hermes falla durante el arranque, permitir iniciar Windows sin Hermes y recuperar el estado previo.
- No almacenar credenciales, tokens ni datos sensibles en logs o configuración.
- Cualquier actualización debe ser verificable, reversible y explícita para el usuario.

## 6. Rendimiento

Definir presupuestos medibles antes de implementar:
- CPU y memoria en reposo.
- Tiempo de arranque y apertura de paneles.
- Latencia de respuesta a clic/tecla.
- Uso de GPU durante animaciones.
- Coste de widgets y notificaciones.
- Consumo con varios monitores y DPI mixtos.

No se fijan cifras sin medir una línea base en hardware real.

## 7. Calidad y pruebas

- Pruebas unitarias para estado, configuración, sincronización y reglas de interacción.
- Pruebas de integración para APIs de Windows.
- Pruebas de recuperación ante cierre forzado y errores de módulos.
- Matriz de monitores, escalado DPI, resolución, suspensión/reanudación y sesiones.
- Pruebas de accesibilidad, teclado, movimiento reducido y contraste.
- Pruebas de rendimiento en reposo y bajo carga.
- Separar simulaciones de pruebas en Windows real; nunca presentar una maqueta como integración real.

## 8. Decisiones técnicas pendientes

- Versión mínima de Windows.
- Lenguaje y framework de interfaz.
- Límites entre procesos y módulos.
- Estrategia de actualizaciones y firma.
- Persistencia y formato de configuración.
- Modelo de plugins/extensibilidad, si llega a ser necesario.
- Política de telemetría (preferencia inicial: ninguna por defecto).
- Estrategia de distribución, instalación y desinstalación.
