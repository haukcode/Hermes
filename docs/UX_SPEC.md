# Hermes — Especificación de experiencia e interacción

Este documento consolida los requisitos conversados. «Confirmado» indica una decisión expresada o aceptada por el usuario. Los aspectos no resueltos se marcan como pendientes y no deben implementarse como si ya estuvieran aprobados.

## 1. Escritorio

- Estética minimalista e informativa: fondo, Dock y pocos elementos.
- Widgets opcionales y configurables; no convertir el escritorio en un panel saturado.
- Los iconos del escritorio no serán el mecanismo principal de acceso a aplicaciones.

## 2. Dock

### Forma y posición
- Dock tradicional, siempre en el borde inferior.
- Rectángulo horizontal alargado con esquinas ligeramente redondeadas; no una cápsula.
- Separación pequeña y configurable respecto del borde inferior.
- Fondo personalizable: opacidad/transparencia, desenfoque y color. Apariencia translúcida elegante por defecto.
- El ancho se adapta al número de elementos. El tamaño de los iconos no se reajusta automáticamente: respeta el tamaño elegido.
- Los elementos y controles no deben mostrar marcos permanentes innecesarios.

### Visibilidad
- Visible en escritorio normal.
- Se oculta cuando una aplicación está maximizada o a pantalla completa.
- Una zona de activación en el borde inferior permite mostrarlo temporalmente incluso sobre una aplicación maximizada o a pantalla completa.
- Al retirar el cursor, vuelve a ocultarse cuando corresponda.

### Contenido y organización
- Inicio, aplicaciones ancladas manualmente, carpetas personalizadas, separadores y accesos directos.
- No anclar automáticamente por frecuencia de uso.
- Reordenación mediante arrastrar y soltar.
- Crear, renombrar y eliminar carpetas; elegir icono de carpeta; ajustar tamaño y espaciado.
- Indicadores de aplicaciones abiertas, aplicación en primer plano y notificaciones por aplicación.
- Al pasar el cursor por una aplicación, mostrar miniaturas de sus ventanas.
- Clic: si no hay ventanas, iniciar; si hay una, traerla al frente; si hay varias, abrir selector de ventanas.
- Menú contextual con acciones pertinentes de la aplicación.

### Múltiples Docks
- Se crean y guardan desde Configuración de Hermes.
- Cada Dock conserva su propia colección de aplicaciones, carpetas, separadores y accesos.
- El usuario cambia manualmente de Dock pulsando la rueda del ratón sobre el Dock.
- Durante el selector, los iconos se ocultan y aparece el nombre del Dock centrado dentro del Dock.
- Los puntos de cantidad/posición se muestran fuera del Dock, encima de él.
- Girar la rueda recorre los Docks; el nombre y el punto activo cambian con animación.
- Al dejar de girar durante un breve instante, se confirma automáticamente y se restaura la distribución normal. No usar tarjetas ni un selector externo.
- Inicio permanece a la izquierda, separado visualmente, idéntico en todos los Docks.
- Solo el color de Inicio es personalizable globalmente; su forma, icono, diseño, dimensiones y posición permanecen fijos.
- El resto de elementos cambia según el Dock activo.
- Cada Dock tiene nombre. Icono identificativo y descripción son ideas pendientes, no requisitos aprobados.
- Cada Dock tiene un color identificativo sutil aplicado al indicador activo, puntos del selector, detalles de animación y acentos en Configuración. No altera el fondo, la transparencia ni los iconos de aplicaciones.
- Color seleccionable desde una paleta o mediante un color personalizado.

### Monitores
- Dos modos: «Mostrar solamente en pantalla principal» y «Mostrar en todas las pantallas».
- Si se desconecta un monitor, Hermes adapta la visualización automáticamente; al reconectarlo, reaparece según el modo elegido.
- No se requiere selección manual de monitores.
- En modo todas las pantallas, cada monitor presenta su Dock visual independiente, pero todos están sincronizados: mismo Dock activo, contenido, organización y personalización. Cambiar de Dock en uno cambia en todos.
- Tamaño, espaciado y márgenes detallados del Dock: pendiente de definición.

## 3. Inicio

- Lanzador de aplicaciones con buscador.
- Aplicaciones ancladas y grupos/carpetas personalizados.
- Cuadrícula libre.
- «Todas las aplicaciones» es una sección plegable para mantener la interfaz limpia.
- Diseño compacto por defecto y ampliable.
- Arrastrar y soltar para anclar y organizar.
- Búsqueda de alcance similar a Windows: aplicaciones, archivos, carpetas, configuración, herramientas y funciones del sistema. Aprovechar la indexación y capacidades existentes de Windows cuando sea posible.
- Perfil, notificaciones y controles de sistema se ubican en Notch/Centro de control, no en Inicio.

## 4. Notch y barra superior

### Barra compacta
- Isla/barra modular en la zona superior central.
- Hora centrada y siempre visible.
- Fecha opcional debajo de la hora, con formato configurable.
- Widgets configurables a ambos lados.
- Elementos laterales independientes, reordenables y añadibles/quitables mediante arrastrar y soltar.
- Diseño de línea/outline, sin marcos ni fondos permanentes. Hitboxes amplias e invisibles; al pasar el cursor o hacer clic aparece una shadowline sutil.
- Animaciones discretas y coherentes.

