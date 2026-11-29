# HOME PROJECT — Vivienda Familiar Esquinera (2 Plantas)

Transformación arquitectónica y visualización fotorrealista de una vivienda esquinera de una planta en el **Caribe colombiano** hacia una residencia contemporánea de dos plantas (`90 m²` de lote provisional · `8,00 × 11,25 m`), desarrollada paramétricamente mediante **Blender 5.3.0 Beta**, **Python (`bpy` / `bmesh`)**, **Blender MCP 2.0** y **Cycles + NVIDIA OptiX (RTX 5070 Ti)**.

![Perspectiva Esquinera Diurna 4K](renders/hito_05_v2/01_ESQUINA_DIA_4K.png)

---

## Visión del Proyecto

| Parámetro | Especificación |
| :--- | :--- |
| **Lote provisional** | `8,00 × 11,25 m` (`90,00 m²`, esquinero con 2 fachadas) |
| **Primera planta** | `59,74 m²` útiles cubiertos (`75,85 m²` incluyendo terraza frontal y patio) |
| **Segunda planta** | `80,00 m²` brutos (`8,00 × 10,00 m`, `68,02 m²` útiles) |
| **Programa** | `4` habitaciones independientes · `3` baños completos · Garaje derecho (`Suzuki Swift Dzire 2023` + `Suzuki V-Strom 250 SX`) |
| **Altura libre** | `2,70 m` por planta (`2,90 m` entre pisos) |
| **Preparación energética y Unity** | `6` paneles solares + reserva de ampliación (`10,53 m²`), domótica conceptual y mallas UV/FBX-ready |

---

## Evolución por Hitos

### Progreso General (50 % completado)

- [x] **Hito 0** — Integración tecnológica (Blender 5.3 + MCP 2.0 + Cycles OptiX)
- [x] **Hito 1 / 1.1 / 1.2** — Distribución arquitectónica, contextualización de lote esquinero y consolidación con garaje frontal derecho
- [x] **Hito 2** — Volumetría completa, escalera funcional (`1,00 m` de desembarco), estructura conceptual y recorrido virtual (`48 s`)
- [x] **Hito 3** — Fachadas contemporáneas, celosías tropicales, piedra natural, iluminación nocturna y cubierta fotovoltaica
- [x] **Hito 4** — Interiorismo completo, vehículos a escala real, preinstalación energética y domótica conceptual
- [x] **Hito 5 / 5.1** — Renderizado fotorrealista (`AgX` + `Cycles OptiX` en `4K`) e integración de recursos CC0 de **Poly Haven** + contexto urbano
- [ ] **Hito 6** — Auditoría integral
- [ ] **Hito 7** — Recorrido cinematográfico
- [ ] **Hito 8** — Simulador interactivo Unity
- [ ] **Hito 9** — Realidad virtual opcional

---

## Plantas Arquitectónicas y Volumetría

| Primera Planta (V3 Consolidada) | Segunda Planta (`8 × 10 m`) |
| :---: | :---: |
| ![Planta 1](renders/HITO_01_V3_PLANTA_01.png) | ![Planta 2](renders/HITO_01_V3_PLANTA_02.png) |

| Corte Longitudinal por Escalera | Isometría Amoblada P1 / P2 |
| :---: | :---: |
| ![Corte Escalera](renders/HITO_02_CORTE_ESCALERA.png) | ![Isométrica P1](renders/hito_04/17_P1_ISO_AMOBLADA.png) |

---

## Galería Fotorrealista (Hito 5.1 — Cycles OptiX + AgX + Poly Haven 4K)

### Exteriores y Cubierta Solar (4K)

| Esquina Diurna (HDRI Poly Haven) | Esquina Nocturna (`2700–3000K`) |
| :---: | :---: |
| ![Esquina Día 4K](renders/hito_05_v2/01_ESQUINA_DIA_4K.png) | ![Esquina Noche 4K](renders/hito_05_v2/02_ESQUINA_NOCHE_4K.png) |

| Cubierta Fotovoltaica Refinada (4K) | Presentación Isométrica (Hito 5) |
| :---: | :---: |
| ![Cubierta Solar 4K](renders/hito_05_v2/06_CUBIERTA_FOTOVOLTAICA_4K.png) | ![Isométrica](renders/hito_05/architectural/08_CORTE_ISOMETRICO_CONJUNTO.png) |

