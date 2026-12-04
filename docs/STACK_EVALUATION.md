# Hermes — Evaluación comparativa de tecnologías

**Fecha:** 2026-12-04  
**Estado:** evaluación preliminar; recomendación técnica no aprobada como decisión de arquitectura.

## 1. Qué necesita resolver la tecnología

Hermes no es una aplicación de escritorio convencional. Debe mantener varias superficies propias (Dock, Inicio, Notch, paneles, widgets y Configuración), coordinar varios monitores y DPI, observar ventanas externas y conectarse con servicios de Windows como audio, multimedia, notificaciones, Shell y búsqueda.

La solución debe equilibrar:

- Control de ventanas y superficies sin interferir innecesariamente con Windows.
- Interfaz visual altamente personalizada, animaciones fluidas y accesibilidad.
- Acceso a Win32, COM, WinRT, DWM, WASAPI y Windows Shell.
- Mantenibilidad y facilidad de desarrollo para un proyecto que crecerá por módulos.
- Instalación y actualización razonables, sin depender de servicios de pago ni conexión permanente.
- Capacidad de diagnosticar fallos y restaurar el estado del sistema.

## 2. Opciones evaluadas

### Opción A — C++ nativo (Win32 + DirectComposition/Direct2D)

**Descripción:** construir tanto las superficies de Hermes como la integración de Windows en C++, utilizando Win32 para ventanas y mensajes, y Direct2D/DirectComposition/DWrite/DWM para renderizado.

**Ventajas**
- Control muy fino del ciclo de vida, estilos, posición, foco y z-order de cada ventana.
- Acceso directo a las APIs que FluidWin ya utiliza.
- Sin una capa de UI administrada obligatoria.
- Adecuado para componentes de integración de bajo nivel y renderizado especializado.

**Desventajas**
- Mayor coste de desarrollo y mantenimiento de interfaz.
- Más trabajo manual para accesibilidad, controles, navegación, estado y escalado.
- Mayor complejidad de gestión de memoria, concurrencia y recursos COM.
- Las iteraciones visuales y la construcción de herramientas de configuración pueden ser más lentas.

**Encaje:** muy bueno para infraestructura Windows y componentes gráficos especializados; menos conveniente como única tecnología de toda la experiencia si el objetivo es iterar rápidamente sobre muchos módulos visuales.

### Opción B — WinUI 3 + C# (.NET) con integración Win32

**Descripción:** construir la interfaz principal con WinUI 3 y C#, utilizando Windows App SDK y APIs de Windows. Añadir una capa de interoperabilidad Win32/COM/WinRT para funciones de shell que necesiten control nativo. Si un subsistema justifica C++, encapsularlo detrás de una interfaz pequeña.

**Ventajas**
- WinUI 3 es la opción nativa que Microsoft recomienda actualmente para nuevas aplicaciones de escritorio Windows.
- Controles XAML, estilos, recursos, enlaces de datos y herramientas .NET facilitan construir y mantener una interfaz modular.
- Puede combinar APIs de Windows App SDK con APIs del Windows SDK; WinUI 3 no sustituye Win32.
- Permite conservar control nativo de ventanas mediante interoperabilidad donde sea necesario.
- C# facilita modelar estado, configuración, eventos, pruebas y servicios de producto.

**Desventajas**
- Windows App SDK añade decisiones de despliegue/runtime y compatibilidad que deben probarse.
- No todas las funciones de Windows están cubiertas por controles WinUI; algunas requieren COM/Win32/WinRT.
- El modelo de ventanas y composición debe validarse para superficies múltiples, transparentes, topmost y con interacción precisa.
- Interoperabilidad C#/C++ aumenta la complejidad si se introduce demasiado pronto.

**Encaje:** mejor equilibrio preliminar entre interfaz moderna, velocidad de desarrollo y acceso al sistema. No elimina la necesidad de una capa Win32 cuidadosamente diseñada.

### Opción C — WPF + C# (.NET) con integración Win32

**Descripción:** utilizar WPF para la interfaz, composición y enlaces de datos; usar Win32/COM para funciones de shell.