### Expansión y eventos
- Permanece compacta por defecto.
- Se expande automáticamente ante notificaciones importantes.
- Otros eventos del sistema pueden configurarse individualmente; por defecto, cambios de volumen, Wi-Fi, Bluetooth y similares no fuerzan expansión.
- Personalizar tamaño, apariencia, opacidad/transparencia, claro/oscuro, eventos que expanden, duración, controles visibles y si puede ocultarse.
- Reproductor multimedia: canción, artista, carátula, play/pausa, anterior/siguiente, estado y aplicación de origen. Controlar distintas aplicaciones compatibles.
- La expansión automática por actividad multimedia es opcional y desactivada por defecto.
- Los dispositivos de entrada/salida de audio se seleccionan dentro de opciones desplegables, no en el primer nivel.
- Pulsar volumen expande el Notch hacia abajo con control horizontal del volumen general y mezclador desplegable con controles horizontales por aplicación.
- Wi-Fi, Bluetooth, batería y otros iconos abren paneles contextuales.
- Solo un panel contextual abierto a la vez. Abrir otro cierra el anterior; pulsar el activo lo contrae; clic fuera lo cierra y devuelve el Notch a compacto.

## 5. Notificaciones

- Centro de notificaciones propio.
- Tres comportamientos:
  - Importantes: expanden el Notch.
  - Normales: tarjetas flotantes discretas.
  - Silenciosas: solo aparecen en el centro de notificaciones.
- Todas permanecen en el historial.
- Preferencias persistentes y granulares por aplicación.
- Acciones rápidas cuando la notificación las soporte; pulsarla puede abrir la aplicación de origen.
- Excepción contextual para ocultar contenido sensible al compartir pantalla y restaurar la preferencia después.
- Máximo dos notificaciones visibles simultáneamente.
- Si hay varias, alternan cada 3 segundos; una notificación individual dura 4 segundos; la última permanece 4 segundos adicionales y después se retrae.
- Los tiempos son configurables.
- Los nombres y niveles concretos de perfiles por aplicación siguen pendientes.

## 6. Centro de control

- Se abre al pulsar el Notch.
- Panel combinado: Centro de control arriba y notificaciones/historial debajo, con scroll vertical.
- Son secciones plegables independientes, no pestañas.
- Algunos controles rápidos se muestran inicialmente; el resto queda en una sección desplegable.
- Controles rápidos personalizables y reordenables.
- En la parte superior: botones fijos y apartado de usuario con foto, hora y accesos de configuración.
- Pulsar foto/nombre abre directamente Perfil en Configuración de Hermes.
- Energía, bloqueo y cerrar sesión son acciones independientes.
- El panel crece según el contenido hasta una altura máxima; después usa scroll interno.
- Audio: salida (auriculares, altavoces, monitores), entrada (micrófonos), volumen, dispositivo activo y ajustes de sonido. Selector de dispositivos dentro de secciones desplegables.
- Volumen: control general horizontal y mezclador horizontal por aplicación.

## 7. Ventanas

- Mantener el comportamiento tradicional de ventanas de Windows: barra de título, bordes, minimizar, maximizar y cerrar.
- Hermes personaliza principalmente animaciones y transiciones.
- Apertura, cierre, minimizar y restaurar con movimientos fluidos, aceleración y desaceleración progresivas.
- No retrasar la interacción ni interferir con ventanas que dibujan su propia interfaz.
- No imponer escritorios virtuales propios. Conservar la función nativa de Windows.

## 8. Explorador de archivos

- Explorador propio de Hermes.
- Familiar y mejorado, con estética minimalista.
- Panel lateral con ubicaciones y carpetas; navegación por rutas; área principal amplia para archivos.
- Compatibilidad con unidades, carpetas, archivos y ubicaciones de Windows.
- Pestañas opcionales y desactivables; permitir ventanas independientes.
- Vista previa opcional.
- Búsqueda integrada, aprovechando el índice de Windows cuando sea posible.

## 9. Configuración

- Estructura familiar a Configuración de Windows, más limpia.
- Categorías en panel lateral, área principal, buscador y agrupación lógica.
- Separar configuración de Hermes y configuración nativa de Windows.
- Foto/nombre de usuario abre Perfil directamente.
- Accesos de energía, bloqueo y cerrar sesión independientes.

## 10. Personalización

- No se plantea un sistema completo de temas.
- Opciones previstas: claro/oscuro, fondo, color de acento, transparencia/efectos, tamaños de iconos, apariencia y comportamiento del Dock, velocidad/estilo de animaciones y elementos del escritorio.
- Personalización avanzada sin fragmentar la coherencia visual.

## 11. Widgets

- Modulares, opcionales y configurables.
- Catálogo inicial propuesto: reloj/fecha, calendario, clima, notas rápidas, monitor CPU/RAM y accesos directos. El catálogo no está cerrado.
- Añadir/quitar, mover, cambiar tamaño u ocultar todos.
- Configuración por widget: opacidad/transparencia, claro/oscuro, colores/fondos, bordes, apariencia y efectos.
- Rejilla flexible/adaptativa con tamaños variables y posición persistente.
- Libertad de colocación con alineación precisa, evitando colisiones y sin reorganizar arbitrariamente otros widgets.
- Eficiencia: no sacrificar rendimiento.

## 12. Accesibilidad y coherencia

- Interacción por teclado y ratón; foco visible y hitboxes generosas.
- Respetar las preferencias de movimiento reducido del sistema.
- No depender exclusivamente del color para comunicar estados.
- El mismo lenguaje de animación, superficies, sombras, iconos y espaciado debe aplicarse a Dock, selector, Notch y paneles.
