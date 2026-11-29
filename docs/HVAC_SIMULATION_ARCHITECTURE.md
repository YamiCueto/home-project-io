# Arquitectura de Simulación de Climatización Inteligente — HOME PROJECT (Hito 8.4.3)

## 1. Visión General

El subsistema de climatización inteligente (**Hito 8.4.3**) integra los **cinco sistemas Mini Split Inverter** instalados en la residencia con el núcleo domótico desacoplado `HomeProject.SmartHome` (creado en el Hito 8.4.1), reutilizando los contratos `ISmartDevice`, `SmartDeviceState`, `SmartDeviceCommand`, `SmartDeviceEvent`, `SmartDeviceRegistry`, `RoomDeviceRegistry`, `EnergyConsumer`, `SimulationClock` y `SmartHomePersistence`.

---

## 2. Catálogo de Equipos Mini Split Inverter Integrados

| Identificador (`DeviceId`) | Ambiente / Zona | Planta | Capacidad Térmica (`BTU/h`) | Potencia Eléctrica Nominal (`W` a EER `11.8`) | Objeto Evaporadora (`installations.fbx`) | Objeto Condensadora (`installations.fbx`) | Control Mural (`installations.fbx`) |
|---|---|:---:|---:|---:|---|---|---|
| `AC-P1-01` | Hall de bienvenida y sala (`Sala`) | P1 | `18,000 BTU/h` | `1,525.4 W` | `HVAC_Indoor_AC_P1_01` | `HVAC_Outdoor_AC_P1_01` | `HVAC_Control_AC_P1_01` |
| `AC-P1-02` | Habitación de huéspedes (`Habitacion de Huespedes`) | P1 | `12,000 BTU/h` | `1,016.9 W` | `HVAC_Indoor_AC_P1_02` | `HVAC_Outdoor_AC_P1_02` | `HVAC_Control_AC_P1_02` |
| `AC-P2-01` | Habitación principal (`Habitacion Principal`) | P2 | `12,000 BTU/h` | `1,016.9 W` | `HVAC_Indoor_AC_P2_01` | `HVAC_Outdoor_AC_P2_01` | `HVAC_Control_AC_P2_01` |
| `AC-P2-02` | Habitación hija 1 (`Habitacion Hija 1`) | P2 | `12,000 BTU/h` | `1,016.9 W` | `HVAC_Indoor_AC_P2_02` | `HVAC_Outdoor_AC_P2_02` | `HVAC_Control_AC_P2_02` |
| `AC-P2-03` | Habitación hija 2 (`Habitacion Hija 2`) | P2 | `12,000 BTU/h` | `1,016.9 W` | `HVAC_Indoor_AC_P2_03` | `HVAC_Outdoor_AC_P2_03` | `HVAC_Control_AC_P2_03` |
| **Total** | **5 Ambientes Climatizados** | **P1 / P2** | **`66,000 BTU/h`** | **`5,593.0 W`** | **5 Evaporadoras** | **5 Condensadoras** | **5 Controles Murales** |

---

## 3. Componentes de Software (`unity/Assets/HomeProject/Scripts/SmartHome/`)

```mermaid
flowchart TD
    subgraph Interaction["Capas de Interacción"]
        FPS["ResidentialFirstPersonController\n(Tecla E sobre HVAC_Control_AC_*)"]
        HUD["ResidentialHudController\n(Panel Domótico Tecla H)"]
    end

    subgraph Core["Núcleo Domótico (Reutilizado Hito 8.4.1)"]
        SHC["SmartHomeController"]
        REG["SmartDeviceRegistry & RoomDeviceRegistry"]
        NRG["EnergyConsumer"]
        PER["SmartHomePersistence"]
        CLK["SimulationClock (Soledad 10.92° N)"]
    end

    subgraph HvacSubsystem["Subsistema HVAC y Térmico (Hito 8.4.3)"]
        REM["HvacRemoteController\n(5 Controles Murales Interactivos)"]
        DEV["SmartHvacDevice : ISmartDevice\n(5 Sistemas Mini Split Inverter)"]
        MOD["HvacEnergyModel\n(Modulación Inverter BTU/h vs Watts)"]
        SIM["RoomThermalSimulator\n(Balance Térmico por Ambiente)"]
        TST["RoomThermalState\n(Estado Térmico Independiente)"]
    end

    FPS -->|Tecla E| REM
    REM -->|ExecuteDeviceCommand| SHC
    HUD -->|Escenarios / Setpoint / Modo| SHC
    SHC -->|SendCommand| REG
    REG -->|ExecuteCommand| DEV
    CLK -->|Hora Solar e Irradiancia| SIM
    SIM -->|StepThermalSimulation| TST
    SIM <-->|RefreshThermalTelemetry| DEV
    DEV -->|Calcula Modulación y Potencia| MOD
    DEV -->|OnDeviceStateChanged| REG
    SHC -->|RecalculateTotalPower| NRG
    SHC <-->|SaveState / LoadState| PER
```

### Responsabilidades por clase (SOLID / KISS / YAGNI)