**Ventajas**
- Tecnología de escritorio .NET madura y ampliamente documentada.
- Buen modelo de composición, plantillas, estilos, controles personalizados y enlace de datos.
- Ecosistema conocido para aplicaciones Windows tradicionales.
- Acceso a APIs nativas mediante interoperabilidad.

**Desventajas**
- Para una aplicación nueva, Microsoft recomienda WinUI 3 frente a WPF como framework de interfaz.
- Algunas experiencias visuales modernas pueden requerir más trabajo personalizado.
- La integración con APIs modernas de Windows puede mezclar WPF con componentes del Windows App SDK y elevar la complejidad.

**Encaje:** alternativa sólida si el prototipo demuestra que WinUI 3 tiene obstáculos concretos para las superficies de Hermes o si la productividad del equipo favorece WPF. No es la primera opción recomendada para comenzar un proyecto nuevo.

## 3. Comparación resumida

| Criterio | C++ nativo | WinUI 3 + C# | WPF + C# |
|---|---|---|---|
| Control Win32 de bajo nivel | Excelente | Alto mediante interop | Alto mediante interop |
| Construcción de UI modular | Más manual | Muy buena | Muy buena |
| Personalización visual | Excelente, más trabajo | Muy buena | Muy buena |
| Iteración de interfaz | Más lenta | Buena | Buena |
| Accesibilidad y controles | Más trabajo manual | Buen punto de partida | Buen punto de partida |
| Audio/COM/WinRT | Directo | Disponible mediante APIs/interop | Disponible mediante APIs/interop |
| Complejidad global | Alta | Media | Media |
| Adecuación preliminar a Hermes | Parcial | Mejor equilibrio | Alternativa de respaldo |

La tabla es una valoración de ingeniería para los requisitos de Hermes, no una medición de benchmarks. El rendimiento final dependerá de la implementación, composición, frecuencia de actualización, recursos y cantidad de superficies.

## 4. Recomendación preliminar

**Propuesta recomendada para validar: WinUI 3 + C# para la interfaz y lógica de producto, con una capa Windows.Platform basada en Win32/COM/WinRT.**

Principio de diseño:

- C# y WinUI 3: Dock, Inicio, Notch, Centro de control, Configuración, widgets y modelos de interfaz.
- Windows.Platform: ventanas, monitores, DPI, Shell, notificaciones, audio y multimedia a través de APIs documentadas.
- C++ nativo: solo si una prueba concreta demuestra que un subsistema requiere control, rendimiento o interoperabilidad que no conviene implementar en C#.
- Hermes.Core: modelos y reglas de producto independientes de la interfaz.
- Hermes.Storage: configuración versionada y persistencia.

No se recomienda crear desde el primer día una arquitectura multiproceso ni una capa C++ extensa. Empezar con límites claros dentro de una solución modular; separar procesos o introducir C++ solo cuando una necesidad real y medible lo justifique.

## 5. Riesgos que el prototipo debe resolver

1. Crear varias ventanas/superficies de Hermes independientes sin que roben foco indebidamente.
2. Mantener transparencia, esquinas, composición y animaciones sin artefactos.
3. Posicionar Dock y Notch correctamente en monitores con DPI y escalas diferentes.
4. Detectar desconexión/reconexión y cambios de resolución/orientación.
5. Mantener respuesta inmediata al ratón y teclado.
6. Recuperar estado y cerrar todas las superficies sin dejar ventanas huérfanas ni alterar la sesión.
7. Ejecutarse en modo de desarrollo sin privilegios de administrador.
8. Medir memoria, CPU y GPU en reposo y durante animaciones.
9. Comprobar el despliegue: runtime del Windows App SDK, dependencias y funcionamiento sin conexión.

## 6. Prototipo vertical propuesto

Antes de implementar el Dock real, construir una prueba pequeña con:

- Una aplicación WinUI 3 en C#.
- Una ventana principal de diagnóstico.
- Una superficie Dock flotante simulada en el borde inferior.
- Una segunda superficie superior que simule el Notch.
- Enumeración de monitores y DPI.
- Posicionamiento y actualización al conectar/desconectar pantallas.
- Controles para probar transparencia, tamaño y z-order.
- Cierre normal y mecanismo de recuperación.
- Registro local de métricas básicas.

