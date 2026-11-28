# Informe Técnico — HOME PROJECT Hito 8.3.4

**Rama:** `feature/hito-08-3-4-solar-rooftop-hvac` (base: `46291cc0171e5415156a9ef82eff7d2e4eedea31`)  
**Entorno:** Blender 5.3.0 Beta + Blender MCP | Unity 6000.6.11f1 (URP 17.6.0 Forward+) + Unity MCP | DirectX 12 | NVIDIA RTX 5070 Ti Laptop GPU

---

## 1. Resumen de Implementación

1. **Pérgola fotovoltaica elevada (`7,70 kWp`):** Se reemplazaron los 6 paneles bajos por una pérgola metálica contemporánea de 12 columnas antracita (`2,69 m` de altura libre inferior) con **14 módulos comerciales reales (`2,278 × 1,134 m`, `11°` sur)**, canaleta pluvial, sellos EPDM conceptuales, iluminación LED lineal y canalización DC protegida. Documentado en `docs/SOLAR_ROOFTOP_DESIGN.md`.
2. **Terraza social — Roof Grill:** Piso antideslizante (`27,00 m²`), mesón fijo con lavaplatos, parrilla BBQ, comedor para 6 personas, sala exterior, vegetación en macetas y tomacorrientes IP65, manteniendo abierta la cubierta y separada la zona de fuego de paneles y condensadoras.
3. **Sistema de climatización (5 mini splits inverter):** Modeladas individualmente las 5 evaporadoras (`HVAC_Indoor_AC_P1_01..P2_03`) sin descarga directa sobre camas y las 5 condensadoras (`HVAC_Outdoor_AC_P1_01..P2_03`) en zona técnica norte con soportes antivibratorios, pasillo de `1,05 m`, separación lateral de `0,26 m`, descarga hacia el norte y pantalla arquitectónica ventilada (`Pantalla_HVAC_*`). Documentado en `docs/HVAC_LAYOUT.md`.
4. **Infraestructura técnica y modos de inspección:** Preservados e integrados en `ArchitectureOnly` los equipos permanentes (`Pergola_*`, `Solar_*`, `HVAC_*`, `Pantalla_HVAC_*`, `Meson_Terraza_*`, `Inst_Inversor_Hibrido`, `Inst_Banco_Baterias`, `Inst_Tablero_Electrico`, `Inst_Protecciones_FV`, `Inst_Puesta_Tierra`, shafts y canalizaciones), ocultando únicamente el mobiliario móvil en `ArchitectureOnly` y mostrándolo en `FullFurnished` (`M`).
5. **Auditoría de `slopeLimit` y acceso retráctil:** Se preservó íntegra la escalera retráctil de 3 segmentos y la cápsula FPS (`1,80 × 0,30 m`, `stepOffset = 0,25 m`), restringiendo `slopeLimit = 76f` exclusivamente cuando el usuario transita la escalera retráctil abierta (`IsPlayerUsingRetractableStair`) y manteniendo `45f` en el resto de la vivienda y terraza.

---

## 2. Resultados de Validación y Rendimiento

| Verificación | Resultado | Detalle |
| :--- | :---: | :--- |
| **Validación Blender (`HITO_08_3_4_BLENDER_VALIDATION.json`)** | **PASS** | `14` paneles (`7,70 kWp`), altura libre `2,69 m`, `5` condensadoras + `5` evaporadoras, `0` solapes, sin sombras |
| **Exportación FBX (`UNITY_08_3_4_EXPORT_OK`)** | **6/6 PASS** | `mesh_match = true`, `dims_match = true` |
| **Validación Unity (`HITO_08_3_4_VALIDATION.json`)** | **PASS** | `errors = 0`, `dims = 512/512`, `missing = 0`, `duplicates = 0`, `non_urp = 0` |
| **Pruebas Negativas (`HITO_08_3_4_NEGATIVE_TESTS.json`)** | **9/9 PASS** | `all_detected = true` |
| **Pruebas EditMode** | **5/5 PASS** | Integridad de escena, 6 paquetes FBX, URP, puertas y pruebas negativas |
| **Pruebas PlayMode** | **6/6 PASS** | Incluye `Hito0834SolarTerrazaAndHvacInspection`, escalera retráctil, tecla `E`, orbital y tour |
| **Recorrido continuo (`HITO_08_3_4_NAVIGATION_TRACE.json`)** | **18/18 PASS** | `teleports = 0`, `total_time = 73,75 s`, `distance = 108,74 m`, pasillo HVAC y retorno exterior OK |

### Rendimiento QHD (2560 × 1440, URP 17.6.0 Forward+)

| Métrica | Hito 8.3.3 | Hito 8.3.4 | Variación |
| :--- | :---: | :---: | :---: |
| **FPS promedio** | `334,1 FPS` | **`342,5 FPS`** | `+8,4 FPS` |
| **Tiempo de fotograma promedio** | `2,99 ms` | **`2,92 ms`** | `-0,07 ms` |
| **Percentil P95** | `4,06 ms` | **`3,64 ms`** | `-0,42 ms` |
| **Percentil P99** | `7,55 ms` | **`7,65 ms`** | `+0,10 ms` |
| **1% low** | `86,4 FPS` | **`88,0 FPS`** | `+1,6 FPS` |

---

## 3. Evidencias Visuales (`renders/hito_08_3_4/`)

- **Blender:** `BLENDER_AERIAL_ROOFTOP.png`, `BLENDER_PERGOLA_TOP.png`, `BLENDER_FACHADA_ACTUALIZADA.png`, `BLENDER_NOCTURNA_CONCEPTUAL.png`.
- **Unity:** `UNITY_TERRAZA_ARCHITECTURE_ONLY.png`, `UNITY_ROOF_GRILL_EQUIPPED.png`, `UNITY_PERGOLA_UNDERSIDE.png`, `UNITY_HVAC_CONDENSERS.png`, `UNITY_HVAC_SCREEN.png`, `UNITY_INVERTER_BATTERIES.png`, `UNITY_EVAP_AC_P1_01.png` .. `UNITY_EVAP_AC_P2_03.png`, `UNITY_CONDUITS.png`, `UNITY_P2_ACCESS.png`.