1. **`SmartHvacDevice` (`SmartHvacDevice.cs`)**:
   - Implementa `ISmartDevice` (`SmartDeviceType.ClimateControl`).
   - Gestiona encendido/apagado independiente, temperatura objetivo (`16.0 °C .. 30.0 °C`), modo operativo (`HvacOperatingMode`), velocidad de ventilación (`HvacFanSpeed`), estado independiente de evaporadora (`IsEvaporatorActive`) y condensadora (`IsCondenserActive`), consumo eléctrico instantáneo (`InstantPowerWatts`) y energía acumulada en `Wh` (`CumulativeEnergyWh`) y `kWh` (`CumulativeEnergyKwh`).
   - Sincroniza la representación visual en tiempo real:
     - **Aleta deflectora motorizada (`_Aleta`)**: oscila suavemente entre `28°` y `56°` cuando la evaporadora está activa y se pliega a `0°` al apagarse.
     - **Display digital 3D (`_Display`)**: proyecta `T_objetivo | T_ambiente` (o `OFF | T_ambiente`).
     - **Indicadores LED (`_LED` en evaporadora y condensadora)**: cambian su emisión vía `MaterialPropertyBlock` según modo (`Cooling`: Cian, `FanOnly`: Ámbar, `Dry`: Naranja, `Auto`: Verde, `Sleep`: Violeta suave).
     - **Ventilador axial de condensadora (`_Ventilador`)**: rota entre `320 RPM` y `860 RPM` proporcionalmente al factor de modulación inverter cuando la condensadora está activa (`IsCondenserActive = true`, deteniéndose en modo `FanOnly` o `OFF`).
2. **`HvacOperatingMode` y `HvacFanSpeed` (`HvacEnergyModel.cs`)**:
   - Modos soportados: `Cooling` (Refrigeración), `FanOnly` (Ventilación sin compresor), `Dry` (Deshumidificación simplificada), `Auto` (Automático adaptativo) y `Sleep` (Descanso nocturno con compensación gradual de `+1.0 °C` y límite de modulación silenciosa al `72 %`).
   - Velocidades de ventilación: `Low`, `Medium`, `High`, `Auto`.
3. **`HvacEnergyModel` (`HvacEnergyModel.cs`)**:
   - Separa estrictamente la **potencia térmica frigorífica en `BTU/h`** (`18,000` o `12,000 BTU/h`) del **consumo eléctrico en vatios (`W`)**, calculando el factor de modulación inverter continuo (`0.16 .. 1.00`) en función de $\Delta T = T_{\text{ambiente}} - T_{\text{objetivo}}$, el EER nominal (`11.8 BTU/(Wh)`), la eficiencia a carga parcial y la penalización por temperatura exterior.
4. **`RoomThermalState` y `RoomThermalSimulator` (`RoomThermalSimulator.cs`)**:
   - Simula de forma independiente la evolución térmica y humedad relativa de cada ambiente considerando temperatura exterior diurna/nocturna de Soledad, Atlántico, irradiancia solar, volumen del recinto, transferencia por envolvente, apertura de puertas (`InteractiveDoor.IsOpen`), ganancias internas (ocupación + luminarias encendidas) y extracción térmica en `BTU/h` del equipo `SmartHvacDevice` asignado.
5. **`HvacRemoteController` (`HvacRemoteController.cs`)**:
   - Vincula cada panel mural (`HVAC_Control_AC_P1_01..P2_03`) con su respectivo `SmartHvacDevice`, permitiendo interacción con la tecla **`E`** en primera persona sin colisionar ni interferir con puertas, interruptores de luz (`Switch_*`) ni el cordel de la escalera retráctil.

---

## 4. Escenarios Domóticos Ampliados (7 Escenarios Configurables)

| Escenario | Comportamiento de Iluminación | Comportamiento de Climatización (HVAC) |
|---|---|---|
| **1. Llegada a casa** | Enciende acceso (`100 %`), hall (`100 %`) y sala (`90 %`) a `3000 K`. | Activa `AC-P1-01` (Sala/Hall) en modo `Cooling`, setpoint `23.0 °C`, ventilador `Auto`. |
| **2. Modo noche** | Atenúa luces guía (`25 %`, `2700 K`) en hall, escalera y corredor P2. | Activa `AC-P2-01`, `AC-P2-02` y `AC-P2-03` en modo `Sleep`, setpoint `24.0 °C`, ventilador `Low`. |
| **3. Modo ausencia** | Apaga los 19 circuitos de iluminación. | Apaga los 5 sistemas de climatización (`0 W` total). |
| **4. Reunión familiar** | Ilumina Roof Grill (`100 %`, `2800 K`), sala, comedor y circulaciones (`85 %`). | Activa `AC-P1-01` en modo `Cooling`, setpoint `21.5 °C`, ventilador `High`. |
| **5. Confort residencial** | Mantiene iluminadas sala principal y alcoba principal. | Activa climatización en zonas ocupadas (`AC-P1-01` a `22.0 °C`, `AC-P2-01` a `22.0 °C`, `AC-P2-02` y `AC-P2-03` a `23.0 °C`, modo `Cooling`, `Auto`); mantiene apagada habitación de huéspedes desocupada. |
| **6. Descanso nocturno** | Apaga luces sociales y deja luz guía mínima (`20 %`) en corredor P2. | Activa los 4 aires de dormitorios (`AC-P1-02`, `AC-P2-01`, `AC-P2-02`, `AC-P2-03`) en modo `Sleep`, ventilador `Low`, con temperaturas objetivo entre `23.5 °C` y `24.0 °C`. |
| **7. Ahorro energético** | Conserva iluminación manual activa sin encendidos innecesarios. | Apaga equipos en ambientes desocupados (`AC-P1-02`, `AC-P2-02`, `AC-P2-03`) y ajusta `AC-P1-01` y `AC-P2-01` a modo `Auto` con setpoint eficiente de `25.5 °C` y ventilador `Low`. |
