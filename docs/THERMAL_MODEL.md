# Modelo Térmico Residencial Simplificado — HOME PROJECT (Hito 8.4.3)

## 1. Propósito y Alcance

El modelo térmico implementado en `RoomThermalSimulator` y `HvacEnergyModel` proporciona una **simulación térmica interactiva, determinista, parametrizable y ejecutada 100 % en local** para evaluar el comportamiento de los cinco sistemas Mini Split Inverter de **HOME PROJECT** bajo condiciones climáticas representativas de **Soledad, Atlántico, Colombia (`10.92° N`)**.

> [!IMPORTANT]
> **Limitación y alcance de ingeniería**: Este modelo constituye una simulación física simplificada de primer orden (parámetros concentrados por recinto) diseñada para validación funcional, domótica y visualización interactiva en tiempo real. **No sustituye un cálculo profesional de carga térmica ASHRAE / RTS / CLTD ni constituye una certificación térmica o mecánica profesional.**

---

## 2. Parámetros Climáticos Locales (Soledad, Atlántico — `10.92° N`)

El simulador no consulta APIs meteorológicas externas en tiempo real; calcula la temperatura exterior $T_{\text{ext}}(t)$ en función de la hora solar simulada $t \in [0, 24)$ y el factor de irradiancia $I_{\text{sol}}(t) \in [0, 1]$ provistos por `SimulationClock`:

$$T_{\text{ext}}(t) = T_{\text{min}} + (T_{\text{max}} - T_{\text{min}}) \cdot \left[ 0.75 \cdot \frac{1 + \cos\left(\frac{2\pi (t - 14.5)}{24}\right)}{2} + 0.25 \cdot I_{\text{sol}}(t) \right]$$

- **Temperatura mínima nocturna ($T_{\text{min}}$)**: `25.6 °C` (madrugada `~04:30`)
- **Temperatura máxima vespertina ($T_{\text{max}}$)**: `33.8 °C` (tarde `~14:30`)
- **Humedad relativa exterior base**: `70 %` (clima cálido húmedo tropical costero)

---

## 3. Balance Térmico por Ambiente (`RoomThermalSimulator`)

Cada habitación $i$ mantiene un estado independiente `RoomThermalState` con volumen aproximado $V_i$ ($\text{m}^3$), factor de exposición solar $f_{\text{sol},i}$ y temperatura ambiental $T_{\text{amb},i}$ ($\text{°C}$). En cada paso de integración $\Delta t$, el flujo térmico neto $\dot{Q}_{\text{net},i}$ (en vatios térmicos, $\text{W}_{\text{th}}$) se calcula mediante:

$$\dot{Q}_{\text{net},i} = \dot{Q}_{\text{env},i} + \dot{Q}_{\text{puertas},i} + \dot{Q}_{\text{sol},i} + \dot{Q}_{\text{int},i} - \dot{Q}_{\text{cool},i}$$

Donde:

1. **Transferencia por envolvente ($\dot{Q}_{\text{env},i}$)**:
   $$\dot{Q}_{\text{env},i} = U A_{\text{eff},i} \cdot \left(T_{\text{ext}} - T_{\text{amb},i}\right), \quad U A_{\text{eff},i} = 14.5 + 0.32 \cdot V_i \ \text{[W/K]}$$
2. **Infiltración e intercambio por puertas abiertas ($\dot{Q}_{\text{puertas},i}$)**:
   $$\dot{Q}_{\text{puertas},i} = \left(28.0 \cdot N_{\text{puertas abiertas},i}\right) \cdot \left(T_{\text{ext}} - T_{\text{amb},i}\right) \ \text{[W]}$$
   Detectado dinámicamente a partir del estado `InteractiveDoor.IsOpen` de las puertas que comunican cada recinto.
3. **Ganancia por radiación solar ($\dot{Q}_{\text{sol},i}$)**:
   $$\dot{Q}_{\text{sol},i} = I_{\text{sol}}(t) \cdot f_{\text{sol},i} \cdot \left(160 + 55 \cdot \text{Planta}_i\right) \ \text{[W]}$$
   Las habitaciones de segunda planta ($\text{Planta}_i = 2$) reciben mayor carga térmica por proximidad a cubierta y fachadas expuestas.
4. **Ganancias térmicas internas ($\dot{Q}_{\text{int},i}$)**:
   $$\dot{Q}_{\text{int},i} = \dot{Q}_{\text{base},i} + \sum_{k \in \text{Luces}(i)} P_{\text{eléctrica},k} \ \text{[W]}$$
   Suma del calor metabólico/equipamiento base (`140 W` en zona social, `90 W` en dormitorios) más la potencia disipada por las luminarias `SmartLuminaireDevice` encendidas en ese recinto.
5. **Potencia frigorífica extraída por el Mini Split ($\dot{Q}_{\text{cool},i}$)**:
   $$\dot{Q}_{\text{cool},i} \ [\text{W}_{\text{th}}] = \dot{Q}_{\text{BTU/h},i} \times 0.29307107 \ \frac{\text{W}_{\text{th}}}{\text{BTU/h}}$$

La evolución de la temperatura del aire del recinto se integra sobre la capacidad calorífica efectiva del volumen de aire ($C_{\text{aire},i} = \max(18\,000,\ 1\,210 \cdot V_i) \ [\text{J/K}]$) con un factor de aceleración temporal interactiva ($\alpha_{\text{sim}} = 18\times$) para permitir observar la convergencia térmica durante las sesiones de inspección:

