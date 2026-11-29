# Distribución de Iluminación Inteligente — HOME PROJECT (Hito 8.4.2)

## 1. Resumen Técnico del Subsistema de Iluminación

El sistema de iluminación inteligente de **HOME PROJECT** comprende **19 circuitos independientes** distribuidos en los tres niveles de la vivienda (**Planta 1**, **Planta 2** y **Terraza / Cubierta P3**). Cada circuito está compuesto por:

- Una luminaria arquitectónica modelada en Blender dentro de la colección `16_Instalaciones_Domotica` (`Lum_*`, material `MAT_luminaria_difusor`), exportada en `installations.fbx` y visible tanto en modo **`ArchitectureOnly`** como en **`FullFurnished`**.
- Un interruptor físico de pared o poste (`Switch_*`, material `MAT_switch_placa`) situado a altura ergonómica (`Z = 1.15 m` sobre el nivel de piso terminado correspondiente) junto al acceso natural de cada ambiente, interactuable mediante la tecla **`E`** en primera persona.
- Una luz dinámica **URP** (`URP_SmartLight_<LuminaireName>`) configurada por `SmartLuminaireDevice` con sombras suaves, atenuación física, regulación de intensidad (`SET_INTENSITY`), temperatura de color (`SET_COLOR_TEMP`) y sincronización del material emisivo mediante `MaterialPropertyBlock`.

- **Total circuitos registrados**: `19`
- **Total interruptores físicos interactivos**: `19`
- **Potencia nominal instalada de iluminación**: `411.0 W` (100 % LED de alta eficiencia)

---

## 2. Catálogo y Ubicación de los 19 Circuitos de Iluminación

