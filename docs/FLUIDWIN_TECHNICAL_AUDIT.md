# Auditoría técnica de FluidWin como referencia para Hermes

**Fecha:** 2026-12-04  
**Referencia auditada:** rama `fluidwin-archive-2026-12-04`, commit `98584bc059706cbd8cad7b49ec61fc367c49ed32`  
**Alcance:** inventario estático del repositorio, lectura de módulos centrales, compilación declarada, APIs de Windows, licencia y correspondencia con los requisitos de Hermes.

> Esta es una auditoría estática del código y su documentación. No se compiló ni ejecutó FluidWin en Windows durante esta revisión; tampoco equivale a una auditoría formal de seguridad, rendimiento o licencias de cada dependencia.

## 1. Resumen ejecutivo

FluidWin es una referencia técnica valiosa, pero **no es una base que convenga renombrar y continuar sin cambios**. Su implementación demuestra experiencia real en varias áreas difíciles de Windows: ciclo de vida de ventanas externas, Dock, miniaturas DWM, audio por aplicación, controles multimedia, notificaciones, DPI/multimonitor y recuperación tras fallos.

El mayor valor está en los conocimientos y subsistemas concretos, no en conservar la estructura completa. La aplicación está muy concentrada en un único motor y numerosos encabezados grandes, con acoplamiento notable entre Dock, paneles, Notch, Inicio y configuración. Hermes tiene además requisitos diferentes: varios Docks persistentes, sincronizados entre monitores; Inicio propio; un Notch de otro comportamiento; centro de control y notificaciones en un panel común; y un explorador propio, que no aparece implementado en el inventario.

**Recomendación preliminar:** conservar FluidWin íntegro como referencia y crear Hermes como una base modular nueva. Extraer o adaptar capacidades técnicas después de pruebas aisladas, con atribución y licencia preservadas. No copiar el ejecutable ni trasladar directamente el modelo de shell de FluidWin.

## 2. Inventario del repositorio

En el árbol recursivo del commit auditado se encontraron:

- **70 archivos**, aproximadamente **9,87 MB** en total.
- **46 encabezados C++** (`.h`) y un archivo principal C++ (`fluidwin.cpp`).
- Un script de compilación PowerShell (`compila.ps1`).
- Documentación README en inglés y turco.
- 11 GIF de demostración, tres fondos JPG, iconos y recursos.
- No se encontraron archivos de proyecto CMake, Visual Studio, solución MSBuild, manifiestos de paquetes, pruebas automatizadas ni workflows de CI en ese árbol.

La estructura es principalmente plana: muchos módulos están en encabezados en la raíz. El archivo `fluidwin.cpp` tiene alrededor de 5.100 líneas; `dock.h`, alrededor de 4.900; `centro.h`, alrededor de 2.670; `impostazioni.h`, alrededor de 1.480; y `notch.h`, alrededor de 1.500. Esto no demuestra por sí solo mala calidad, pero aumenta el coste de separar responsabilidades y probar módulos de forma independiente.

### Módulos relevantes

| Archivo | Responsabilidad observada | Relación con Hermes |
|---|---|---|
| `fluidwin.cpp` | Arranque, ciclo de mensajes, hooks de ventanas, animaciones, guardián y restauración | Referencia crítica de integración y recuperación; no trasladar como núcleo |
| `dock.h` | Dock, aplicaciones, ventanas, superficies, estado y coordinación con paneles | Requiere adaptación profunda; muy acoplado |
| `genio.h` | Efecto de animación GPU para miniaturas de ventanas | Candidato técnico aislable, no requisito visual |
| `anteprime.h` | Miniaturas de ventanas | Candidato para investigar/reutilizar |
| `notch.h` | Hora, volumen, notificaciones, música y temporizador | Reutilizar aprendizajes; rediseñar interacción y composición |
| `centro.h` | Centro de control, notificaciones, calendario y vistas de panel | Adaptar componentes; el modelo de pestañas no coincide |
| `launcher.h` | Lanzador y lista/búsqueda de aplicaciones | Referencia parcial para Inicio |
| `ricerca.h` | Búsqueda de apps, archivos, ajustes y cálculos | Candidato para búsqueda local; separar funciones no deseadas |
| `mixer.h` | Mezclador de audio por salida y aplicación mediante WASAPI | Candidato fuerte |
| `musica.h` | Sesiones multimedia de Windows | Candidato fuerte |
| `notifiche.h` | Lectura de notificaciones de Windows | Candidato condicionado a permisos y privacidad |
| `widget.h` | Datos de clima y noticias mediante red | No copiar como comportamiento predeterminado |
| `sistema.h` | Radios, tema, audio y brillo | Adaptar por API y compatibilidad |
| `sensori.h` | Batería, micrófono, webcam y auriculares | Candidato parcial |
| `panoramica.h` | Vista general de ventanas con miniaturas DWM | Opcional; no es eje de Hermes |
| `affianca.h` | Sustitución temporal del Snap de Windows | No trasladar por defecto |
| `impostazioni.h` | Configuración y persistencia en Registro bajo FluidWin | No reutilizar esquema ni identidad |
| `aggiorna.h` | Actualización desde releases de GitHub | Diseñar un mecanismo propio más adelante |
| `menu.h`, `destro.h` | Menús contextuales y sustitución visual del menú derecho | No es requisito central; mantener Windows por defecto |
| `appunti.h` | Historial del portapapeles en memoria | Función no prioritaria/no definida para Hermes |
| `cursori.h` | Instalación temporal de paquetes de cursores | Fuera del alcance confirmado |
| `jumplist.h` | Jump Lists y accesos recientes | Puede aportar compatibilidad de aplicaciones |

