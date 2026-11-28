# Diseño de Climatización (HVAC) e Infraestructura Técnica — HOME PROJECT (Hito 8.3.4)

**Modelo fuente:** `models/HOME_PROJECT_HITO_08_3_4.blend`  
**Condición climática:** Soledad, Atlántico (ambiente cálido húmedo costero)

---

## 1. Inventario de Unidades Mini Split Inverter (5 Equipos)

| Identificador | Unidad Interior | Unidad Exterior | Ambiente | Capacidad preliminar* |
| :--- | :--- | :--- | :--- | :---: |
| `AC-P1-01` | `HVAC_Indoor_AC_P1_01` | `HVAC_Outdoor_AC_P1_01` | Hall de bienvenida y sala | **18.000 BTU/h** |
| `AC-P1-02` | `HVAC_Indoor_AC_P1_02` | `HVAC_Outdoor_AC_P1_02` | Habitación de huéspedes | **12.000 BTU/h** |
| `AC-P2-01` | `HVAC_Indoor_AC_P2_01` | `HVAC_Outdoor_AC_P2_01` | Habitación principal | **12.000 BTU/h** |
| `AC-P2-02` | `HVAC_Indoor_AC_P2_02` | `HVAC_Outdoor_AC_P2_02` | Habitación hija 1 | **12.000 BTU/h** |
| `AC-P2-03` | `HVAC_Indoor_AC_P2_03` | `HVAC_Outdoor_AC_P2_03` | Habitación hija 2 | **12.000 BTU/h** |

*\*Nota: Capacidades preliminares de referencia; deberán validarse mediante cálculo detallado de carga térmica antes de la compra de equipos.*

---

## 2. Ubicación de Unidades Interiores (Evaporadoras)

- **`HVAC_Indoor_AC_P1_01` (`X = 0,16..0,38, Y = 2,80..3,75, Z = 2,28..2,56 m`):** Sobre muro oeste de Sala, flujo transversal sin obstruir puertas ni ventanas.
- **`HVAC_Indoor_AC_P1_02` (`X = 0,16..0,36, Y = 8,20..9,00, Z = 2,28..2,54 m`):** Muro oeste de Habitación de Huéspedes, desplazada al sur de la cama (`Y = 9,05..10,95 m`) evitando descarga directa sobre ocupantes.
- **`HVAC_Indoor_AC_P2_01` (`X = 0,16..0,36, Y = 2,20..3,00, Z = 5,18..5,44 m`):** Muro oeste de Habitación Principal, libre de puerta al vestidor y ventanas.
- **`HVAC_Indoor_AC_P2_02` (`X = 3,74..3,94, Y = 7,80..8,60, Z = 5,18..5,44 m`):** Muro divisor este de Habitación Hija 1, alejada de la cama (`X = 0,30..1,50 m`) y del clóset (`Y = 9,20..9,80 m`).
- **`HVAC_Indoor_AC_P2_03` (`X = 7,60..7,80, Y = 7,60..8,40, Z = 5,18..5,44 m`):** Muro este de Habitación Hija 2, desplazada al sur evitando flujo directo sobre la cama.

---

## 3. Zona Técnica de Condensadoras (Cubierta Norte)

- **Ubicación:** Franja norte de cubierta (`X = 0,35..4,85 m, Y = 7,45..9,65 m`), separada de la terraza Roof Grill (`Y = 0,25..5,65 m`).
- **Alineación y distancias:** 5 condensadoras sobre soportes metálicos elevados (`Z = 5,88..6,00 m`) con tacos antivibratorios, espaciadas cada `0,90 m` entre ejes (**`0,26 m` libres** entre gabinetes) y **`1,05 m`** de pasillo frontal de mantenimiento.
- **Flujo de aire y celosía:** Descarga de aire caliente orientada hacia el **Norte (`+Y`, exterior del predio)**, evitando recirculación y proyección hacia la terraza social. Ocultas visualmente mediante celosía metálica ventilada abierta (`Pantalla_HVAC_Sur_*` y `Pantalla_HVAC_Este_*`).
- **Longitudes y desniveles de tubería:** Desnivel máximo P1–cubierta ≈ `5,8 m` y recorrido máximo estimado ≈ `11–14 m`, dentro de los límites típicos de fabricantes inverter (`15–25 m` longitud máx., `10–15 m` desnivel máx.).

---

## 4. Canalizaciones, Cuarto Técnico y Preparación Domótica (Sin Lógica Activa)

- **Espacio técnico protegido (Planta 1 — Lavandería cubierta, `X = 4,64..4,92, Y = 8,30..9,75 m`):** Protegido de intemperie, humedad directa y calor de la parrilla; aloja `Inst_Inversor_Hibrido`, `Inst_Banco_Baterias`, `Inst_Tablero_Electrico`, `Inst_Protecciones_FV` y `Inst_Puesta_Tierra`.
- **Recorridos verticales y horizontales:** `Inst_Shaft_Vertical_Oeste`, `Inst_Shaft_Vertical_Este`, `Inst_Canalizacion_HVAC_Cubierta`, `Solar_Canalizacion_Pergola`, `Solar_Bajante_DC_Cubierta` y `Inst_Drenaje_Condensados_Oeste`.
- **Metadatos para Hito 8.4:** Todos los equipos cuentan con identificadores únicos (`HVAC_Indoor_AC_*`, `HVAC_Outdoor_AC_*`, `Solar_Panel_01..14`, `Inst_Inversor_Hibrido`, `Inst_Banco_Baterias`, `Inst_Tablero_Electrico`) listos para vinculación domótica y energética en el próximo hito.