### Interiores (4K)

| Sala Contemporánea | Cocina Integral y Comedor | Suite Principal |
| :---: | :---: | :---: |
| ![Sala 4K](renders/hito_05_v2/03_SALA_CONTEMPORANEA_4K.png) | ![Cocina y Comedor 4K](renders/hito_05_v2/04_COCINA_COMEDOR_4K.png) | ![Suite Principal 4K](renders/hito_05_v2/05_SUITE_PRINCIPAL_4K.png) |

---

## Estructura del Repositorio

```text
home-project/
├── docs/           # Informes por hito, cuadros de áreas, catálogos PBR, estrategia Unity y benchmark
├── models/         # Modelos incrementales (.blend) desde Hito 1 hasta Hito 5
├── renders/        # Planos ortográficos, isométricas, video recorrido (Hito 2) y renders 4K/1440p (Hito 5)
├── scripts/        # Scripts Python/bpy reproducibles de modelado, renderizado y validación
└── validation/     # Reportes JSON de validación geométrica automatizada por hito
```

---

## Reproducibilidad y Validación

Cada hito cuenta con scripts independientes (`scripts/build_hito_*.py` y `scripts/validate_hito_*.py`) ejecutables dentro de Blender 5.3+ que verifican programáticamente:
- Límites superficiales y proyecciones de losas/cubiertas.
- Ausencia de colisiones de mobiliario y obstrucción de puertas.
- Holguras vehiculares (`Suzuki Swift Dzire 2023` + `Suzuki V-Strom 250 SX`).
- Altura libre sobre cada peldaño (`≥ 2,05 m`) y desembarco superior (`1,00 m`).
- Coordenadas UV y pivotes de puertas preparados para exportación FBX a Unity.

---

## Regla Permanente de Sincronización Blender–Unity

Entrega consolidada: [Hito 8.4.3](docs/HITO_08_4_3_REPORT.md), [actualización solar a 8,25 kWp](docs/HITO_08_4_3_SOLAR_UPDATE.md) y [manifiesto de renders](docs/RENDER_MANIFEST.json).

**Blender es la fuente principal de verdad arquitectónica y geométrica.** Ninguna modificación arquitectónica puede existir exclusivamente en Unity.

Toda modificación arquitectónica deberá actualizar obligatoriamente:

1. **Modelo Blender** (`models/HOME_PROJECT_HITO_*.blend`).
2. **Scripts reproducibles de construcción** (`scripts/build_hito_*.py`).
3. **Manifiestos geométricos** (`exports/unity/blender_reference_manifest.json`, `doors_pivots_manifest.json`, `blender_materials_detail.json`).
4. **Exportaciones FBX** (`scripts/export_unity_*.py` -> `colliders.fbx`, `architecture.fbx`, `furniture.fbx`, `interactive_doors.fbx`, `installations.fbx`, `urban_context.fbx`).
5. **Escena Unity** (`Assets/HomeProject/Scenes/HomeProject_Main.unity` mediante `Tools/Home Project/Run Full Pipeline`).
6. **Renders arquitectónicos afectados** (`renders/hito_*/blender/` en Cycles 4K y `renders/hito_*/unity/`, registrados en `docs/RENDER_MANIFEST.json`).
7. **Validaciones** (`validation/HITO_*_VALIDATION.json`, `NEGATIVE_TESTS.json`, `NAVIGATION_TRACE.json`, `PERFORMANCE_QHD.json`, `PERFORMANCE_4K.json`).
8. **Documentación** (`docs/BLENDER_UNITY_SYNC_POLICY.md`, reportes y catálogos).

*Nota:* Los hitos exclusivamente de software no necesitan regenerar todos los renders de Blender si no modifican la geometría, materiales o apariencia arquitectónica. Consulte [BLENDER_UNITY_SYNC_POLICY.md](docs/BLENDER_UNITY_SYNC_POLICY.md) y [CONTRIBUTING.md](CONTRIBUTING.md).

> **Nota técnica:** Las dimensiones del lote (`8,00 × 11,25 m`) son una hipótesis provisional y las validaciones estructurales, eléctricas (RETIE), térmicas y urbanísticas (POT) permanecen en estado `PENDING` hasta contar con revisión profesional certificada.