## 3. Stack y compilación observados

El script `compila.ps1` compila con **MSYS2 UCRT64 y MinGW-w64 g++**, en modo C++20 (`-std=gnu++20`), optimización `-O2`, y genera un ejecutable Windows con recursos de icono. No se encontró un sistema de build multiplataforma ni una definición CMake/MSBuild en el inventario.

La implementación utiliza APIs y tecnologías de Windows, entre ellas:

- Win32 para ventanas, mensajes, registro, hooks, hotkeys y ciclo de vida.
- DWM para atributos, composición y miniaturas.
- Direct2D, DirectWrite, Direct3D 11, DXGI y DirectComposition para dibujo y animaciones.
- COM y WASAPI para dispositivos y sesiones de audio.
- Windows Runtime/WinRT para controles multimedia, radios y notificaciones.
- Windows Shell para aplicaciones, carpetas, accesos directos, Jump Lists y AppBar.
- WinHTTP para consultas de clima, noticias y actualizaciones.

El script enlaza bibliotecas del SDK de Windows como `d3d11`, `dxgi`, `dcomp`, `d2d1`, `dwrite`, `dwmapi`, `shell32`, `ole32`, `propsys`, `runtimeobject`, `setupapi`, `winhttp`, entre otras.

**Lectura para Hermes:** C++/Win32 es un candidato probado para integración de bajo nivel, pero esta auditoría no demuestra que sea la mejor opción para toda la interfaz. Antes de decidir el stack de Hermes se debe comparar mantenibilidad, accesibilidad, escalado, productividad de desarrollo, compatibilidad y coste de separar procesos/módulos.

## 4. Qué conviene aprovechar, adaptar o reconstruir

### A. Candidatos fuertes para reutilización técnica controlada

1. **Mezclador WASAPI — `mixer.h`**  
   Implementa volumen por dispositivo y por sesión/aplicación, agrupando sesiones de una misma app. Coincide directamente con el mezclador solicitado para Hermes. Antes de integrarlo: extraer una interfaz independiente, revisar ciclo de vida COM, cambios de dispositivo, sesiones que aparecen/desaparecen y accesibilidad.

2. **Controles multimedia — `musica.h`**  
   Usa GlobalSystemMediaTransportControlsSessionManager para metadatos y transporte multimedia. Encaja con el reproductor del Notch/Centro de control. Debe separarse de la presentación actual y probarse con distintas aplicaciones y sesiones.

3. **Miniaturas DWM — `anteprime.h` y `panoramica.h`**  
   La API de miniaturas de DWM evita mover ventanas reales para mostrarlas en una vista previa. Puede apoyar las miniaturas del Dock y el selector de ventanas. Hay que revisar DPI, ventanas destruidas, ventanas protegidas y limpieza de handles.

4. **Búsqueda local — `ricerca.h` e `indice.h`**  
   Consulta el índice de Windows para archivos y combina resultados de aplicaciones y ajustes. Es una base útil para la búsqueda de Inicio, pero hay que retirar o separar cálculo y búsqueda web si no forman parte del alcance inicial.

5. **Seguimiento de ventanas y monitores — `fluidwin.cpp`, `dock.h`, `vetro.h`**  
   Hay experiencia en WinEvent hooks, enumeración de ventanas, DPI y cambios de pantalla. Debe convertirse en un servicio independiente del Dock y validarse con varios monitores, desconexiones, Explorer reiniciado, sesiones remotas y cambios de escala.