**No incluir todavía:** launcher funcional, sustitución de la barra de tareas, ocultación de la taskbar de Windows, notificaciones reales, audio, persistencia final ni integración profunda con ventanas de terceros.

### Criterios de aceptación del prototipo

- No altera permanentemente el estado de Windows.
- Todas las superficies se cierran limpiamente y no quedan ventanas huérfanas.
- Cambios de monitor/DPI actualizan su geometría sin duplicar ni perder superficies.
- El prototipo sigue respondiendo mientras se animan las superficies.
- No requiere permisos de administrador.
- Se documenta el consumo medido en reposo y con animaciones.
- Se puede ejecutar desde un entorno de desarrollo reproducible.

## 7. Despliegue y compatibilidad

WinUI 3 forma parte del Windows App SDK. La documentación de Microsoft indica que puede usarse en aplicaciones empaquetadas o no empaquetadas, pero estas últimas deben resolver la dependencia del runtime cuando se usa el modo framework-dependent. También existen opciones self-contained, con impacto en tamaño de distribución.

La versión mínima de Windows no queda decidida por esta evaluación. Aunque Windows App SDK tiene compatibilidad documentada con versiones de Windows 10 desde 1809, cada API puede imponer requisitos superiores. Hermes debe elegir su versión mínima después de comprobar las APIs concretas que necesita y el público objetivo.

## 8. Versión del SDK y despliegue para el prototipo

La documentación oficial consultada el **4 de diciembre de 2026** identifica **Windows App SDK 2.7.0** como la versión estable más reciente. El scaffold experimental fija esa versión para que el prototipo sea reproducible; debe revisarse antes de cada actualización importante y no implica que Hermes deba seguir siempre la versión más nueva.

El prototipo usa inicialmente despliegue **unpackaged y self-contained** para evitar depender de que el runtime de Windows App SDK esté instalado por separado en la máquina de prueba. La contrapartida es un resultado de compilación mayor y más consumo de almacenamiento/memoria que un despliegue framework-dependent. Esto es una comodidad de prototipado, no una decisión de distribución. Para Hermes final se compararán:
- MSIX/framework-dependent, con identidad de paquete y runtime gestionado.
- Unpackaged/framework-dependent, que requiere instalar y resolver el runtime.
- Unpackaged/self-contained, más autónomo pero con mayor tamaño y coste de actualización.

La versión mínima del sistema operativo tampoco queda aprobada: el prototipo apunta inicialmente a Windows 10 build 19041 para establecer un suelo de desarrollo, pero la compatibilidad real de cada API se verificará antes de definir soporte oficial.

## 9. Fuentes oficiales consultadas

- Microsoft Learn — WinUI 3: https://learn.microsoft.com/windows/apps/WinUI
- Microsoft Learn — Windows App SDK: https://learn.microsoft.com/windows/apps/windows-app-sdk/
- Microsoft Learn — Descargas y versiones estables de Windows App SDK: https://learn.microsoft.com/windows/apps/windows-app-sdk/downloads
- Microsoft Learn — Múltiples ventanas WinUI: https://learn.microsoft.com/windows/apps/develop/ui/multiple-windows
- Microsoft Learn — Windows developer FAQ: https://learn.microsoft.com/windows/apps/get-started/windows-developer-faq
- Microsoft Learn — Despliegue de aplicaciones no empaquetadas: https://learn.microsoft.com/windows/apps/windows-app-sdk/deploy-unpackaged-apps
- Microsoft Learn — Interoperabilidad de composición nativa: https://learn.microsoft.com/windows/apps/develop/composition/composition-native-interop

## 10. Estado y decisión pendiente

Esta evaluación **no aprueba automáticamente WinUI 3 ni modifica las decisiones de producto**. La recomendación es probar WinUI 3 + C# en un prototipo vertical y compararlo con una pequeña prueba Win32 nativa solo en los puntos donde el control de ventanas/composición pueda ser decisivo.

La arquitectura final, la versión mínima de Windows, el modelo de despliegue y cualquier reutilización de código de FluidWin permanecen pendientes de validación.