$$\frac{dT_{\text{amb},i}}{dt} = \frac{\alpha_{\text{sim}} \cdot \dot{Q}_{\text{net},i}}{C_{\text{aire},i}}$$

---

## 4. Diferenciación entre Capacidad Frigorífica (`BTU/h`) y Consumo Eléctrico (`W`)

El modelo (`HvacEnergyModel`) distingue rigurosamente entre la energía térmica extraída del aire ($\text{BTU/h}$ o $\text{W}_{\text{th}}$) y la potencia eléctrica demandada de la red ($\text{W}_{\text{e}}$):

1. **Factor de modulación Inverter ($m \in [0, 1]$)**:
   - Si el equipo está apagado, offline o en modo `FanOnly`: $m = 0$.
   - Si $T_{\text{amb}} - T_{\text{obj,eff}} \le -0.6\text{ °C}$: el compresor entra en corte por termostato ($m = 0$), manteniendo únicamente el ventilador interior activo.
   - Entre $\Delta T = 0.2\text{ °C}$ y $\Delta T = 4.2\text{ °C}$: el compresor modula continuamente entre carga mínima ($m_{\text{min}} = 0.22$, o $0.16$ en modo `Sleep`) y carga máxima ($m_{\text{max}} = 1.00$, o $0.72$ en modo `Sleep`).
2. **Capacidad frigorífica instantánea ($\dot{Q}_{\text{BTU/h}}$)**:
   $$\dot{Q}_{\text{BTU/h}} = \dot{Q}_{\text{nominal, BTU/h}} \cdot m \cdot k_{\text{fan}}$$
3. **Potencia eléctrica instantánea ($P_{\text{eléctrica}}$ en Vatios)**:
   $$P_{\text{eléctrica}} \ [\text{W}_{\text{e}}] = P_{\text{ventilador interior}} + \left(\frac{\dot{Q}_{\text{nominal, BTU/h}}}{\text{EER}_{\text{nominal}}}\right) \cdot m \cdot \eta_{\text{carga parcial}}(m) \cdot f_{\text{penalización ext}}(T_{\text{ext}})$$
   Con $\text{EER}_{\text{nominal}} = 11.8\ \text{BTU/(W}\cdot\text{h)}$ ($\text{COP} \approx 3.46$):
   - Para **`18,000 BTU/h` (`AC-P1-01`, $5\,275\ \text{W}_{\text{th}}$ térmicos)**: el consumo eléctrico varía entre **`~24 W`** (modo `FanOnly`), **`~310 W`** (compresor inverter al mínimo manteniendo setpoint) y **`~1,630 W`** (plena carga con tarde calurosa).
   - Para **`12,000 BTU/h` (`AC-P1-02` a `AC-P2-03`, $3\,517\ \text{W}_{\text{th}}$ térmicos)**: el consumo eléctrico varía entre **`~18 W`** (modo `FanOnly`), **`~210 W`** (modulación mínima) y **`~1,090 W`** (plena carga).

---

## 5. Parámetros Físicos Configurados por Ambiente

| Ambiente (`RoomName`) | Nivel | Equipo HVAC | Volumen Aprox. ($V_i$) | Factor Exposición Solar ($f_{\text{sol},i}$) | Capacidad Nominal ($\dot{Q}_{\text{nom}}$) | Potencia Térmica Máx. ($\text{W}_{\text{th}}$) | Potencia Eléctrica Nominal ($\text{W}_{\text{e}}$) |
|---|:---:|---|---:|:---:|---:|---:|---:|
| `Sala` (Hall y Sala) | P1 | `AC-P1-01` | `56.0 m³` | `0.72` | `18,000 BTU/h` | `5,275 W_th` | `1,525.4 W_e` |
| `Habitacion de Huespedes` | P1 | `AC-P1-02` | `34.0 m³` | `0.58` | `12,000 BTU/h` | `3,517 W_th` | `1,016.9 W_e` |
| `Habitacion Principal` | P2 | `AC-P2-01` | `42.0 m³` | `0.85` | `12,000 BTU/h` | `3,517 W_th` | `1,016.9 W_e` |
| `Habitacion Hija 1` | P2 | `AC-P2-02` | `31.0 m³` | `0.78` | `12,000 BTU/h` | `3,517 W_th` | `1,016.9 W_e` |
| `Habitacion Hija 2` | P2 | `AC-P2-03` | `31.0 m³` | `0.82` | `12,000 BTU/h` | `3,517 W_th` | `1,016.9 W_e` |

---

## 6. Hipótesis y Limitaciones Documentadas

1. **Aire bien mezclado por recinto**: Se asume temperatura uniforme dentro del volumen de cada habitación (modelo nodal de capacidad concentrada, sin CFD ni estratificación vertical).
2. **Inercia térmica simplificada**: La masa térmica de muros y losas se representa mediante una conductancia efectiva $UA_{\text{eff}}$ frente al exterior, acelerada por $\alpha_{\text{sim}} = 18\times$ para respuesta interactiva en tiempo real.
3. **Deshumidificación conceptual**: La reducción de humedad relativa en modos `Cooling` y `Dry` se modela como una relajación hacia `48 % HR` sin separar explícitamente calor sensible y calor latente psicrométrico.
4. **Pendiente de estudio profesional**: La selección definitiva de capacidades BTU/h, diámetros de tubería frigorífica, presiones de trabajo y protecciones eléctricas requiere diseño y firma de ingeniero mecánico/eléctrico matriculado.