6. **Renderizado de superficies/animaciones — `vetro.h`, `vetro_dock.h`, `genio.h`**  
   Direct2D/DirectComposition y D3D11 proporcionan técnicas aprovechables para superficies translúcidas y animaciones. Reutilizar primero componentes gráficos aislados, no la lógica que oculta o altera ventanas de otras aplicaciones.

7. **Sensores y controles del sistema — `sistema.h`, `sensori.h`**  
   Pueden servir como referencia para batería, micrófono, webcam, radios y selección de dispositivos. Algunas rutas usan interfaces no documentadas o información del Registro; cada función debe evaluarse por compatibilidad y estabilidad antes de adoptarse.

### B. Adaptar profundamente

- **Dock (`dock.h`):** su modelo se centra en un Dock que sustituye la barra de tareas y puede moverse entre pantallas. Hermes necesita múltiples Docks persistentes, colección propia por Dock, cambio por rueda, Inicio fijo e idéntico y sincronización simultánea en todos los monitores. No es una modificación pequeña.
- **Notch (`notch.h`):** el actual prioriza un notch negro unido al borde superior, con interacciones que sustituyen OSD y banners. Hermes requiere barra modular, hora centrada, widgets laterales configurables, expansión selectiva y panel contextual. Conviene reutilizar integración de eventos, no su composición.
- **Centro de control (`centro.h`):** FluidWin organiza vistas como pestañas. Hermes requiere un único panel vertical con Centro de control y notificaciones como secciones plegables independientes.
- **Inicio (`launcher.h`):** FluidWin tiene un lanzador de aplicaciones, pero Hermes necesita cuadrícula libre, grupos/carpetas, anclajes y «Todas las aplicaciones» plegable. Reutilizar descubrimiento de apps, no la interfaz ni el estado.
- **Configuración (`impostazioni.h`):** la persistencia está vinculada a `HKCU\\Software\\FluidWin\\Impostazioni` y a opciones de FluidWin. Hermes debe tener esquema propio, versionado y migrable, sin claves ni nombres heredados.
- **Notificaciones (`notifiche.h` y `centro.h`):** la lectura de notificaciones de Windows puede requerir permiso de privacidad explícito. La clasificación importante/normal/silenciosa, historial y tiempos de Hermes son diferentes y deben construirse por separado.

### C. No trasladar en la primera versión

- Sustitución del Snap de Windows (`affianca.h`), porque Hermes acordó conservar el comportamiento nativo de ventanas y no convertir el reemplazo de Snap en objetivo.
- Sustitución del menú contextual de Windows (`menu.h`, `destro.h`), porque no es un requisito confirmado y puede afectar compatibilidad.
- Instalación temporal de paquetes de cursores (`cursori.h`), no definida como parte de Hermes.
- Shelf de archivos en el Notch, pila de Descargas/Papelera, launcher de juegos, noticias y clima online por defecto: no forman parte del alcance confirmado o necesitan decisión explícita.
- Actualizador de FluidWin (`aggiorna.h`) y cualquier referencia a releases, nombre de ejecutable, clave de Registro o identidad FluidWin.

### D. Reconstruir como módulos propios

- Estado y almacenamiento de múltiples Docks, sus colores, colecciones y sincronización.
- Modelo visual y de interacción de Inicio.
- Modelo de Notch, eventos y panel contextual.
- Centro de control combinado con notificaciones/historial.
- Configuración Hermes y migraciones de esquema.
- Explorador de archivos propio: no se encontró un módulo de explorador de archivos completo en el inventario.
- Identidad visual, iconos, tipografía, motion y localización.

## 5. Riesgos técnicos y de producto detectados

### 5.1 Modificación de estado global de Windows

El código oculta las ventanas de la barra de tareas de Windows (`Shell_TrayWnd` y `Shell_SecondaryTrayWnd`), reserva espacio con AppBar y puede alterar el comportamiento de Snap durante la sesión. También modifica temporalmente propiedades de ventanas externas: transparencia, estilos layered, animaciones DWM y estado topmost.

FluidWin contiene mecanismos explícitos de recuperación: propiedades marcadoras en ventanas, persistencia de ciertos estados en Registro, un proceso guardián, restauración al inicio/salida y rutas de emergencia. Es una experiencia valiosa, pero evidencia que el modelo de integración puede dejar Windows en un estado alterado si falla un paso.

**Requisito para Hermes:** minimizar cambios globales; cada cambio debe tener un propietario, estado original registrado, restauración idempotente y pruebas de cierre normal, crash, terminación forzada, reinicio de Explorer y reinicio del equipo. El Dock de Hermes no debe ocultar la barra de Windows por defecto hasta demostrar que la integración alternativa es segura y reversible.

### 5.2 Dependencia de permisos de privacidad