| ID Dispositivo | Circuito / Ambiente | Nivel | Objeto Luminaria (`installations.fbx`) | Objeto Interruptor (`installations.fbx`) | Coord. Luminaria Blender `(X, Y, Z)` [m] | Coord. Interruptor Blender `(X, Y, Z)` [m] | Potencia Nominal | Temp. Color | Regulable (Dimmer) |
|---|---|---|---|---|---|---|---:|---:|:---:|
| `LIGHT_P1_ACCESO` | Luz Acceso Peatonal | P1 | `Lum_P1_Acceso_Peatonal` | `Switch_P1_Acceso_Peatonal` | `(1.60, 0.45, 2.72)` | `(1.55, 0.09, 1.15)` | `24 W` | `3000 K` | Sí |
| `LIGHT_P1_HALL` | Luz Hall de Bienvenida | P1 | `Lum_P1_Hall_Bienvenida` | `Switch_P1_Hall_Bienvenida` | `(1.50, 1.20, 2.72)` | `(1.78, 0.27, 1.15)` | `15 W` | `3000 K` | Sí |
| `LIGHT_P1_SALA` | Luz Sala Principal | P1 | `Lum_P1_Sala` | `Switch_P1_Sala` | `(1.90, 2.80, 2.72)` | `(2.05, 0.27, 1.15)` | `32 W` | `3000 K` | Sí |
| `LIGHT_P1_GARAJE` | Luz Garaje | P1 | `Lum_P1_Garaje` | `Switch_P1_Garaje` | `(6.20, 3.00, 2.72)` | `(4.48, 3.55, 1.15)` | `36 W` | `4500 K` | No |
| `LIGHT_P1_COMEDOR` | Luz Comedor | P1 | `Lum_P1_Comedor` | `Switch_P1_Comedor` | `(1.90, 5.80, 2.72)` | `(3.71, 5.80, 1.15)` | `24 W` | `3000 K` | Sí |
| `LIGHT_P1_COCINA` | Luz Cocina | P1 | `Lum_P1_Cocina` | `Switch_P1_Cocina` | `(6.20, 6.80, 2.72)` | `(4.85, 5.87, 1.15)` | `28 W` | `4000 K` | Sí |
| `LIGHT_P1_BANO_SOCIAL` | Luz Baño Social | P1 | `Lum_P1_Bano_Social` | `Switch_P1_Bano_Social` | `(1.30, 5.00, 2.72)` | `(1.85, 4.13, 1.15)` | `14 W` | `3800 K` | No |
| `LIGHT_P1_HUESPEDES` | Luz Habitación de Huéspedes | P1 | `Lum_P1_Habitacion_Huespedes` | `Switch_P1_Habitacion_Huespedes` | `(2.20, 9.60, 2.72)` | `(2.10, 7.87, 1.15)` | `18 W` | `3000 K` | Sí |
| `LIGHT_P1_LAVANDERIA` | Luz Patio y Lavandería | P1 | `Lum_P1_Lavanderia_Patio` | `Switch_P1_Lavanderia_Patio` | `(6.40, 9.80, 2.72)` | `(5.95, 7.87, 1.15)` | `22 W` | `4200 K` | No |
| `LIGHT_P1_P2_ESCALERA` | Luz Escalera | P1/P2 | `Lum_P1_P2_Escalera` | `Switch_P1_Escalera` | `(5.80, 5.20, 4.20)` | `(4.09, 4.55, 1.15)` | `16 W` | `3200 K` | Sí |
| `LIGHT_P2_CORREDOR` | Luz Corredor Superior | P2 | `Lum_P2_Corredor_Superior` | `Switch_P2_Corredor_Superior` | `(4.20, 5.50, 5.62)` | `(4.80, 4.37, 4.05)` | `16 W` | `3200 K` | Sí |
| `LIGHT_P2_MASTER` | Luz Habitación Principal | P2 | `Lum_P2_Habitacion_Principal` | `Switch_P2_Habitacion_Principal` | `(2.60, 2.10, 5.62)` | `(3.20, 4.13, 4.05)` | `24 W` | `2900 K` | Sí |
| `LIGHT_P2_VESTIER` | Luz Vestier Principal | P2 | `Lum_P2_Vestier` | `Switch_P2_Vestier` | `(5.60, 2.60, 5.62)` | `(4.67, 2.50, 4.05)` | `14 W` | `3500 K` | Sí |
| `LIGHT_P2_BANO_PRINCIPAL` | Luz Baño Principal | P2 | `Lum_P2_Bano_Principal` | `Switch_P2_Bano_Principal` | `(7.20, 2.10, 5.62)` | `(6.33, 1.95, 4.05)` | `16 W` | `3800 K` | Sí |
| `LIGHT_P2_HIJA_1` | Luz Habitación Hija 1 | P2 | `Lum_P2_Habitacion_Hija_1` | `Switch_P2_Habitacion_Hija_1` | `(2.00, 9.20, 5.62)` | `(2.80, 6.87, 4.05)` | `18 W` | `3000 K` | Sí |
| `LIGHT_P2_HIJA_2` | Luz Habitación Hija 2 | P2 | `Lum_P2_Habitacion_Hija_2` | `Switch_P2_Habitacion_Hija_2` | `(6.20, 9.20, 5.62)` | `(5.10, 6.87, 4.05)` | `18 W` | `3000 K` | Sí |
| `LIGHT_P2_BANO_COMPARTIDO` | Luz Baño Compartido | P2 | `Lum_P2_Bano_Compartido` | `Switch_P2_Bano_Compartido` | `(7.20, 5.30, 5.62)` | `(6.33, 5.60, 4.05)` | `14 W` | `3800 K` | No |
| `LIGHT_P3_ROOF_GRILL` | Luz Terraza Roof Grill | P3 | `Lum_P3_Terraza_Roof_Grill` | `Switch_P3_Terraza_Roof_Grill` | `(3.85, 3.00, 8.20)` | `(1.52, 1.32, 6.95)` | `42 W` | `2800 K` | Sí |
| `LIGHT_P3_ZONA_TECNICA` | Luz Zona Técnica Exterior | P3 | `Lum_P3_Zona_Tecnica` | `Switch_P3_Zona_Tecnica` | `(6.20, 8.80, 7.65)` | `(6.02, 5.82, 6.95)` | `20 W` | `4500 K` | No |

