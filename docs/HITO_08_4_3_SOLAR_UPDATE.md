# Actualización fotovoltaica — Hito 8.4.3

El modelo `models/HOME_PROJECT_HITO_08_4_3.blend` completa la matriz de 3 × 5 módulos: 15 × 550 Wp = 8.250 Wp = 8,25 kWp. Sustituye la configuración de 14 módulos del Hito 8.3.4, sin iniciar la simulación energética del Hito 8.4.4.

El módulo 15 conserva el marco de 2,278 × 1,134 × 0,035 m y la rotación X de −11° de los módulos existentes. Su centro está en X=6,209, Y=5,573 m; la superficie activa ocupa Z=8,882..9,111 m. No se cambian las posiciones de los otros 14 módulos.

Se prolonga la viga longitudinal este hasta Y=6,22 m y se completa la viga transversal norte con una columna y su placa base. La columna queda a 0,45 m de la baranda este de la escotilla; su placa queda a 0,13 m del canal de drenaje. El módulo conserva aproximadamente 1,97 m sobre la coronación de la baranda. La cubierta y el acceso existentes no se reubican. Las condensadoras permanecen al norte, en Y=8,53..8,87 m, fuera de la proyección del nuevo módulo.

Estas comprobaciones describen el modelo geométrico. No sustituyen el cálculo de cargas, anclajes, viento ni la certificación del acceso técnico ya pendiente en el diseño anterior.

## Áreas y metadatos

El área física de los 15 módulos es 38,749 m² (15 × 2,278 × 1,134), un aumento de 2,583 m². Es área de superficie de módulos, no área útil de piso ni proyección horizontal. La proyección horizontal de sus caras inclinadas es aproximadamente 38,037 m². No se amplían el lote, las losas ni las áreas interiores del cuadro V7.

Los metadatos de escena son `pv_panel_count=15`, `pv_module_wp=550`, `pv_total_wp=8250` y `pv_total_kwp=8.25`. El catálogo consolidado es `PHOTOVOLTAIC_CATALOG.json`.

La validación geométrica y los hashes de las imágenes definitivas se registran en `validation/HITO_08_4_3_BLENDER_VALIDATION.json` y `docs/RENDER_MANIFEST.json`.
