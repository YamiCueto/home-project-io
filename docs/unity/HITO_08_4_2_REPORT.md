# Reporte Técnico — Hito 8.4.2: Iluminación Inteligente, Ciclo Día/Noche y Escenarios

## 1. Resumen Ejecutivo

- **Proyecto**: HOME PROJECT (`home-project-io`)
- **Rama**: `feature/hito-08-4-1-2-smart-home-lighting`
- **Commit base en `main`**: `5a1ac7f8e7e04c0a7b1af60cce6bf4099cb5796f`
- **Archivo maestro Blender**: `models/HOME_PROJECT_HITO_08_4_2.blend` (`scripts/build_hito_08_4_2.py`, `scripts/export_unity_08_4_2.py`)
- **Escena Unity**: `Assets/HomeProject/Scenes/HomeProject_Main.unity`
- **Estado global**: **APROBADO / 100 % VALIDADO (EditMode 6/6 PASS, PlayMode 7/7 PASS, Negativas 11/11 PASS)**

---

## 2. Métricas de Validación Estructural, Navegación y Rendimiento

### 2.1. Validación Estructural y Dimensional (`validation/HITO_08_4_2_VALIDATION.json`)

| Indicador | Resultado |
|---|---|
| `overall_passed` | **`true`** |
| Total GameObjects en escena | `878` |
| Total MeshRenderers / Meshes únicos | `692 / 692` |
| Total triángulos | `1,754,447` |
| Materiales URP Lit / No-URP | `79 / 0` |
| Verificaciones dimensionales (`tolerance = 0.02 m`) | **`550 / 550 PASS`** (`0` fallos) |
| Verificaciones de pivotes interactivos | **`19 / 19 PASS`** |
| Barridos volumétricos de cápsula (`r = 0.30 m, h = 1.80 m`) | **`8 / 8 PASS`** |
| Raycasts de continuidad de piso | **`8 / 8 PASS`** |
| Objetos faltantes / Nombres duplicados | `0 / 0` |

### 2.2. Navegabilidad Integral sin Teletransportes (`validation/HITO_08_4_2_NAVIGATION_TRACE.json`)

| Indicador | Resultado |
|---|---|
| Zonas esperadas / visitadas (`NAVIGATION_MAP.md`) | **`18 / 18 PASS`** |
| Teletransportes intermedios (`teleport_count`) | **`0`** |
| Distancia total recorrida | `110.77 m` |
| Duración del recorrido autónomo | `71.17 s` |
| Ingreso desde exterior y retorno al exterior | `true / true` |

### 2.3. Rendimiento 4K URP (`validation/HITO_08_4_2_PERFORMANCE.json`)

| Métrica (`3840 × 2160`, URP 17.6.0 Forward+, MSAA 4x, SSAO, Shadows 4096) | Valor Medido |
|---|---|
| **FPS Promedio (`average_fps`)** | **`265.80 FPS`** |
| **Tiempo de fotograma promedio (`average_frame_time_ms`)** | **`3.76 ms`** |
| **Percentil P95 (`p95_frame_time_ms`)** | **`4.35 ms`** |
| **Percentil P99 (`p99_frame_time_ms`)** | **`4.90 ms`** |
| **1% Low FPS (`one_percent_low_fps`)** | **`92.50 FPS`** |

---

## 3. Resultados de Pruebas Automatizadas

### 3.1. Pruebas EditMode (`6 / 6 PASS`)

1. `SceneStructureAndDimensionsMatchManifest`: **PASS** (`550/550` objetos verificados dentro de tolerancia `0.02 m`).
2. `AllMaterialsUseUrpLitAndCollidersAreInvisible`: **PASS** (`79/79` materiales URP Lit, `0` colliders visibles).
3. `DoorPivotsAndVolumetricCapsulesPass`: **PASS** (`19/19` pivotes, `8/8` cápsulas, `8/8` pisos).
4. `ArchitecturalAdjustmentsP1AndP2PassVerification`: **PASS** (integridad de ampliación baño social, garaje, escalera retráctil y cubierta).
5. `SmartHomeCoreAndLightingCircuitsConfiguredWithoutDuplicates`: **PASS** (`19` circuitos `SmartLuminaireDevice`, `19` interruptores `SmartLightSwitch`, `411 W` nominales instalados, `0` IDs duplicados).
6. `NegativeTestsDetectAllControlledFaults`: **PASS** (`11/11` fallos inyectados detectados y restaurados sin residuos).

### 3.2. Pruebas PlayMode (`7 / 7 PASS` en `75.31 s`)