---

## 3. Ciclo Día/Noche (`SimulationClock`) — Soledad, Atlántico (`10.92° N`)

El componente `SimulationClock` gobierna la iluminación direccional (`Sun`), la luz ambiental del cielo/ecuador/suelo (`RenderSettings`) y el factor de irradiancia solar (`SolarIrradianceFactor`) a lo largo de las 24 horas del día:

| Preset Horario | Hora Simulada | Estado Solar / Ambiental | Temp. / Color Solar | Factor Irradiancia (`0..1`) | Uso Principal |
|---|:---:|---|---|:---:|---|
| **Amanecer** | `06:00` | Salida del sol por el Este, sombras largas suaves, tono cálido | Cálido dorado (`~3200 K`) | `0.15` | Verificación de transición matutina e inicio de generación PV |
| **Mediodía** | `12:00` | Cenit tropical (`10.92° N`), máxima iluminación natural y sombras verticales | Blanco solar (`~5800 K`) | `1.00` | Inspección diurna y pico de generación fotovoltaica (`7.70 kWp`) |
| **Atardecer** | `18:00` | Ocaso por el Oeste, luz ámbar rasante y activación progresiva de luminarias | Ámbar crepuscular (`~2600 K`) | `0.12` | Transición vespertina y escenario `Llegada a casa` |
| **Noche** | `22:00` | Cielo nocturno azul profundo, luz direccional lunar mínima (`0.06`), protagonismo total de luminarias interiores y Roof Grill | Azul nocturno (`#141E33`) | `0.00` | Evaluación de los 19 circuitos LED, emisión y confort visual nocturno |

---

## 4. Escenarios Domóticos Preconfigurados

El `SmartHomeController` implementa cuatro escenarios residenciales activables desde el panel domótico (`H` / menú Pausa) o mediante API:

| Escenario | Circuitos Encendidos | Nivel de Regulación (`Intensity`) | Circuitos Apagados | Potencia Instantánea Total |
|---|---|:---:|---|---:|
| **1. Llegada a casa** (`Llegada a casa`) | `LIGHT_P1_ACCESO` (`100 %`), `LIGHT_P1_HALL` (`100 %`), `LIGHT_P1_SALA` (`85 %`), `LIGHT_P1_COCINA` (`80 %`), `LIGHT_P1_P2_ESCALERA` (`75 %`) | `75 % – 100 %` | Los 14 circuitos restantes | `100.6 W` |
| **2. Modo noche** (`Modo noche`) | `LIGHT_P1_ACCESO` (`35 %`), `LIGHT_P1_P2_ESCALERA` (`25 %`), `LIGHT_P2_CORREDOR` (`25 %`) | `25 % – 35 %` (luz guía nocturna de baja intensidad) | Todos los dormitorios, zonas sociales, baños y terraza (16 circuitos) | `16.4 W` |
| **3. Modo ausencia** (`Modo ausencia`) | `LIGHT_P1_ACCESO` (`50 %`, iluminación perimetral disuasoria) | `50 %` | Los 18 circuitos interiores y de cubierta | `12.0 W` |
| **4. Reunión familiar** (`Reunión familiar`) | `LIGHT_P1_ACCESO` (`100 %`), `LIGHT_P1_HALL` (`90 %`), `LIGHT_P1_SALA` (`100 %`), `LIGHT_P1_COMEDOR` (`100 %`), `LIGHT_P1_COCINA` (`90 %`), `LIGHT_P1_BANO_SOCIAL` (`100 %`), `LIGHT_P1_P2_ESCALERA` (`85 %`), `LIGHT_P2_CORREDOR` (`80 %`), `LIGHT_P3_ROOF_GRILL` (`100 %`) | `80 % – 100 %` (`2800 K` cálido en Roof Grill y zonas sociales) | Dormitorios privados, garaje, lavandería y zona técnica | `207.1 W` |
