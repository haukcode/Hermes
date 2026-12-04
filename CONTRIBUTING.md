# Contribuir a Hermes

## Antes de cambiar código

1. Leer [README](README.md), [visión](docs/PRODUCT_VISION.md), [UX](docs/UX_SPEC.md), [arquitectura](docs/ARCHITECTURE.md) y [decisiones](docs/DECISIONS.md).
2. Identificar si el requisito está confirmado, pendiente o es una propuesta.
3. No introducir decisiones de producto o arquitectura como si estuvieran aprobadas.
4. Priorizar cambios pequeños, verificables y reversibles.

## Calidad

- Documentar APIs de Windows y supuestos de compatibilidad.
- Añadir pruebas para lógica y estados.
- Probar recuperación y salida segura cuando un cambio afecte al estado del sistema.
- Medir rendimiento; no inferirlo a partir de una animación fluida en un equipo.
- No incluir datos personales, secretos, tokens ni credenciales en el repositorio.
- Mantener la documentación sincronizada con el comportamiento real.

## Estado

No describir como funcional una característica que solo tenga diseño, documentación o simulación.
