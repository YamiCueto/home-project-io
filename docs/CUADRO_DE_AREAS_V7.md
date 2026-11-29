# Cuadro de Áreas V7 — HOME PROJECT (Hito 8.3.4)

> Adenda Hito 8.4.3: 15 módulos fotovoltaicos, **38,749 m² de superficie de módulos** y aproximadamente **38,037 m² de proyección horizontal de sus caras**. Las áreas de lote, losas e interiores se conservan. Véase [actualización solar](HITO_08_4_3_SOLAR_UPDATE.md); las cifras de 14 módulos de este cuadro son históricas.

Superficies actualizadas desde `models/HOME_PROJECT_HITO_08_3_4.blend` (`validation/HITO_08_3_4_BLENDER_VALIDATION.json` y `validation/HITO_08_3_4_VALIDATION.json`).

---

## 1. Evolución de Cubierta: Técnica (Hito 8.3.3) a Terraza Social + Pérgola FV + Zona HVAC (Hito 8.3.4)

| Zona / Elemento en Cubierta (`Z = 5,88..5,96 m`) | Hito 8.3.3 (`m²`) | Hito 8.3.4 (`m²`) | Observación técnica y normativa |
| :--- | :---: | :---: | :--- |
| **Huella exterior de losa superior** | `80,000` | **`80,000`** | Lote `90,00 m²` y huella de segunda planta `80,00 m²` preservados sin ampliación. |
| **Vano de escotilla retráctil (`Escotilla_Techo_Marco`)** | `1,040` | **`1,040`** | Abertura `1,30 × 0,80 m` (`X = 5,45..6,75 m, Y = 5,80..6,60 m`) con escalera retráctil de 3 tramos preservada. |
| **Terraza social — Roof Grill (`Terraza_Piso_Antideslizante`)** | `0,000` | **`27,000`** | Piso exterior antideslizante (`5,00 × 5,40 m`, `X = 0,25..5,25 m, Y = 0,25..5,65 m`) bajo pérgola fotovoltaica abierta (`2,69 m` libres). |
| **Proyección pérgola fotovoltaica (`14 × 550 W`)** | `15,498` | **`36,162`** | `14` módulos comerciales (`2,278 × 1,134 m`), potencia instalada **`7,70 kWp`**, abierta lateralmente (no constituye tercera planta cerrada). |
| **Zona técnica de climatización (`5` condensadoras + pantalla)** | `0,000` | **`9,900`** | Área norte ventilada (`4,50 × 2,20 m`, `X = 0,35..4,85 m, Y = 7,45..9,65 m`), separada de la terraza y protegida por celosía abierta (`Pantalla_HVAC_*`). |
| **Circulación técnica, drenaje y áreas perimetrales** | `63,462` | **`42,060`** | Incluye acceso desde escotilla, pasillo de mantenimiento HVAC (`1,05 m` libres), canal de drenaje (`Cubierta_Canal_Drenaje`) y sumidero (`Cubierta_Sumidero_NE`). |

---

## 2. Resumen General de Superficies (`HOME_PROJECT_HITO_08_3_4.blend`)

| Concepto | Superficie (`m²`) | Estado / Nota |
| :--- | :---: | :--- |
| **Lote provisional (`8,00 × 11,25 m`)** | `90,000` | Envolvente provisional preservada |
| **Planta 1 — Área útil neta cubierta (interior + garaje + paso garaje + baño ampliado)** | **`62,338`** | Sin cambios respecto a Hito 8.3.2 / 8.3.3 (distribución interior intacta) |
| **Planta 1 — Área descubierta / semicubierta (acceso frontal + patio lavandería)** | `16,112` | Aloja espacio técnico protegido bajo losa P2 (inversor, baterías y tablero) |
| **Planta 2 — Área útil neta interior (4 habitaciones, 3 baños, corredor despejado)** | **`68,022`** | Preservada íntegra (`Habitación Hija 2 = 11,780 m²`) |
| **Cubierta — Terraza social abierta + zona técnica FV/HVAC (neta sin vano escotilla)** | **`78,960`** | Cambio de uso conceptual a **terraza social y técnica abierta** (no habitable cerrada) |
| **Proyección horizontal losa de entrepiso P2 sobre P1 (con hueco escalera)** | `76,438` | Sin cambios estructurales |
| **Proyección horizontal cubierta plana superior (huella exterior)** | `80,000` | Preservada |

> **Nota regulatoria:** El cambio de uso conceptual de cubierta técnica a **terraza social y técnica abierta**, así como el diseño estructural de la pérgola, cargas adicionales y acceso definitivo, permanecen sujetos a aprobación profesional (ingeniería estructural, eléctrica, HVAC) y curaduría/planeación urbana (POT).
