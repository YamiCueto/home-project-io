# Diseño Solar y Terraza Roof Grill — HOME PROJECT (Hito 8.3.4)

> Configuración vigente del Hito 8.4.3: **15 módulos, 8,25 kWp**. Véase [actualización solar](HITO_08_4_3_SOLAR_UPDATE.md). Las cifras de 14 módulos siguientes documentan el diseño anterior.

**Ubicación de referencia:** Soledad, Atlántico, Colombia (`10°55' N, 74°46' O`)  
**Modelo fuente:** `models/HOME_PROJECT_HITO_08_3_4.blend`

---

## 1. Evaluación de Capacidad Fotovoltaica (Módulos Comerciales 550 W)

Se tomó como referencia un módulo monocristalino comercial de **550 Wp** con dimensiones reales **`2,278 m × 1,134 m × 0,035 m`** (`2,583 m²` por unidad):

| Configuración | N.º Paneles | Potencia (`kWp`) | Área neta módulos (`m²`) | Viabilidad en cubierta `8,00 × 10,00 m` |
| :--- | :---: | :---: | :---: | :--- |
| **Opción A** | 12 | `6,60 kWp` | `30,996` | Viable con holgura, pero subutiliza la crujía este. |
| **Opción B (Seleccionada)** | **14** | **`7,70 kWp`** | **`36,162`** | **Óptima:** 3 crujías × 5 filas menos 1 vano sobre escotilla (`5 + 5 + 4 = 14`), libre de sombras y con mantenimiento despejado. |
| **Opción C (Ampliación)** | 16 | `8,80 kWp` | `41,328` | Posible como **ampliación futura** (+2 módulos en franja norte `Y = 6,80..7,35 m` mediante extensión de pérgola), cuidando no sombrear ni invadir la zona HVAC. |

---

## 2. Pérgola Fotovoltaica Elevada y Análisis Solar Preliminar

- **Geometría estructural:** `12` columnas metálicas HSS (`0,14 × 0,14 m`) con placas base ancladas a vigas de cubierta, vigas longitudinales y transversales en acero acabado negro antracita (`MAT_pergola_antracita`) resistente a ambiente costero (especificación sugerida: acero galvanizado en caliente + pintura epóxica/poliuretano marina).
- **Altura libre inferior:** **`2,69 m`** medidos entre el piso antideslizante (`Z = 5,91 m`) y el lecho bajo de vigas transversales (`Z = 8,60 m`), cumpliendo el rango objetivo de `2,60..2,80 m`.
- **Inclinación y orientación:** **`11°` hacia el Sur (`-Y`)**, acorde con la latitud ecuatorial/caribeña (`10,92° N`) para maximizar captación anual, favorecer el autolavado pluvial y minimizar cargas de viento ascendentes.
- **Impermeabilización y drenaje:** Juntas elastoméricas conceptuales entre módulos (`Solar_Sello_EPDM_*`), canaleta recolectora sur (`Pergola_Canal_Lluvia_Sur`) y bajante (`Pergola_Bajante_Lluvia_SE`) conducidos al sistema pluvial (`Cubierta_Canal_Drenaje` y `Cubierta_Sumidero_NE`).
- **Sombreado (`no_shadow_from_hvac_screen = true`):** Al ubicarse la pérgola al sur (`Y = 0,35..6,15 m`) y la zona HVAC al norte (`Y = 7,45..9,65 m`, altura máx. `7,22 m` vs. paneles a `8,81..9,00 m`), la celosía y las condensadoras no proyectan sombras sobre los módulos fotovoltaicos.

---

## 3. Terraza Social — Roof Grill

- **Capacidad y equipamiento:** Diseñada para 5 integrantes y visitantes con zona de sofás y descanso (`Sofa_Terraza_*`, `Mesa_Centro_Terraza`, `Sillon_Terraza_01`), comedor exterior para 6 personas (`Mesa_Terraza_Comedor_Top`, `Silla_Terraza_01..06`), mesón fijo de preparación (`Meson_Terraza_Fijo`), lavaplatos (`Lavaplatos_Terraza_*`), parrilla (`Parrilla_Roof_Grill_*`), vegetación en macetas (`Maceta_Terraza_*`), iluminación LED lineal bajo pérgola (`Luz_Pergola_Lineal_*`), tomacorrientes IP65 (`Tomacorriente_Terraza_01..02`), piso antideslizante (`Terraza_Piso_Antideslizante`) y barandas perimetrales (`Baranda_Cubierta_*`, `1,05 m`).
- **Seguridad contra incendios y ventilación:** La parrilla (`X = 0,40..0,95, Y = 2,95..3,85`) se mantiene abierta lateralmente para evacuación natural de humos, separada `> 3,60 m` de la zona HVAC, `> 2,60 m` debajo de los módulos FV y alejada del banco de baterías en Planta 1.

---

## 4. Evaluación del Acceso a la Terraza (Hito 8.3.3 vs. Uso Social)

- **Estado actual preservado:** Se mantiene intacta la **escalera retráctil de aluminio de 3 segmentos** con cordel (`Escotilla_Techo_Cordel`), compuerta y escotilla funcional aprobadas en Hito 8.3.3.
- **Dictamen honesto:** Aunque es segura y funcional para **acceso técnico puntual**, **no debe considerarse acceso definitivo certificado para uso social frecuente o reuniones familiares** (pendiente elevada, ausencia de descanso intermedio y paso unitario).
- **Alternativas arquitectónicas para autorización del propietario:**
  1. **Alternativa A (Escalera fija interior en L o tramo recto protegido):** Reubicar el acceso en el sector norte del corredor P2 ocupando ~`2,20 m²` (requeriría ajuste parcial de `Habitación Hija 2` o ampliación de losa).
  2. **Alternativa B (Escalera helicoidal o compensada exterior en patio posterior):** Desde `Lavanderia / Patio` (`X = 6,50..7,85, Y = 8,15..9,85`) hacia cubierta norte, preservando 100 % las habitaciones de P2.

---

## 5. Cargas Adicionales Conceptuales (Pendiente de Cálculo Estructural)

| Componente | Carga muerta / viva estimada (referencial) |
| :--- | :--- |
| Pérgola metálica + 14 módulos FV + herrajes | ~`1.150 – 1.450 kg` distribuidos en 12 columnas |
| Piso antideslizante + mesón fijo + pantallas HVAC | ~`1.600 – 2.200 kg` distribuidos |
| 5 condensadoras + soportes antivibratorios | ~`230 – 280 kg` concentrados en franja norte |
| Sobrecarga de uso social (personas + mobiliario móvil) | Considerar sobrecarga viva normativa `200 – 300 kg/m²` en zona social |