El lector de notificaciones documenta que necesita autorización del usuario en la configuración de privacidad de Windows y no solicita el permiso por sí solo. Hermes debe explicar este permiso, ofrecer un modo degradado y nunca asumir acceso.

### 5.3 Servicios de red

El módulo de widgets consulta Open-Meteo y feeds RSS; el actualizador consulta GitHub y descarga releases. Hermes prioriza privacidad, eficiencia y funcionamiento local. Estas conexiones deben permanecer fuera del núcleo y desactivadas o ausentes por defecto hasta definirlas.

### 5.4 Compatibilidad y APIs

El código usa APIs Win32/COM/WinRT, además de alguna interfaz identificada en comentarios como no documentada (por ejemplo, selección de dispositivo de audio vía IPolicyConfig). No se debe asumir que todas las funciones se comportan igual en cada versión de Windows, hardware, sesión remota o entorno corporativo.

### 5.5 Pruebas y reproducibilidad

No se encontraron pruebas automatizadas ni configuración CI en el árbol auditado. Tampoco se ejecutó el script de compilación en esta auditoría. Antes de reutilizar código se requiere una prueba de compilación reproducible y pruebas aisladas por subsistema en Windows real.

## 6. Licencia y atribución

El archivo `LICENSE` declara **MIT License**, con copyright 2026 Clooudy. La licencia permite usar, modificar y distribuir el software, siempre que se conserve el aviso de copyright y el texto de licencia en copias o partes sustanciales.

Esto hace viable estudiar reutilización de código bajo MIT, pero no elimina la obligación de conservar atribución. Si se copian archivos o fragmentos sustanciales, Hermes deberá conservar el aviso y documentar claramente qué partes derivan de FluidWin. Esta revisión no verificó licencias de herramientas externas instaladas en el entorno de compilación ni de recursos externos no incluidos en el repositorio.

## 7. Recomendación de arquitectura para la siguiente etapa

**Propuesta, no decisión aprobada:** construir Hermes como una solución modular nueva, manteniendo una capa de integración Windows separada de la interfaz y de la lógica de producto.

Posible separación conceptual:

1. **Hermes.App / Lifecycle:** inicio, instancia única, ciclo de vida, diagnóstico y salida segura.
2. **Windows.Platform:** monitores/DPI, ventanas, Shell, notificaciones, audio, multimedia, accesibilidad y permisos.
3. **Hermes.Core:** modelos de Dock, aplicaciones, ventanas, notificaciones, preferencias y eventos; sin dependencias de UI.
4. **Hermes.UI:** Dock, Inicio, Notch, Centro de control, widgets, explorador y Configuración.
5. **Hermes.Storage:** configuración versionada, perfiles de Dock y preferencias.
6. **Hermes.Tests:** pruebas unitarias y pruebas de integración Windows.

No se recomienda decidir todavía C++ puro, WinUI, WPF u otra combinación. El siguiente trabajo técnico debe comparar dos o tres opciones sobre un prototipo vertical pequeño: una ventana transparente de Hermes, detección multimonitor/DPI, una superficie Dock simulada y cierre/restauración seguros. El criterio de selección debe ser mantenibilidad y estabilidad, además de rendimiento.

## 8. Plan de validación antes de reutilizar código

1. Obtener un entorno Windows de desarrollo y compilar el commit archivado sin cambios.
2. Registrar versión de Windows, compilador, SDK, comandos y resultado exacto.
3. Ejecutar FluidWin aislado y comprobar el comportamiento de cierre normal, crash y restauración.
4. Extraer primero el mezclador WASAPI, sesiones multimedia y miniaturas DWM como pruebas independientes.
5. Probar notificaciones solo después de explicar y conceder el permiso de Windows.
6. Medir CPU/RAM en reposo y durante animaciones, con uno y varios monitores.
7. Comparar alternativas de interfaz y definir límites entre procesos.
8. Aprobar una arquitectura y una política de reutilización antes de copiar subsistemas a la nueva base.

## 9. Conclusión

FluidWin aporta una base de conocimiento técnica considerable y varias piezas con valor real. No aporta un explorador Hermes, el modelo de múltiples Docks, el Inicio definido, ni la organización de Notch/Centro de control que se acordó. Su núcleo también mezcla muchas responsabilidades y realiza cambios globales de Windows que Hermes debe tratar con especial cautela.

**Decisión recomendada:** mantener FluidWin archivado como referencia; desarrollar Hermes en una base limpia; extraer solo subsistemas pequeños, probados y compatibles con los requisitos. La elección de stack y cualquier reutilización sustancial quedan pendientes de una comparación técnica y validación en Windows.