1. `ContinuousAutonomousTourVisitsAll18ZonesAndMeasuresPerformance`: **PASS** (`18/18` zonas visitadas sin teletransportes, `265.8 FPS`).
2. `InputSystemEKeyOpensDoorAndWindowBlocksPlayer`: **PASS** (interacción real por `InputSystem` con tecla `E`).
3. `OrbitalModeSingleActiveCameraRotationAndZoom`: **PASS** (modo orbital, rotación, zoom y cámara única activa).
4. `ArchitecturalInspectionModeTogglesAndPreventsPlayerOverlap`: **PASS** (`ArchitectureOnly` por defecto, conmutación con `F` a `FullFurnished`, luminarias e interruptores permanentes en ambos modos).
5. `RooftopHatchAndFallProtectionWorkCorrectly`: **PASS** (escalera retráctil de 3 tramos y barandas perimetrales).
6. `Hito0834SolarTerrazaAndHvacInspection`: **PASS** (pérgola solar `7.70 kWp`, 14 paneles de `550 W`, Roof Grill y 5 sistemas HVAC).
7. `Hito0841And0842SmartLightingClockScenariosAndPersistence`: **PASS** (verificación integral de los 19 circuitos, accionamiento físico del interruptor `Switch_P1_Sala` con tecla `E`, aislamiento por habitación, regulación dimmer y temperatura de color, presets horarios `06:00 / 12:00 / 18:00 / 22:00`, los 4 escenarios domóticos, rechazo de comandos offline, persistencia JSON y captura de las 18 evidencias visuales).

---

## 4. Galería de Evidencias Visuales (`renders/hito_08_4_2/`)

| # | Archivo | Descripción |
|---|---|---|
| 01 | `renders/hito_08_4_2/01_FACHADA_AMANECER_0600.png` | Fachada principal al amanecer (`06:00`), luz solar cálida rasante |
| 02 | `renders/hito_08_4_2/02_FACHADA_MEDIODIA_1200.png` | Fachada principal al mediodía (`12:00`), máxima irradiancia (`1.00`) |
| 03 | `renders/hito_08_4_2/03_FACHADA_ATARDECER_1800.png` | Fachada principal al atardecer (`18:00`), transición crepuscular |
| 04 | `renders/hito_08_4_2/04_FACHADA_NOCHE_2200.png` | Fachada principal de noche (`22:00`), iluminación interior y acceso activos |
| 05 | `renders/hito_08_4_2/05_SALA_ILUMINADA.png` | Sala principal P1 iluminada (`LIGHT_P1_SALA`, `32 W`, `3000 K`) |
| 06 | `renders/hito_08_4_2/06_HAB_PRINCIPAL_ILUMINADA.png` | Habitación principal P2 iluminada (`LIGHT_P2_MASTER`, `24 W`, `2900 K`) |
| 07 | `renders/hito_08_4_2/07_HAB_HIJA_1_ILUMINADA.png` | Habitación Hija 1 P2 iluminada (`LIGHT_P2_HIJA_1`, `18 W`, `3000 K`) |
| 08 | `renders/hito_08_4_2/08_HAB_HIJA_2_ILUMINADA.png` | Habitación Hija 2 P2 iluminada (`LIGHT_P2_HIJA_2`, `18 W`, `3000 K`) |
| 09 | `renders/hito_08_4_2/09_HAB_HUESPEDES_ILUMINADA.png` | Habitación de Huéspedes P1 iluminada (`LIGHT_P1_HUESPEDES`, `18 W`, `3000 K`) |
| 10 | `renders/hito_08_4_2/10_ESCALERA_CORREDOR_NOCTURNO.png` | Escalera y corredor superior en iluminación nocturna |
| 11 | `renders/hito_08_4_2/11_ROOF_GRILL_ILUMINADO.png` | Terraza social Roof Grill bajo la pérgola solar (`LIGHT_P3_ROOF_GRILL`, `42 W`, `2800 K`) |
| 12 | `renders/hito_08_4_2/12_INTERACCION_INTERRUPTOR.png` | Encuadre de interacción en primera persona frente a interruptor mural `Switch_P1_Sala` |
| 13 | `renders/hito_08_4_2/13_COMPARATIVA_SALA_APAGADA.png` | Comparativa en mismo encuadre: Sala P1 con circuito `LIGHT_P1_SALA` apagado (`0 W`) |
| 14 | `renders/hito_08_4_2/14_COMPARATIVA_SALA_ENCENDIDA.png` | Comparativa en mismo encuadre: Sala P1 con circuito `LIGHT_P1_SALA` encendido (`32 W`) |
| 15 | `renders/hito_08_4_2/15_ESCENARIO_LLEGADA_CASA.png` | Escenario `Llegada a casa` activo (`100.6 W`) |
| 16 | `renders/hito_08_4_2/16_ESCENARIO_MODO_NOCHE.png` | Escenario `Modo noche` activo (`16.4 W`, luces guía atenuadas) |
| 17 | `renders/hito_08_4_2/17_ESCENARIO_MODO_AUSENCIA.png` | Escenario `Modo ausencia` activo (`12.0 W`, solo acceso exterior al `50 %`) |
| 18 | `renders/hito_08_4_2/18_ESCENARIO_REUNION_FAMILIAR.png` | Escenario `Reunión familiar` activo (`207.1 W`, zonas sociales y Roof Grill iluminados) |
