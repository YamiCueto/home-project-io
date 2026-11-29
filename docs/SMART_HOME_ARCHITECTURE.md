# Arquitectura del Sistema Domótico — HOME PROJECT (Hito 8.4.1)

## 1. Visión General y Principios de Diseño

El núcleo domótico de **HOME PROJECT** (`HomeProject.SmartHome`) proporciona una infraestructura modular, desacoplada, determinista y orientada a eventos dentro de **Unity 6000.6.11f1 (URP 17.6.0)**, ejecutándose 100 % en local sin dependencia de servicios externos en la nube y preparada mediante contratos explícitos para su futura conexión con **Home Assistant**, **MQTT**, **WebSockets** o pasarelas REST en el **Hito 8.6**.

### Principios arquitectónicos

1. **Desacoplamiento por contratos (`ISmartDevice`, `ISmartHomeExternalAdapter`)**: Ningún subsistema de interfaz o entrada modifica directamente componentes visuales (`Light`, `MeshRenderer`) sin pasar por el bus de comandos del `SmartHomeController`.
2. **Modelo orientado a comandos y eventos (`SmartDeviceCommand` -> `SmartDeviceEvent`)**: Cada cambio de estado se solicita mediante un comando tipado, se valida contra la disponibilidad (`IsAvailable`) y capacidades del dispositivo, actualiza el estado interno (`SmartDeviceState`) y emite un evento inmutable con marca de tiempo simulada (`SimulatedHour`).
3. **Agrupación jerárquica por habitación y planta (`RoomDeviceRegistry`)**: Los dispositivos se indexan tanto por identificador único (`DeviceId`) como por ambiente arquitectónico (`RoomName`, congruente con las 18 zonas de `NAVIGATION_MAP.md`) y nivel (`FloorLevel`: P1, P2, P3).
4. **Trazabilidad energética en tiempo real (`EnergyConsumer`)**: Cada dispositivo reporta su potencia nominal (`NominalPowerWatts`) y su consumo instantáneo real (`InstantPowerWatts`), recalculando automáticamente la demanda agregada y la energía acumulada en `Wh` a medida que avanza el reloj de simulación (`SimulationClock`).
5. **Persistencia local resiliente (`SmartHomePersistence`)**: El estado de todos los dispositivos registrados, la hora simulada y el escenario activo se serializan en formato JSON local (`validation/SMART_HOME_STATE.json`), permitiendo guardar y restaurar sesiones sin pérdida de sincronización visual ni energética.

---

## 2. Diagrama de Componentes y Flujo de Datos

```mermaid
flowchart TD
    subgraph Input["Capas de Entrada e Interacción"]
        FPS["ResidentialFirstPersonController\n(Tecla E sobre Switch_*)"]
        UI["Panel Domótico Provisional\n(Tecla H / Menú Pausa)"]
        EXT["ISmartHomeExternalAdapter\n(Futuro MQTT / Home Assistant - Hito 8.6)"]
    end

    subgraph Core["Núcleo Domótico (Hito 8.4.1)"]
        SHC["SmartHomeController\n(Orquestador y Escenarios)"]
        REG["SmartDeviceRegistry\n(Catálogo único por DeviceId)"]
        ROOM["RoomDeviceRegistry\n(Agrupación por Habitación / Planta)"]
        CLK["SimulationClock\n(Ciclo Solar 24h - Lat. 10.92° N)"]
        NRG["EnergyConsumer\n(Demanda Instantánea W y Energía Wh)"]
        PER["SmartHomePersistence\n(Serialización JSON Local)"]
    end

    subgraph Devices["Implementaciones ISmartDevice"]
        LUM["SmartLuminaireDevice (Hito 8.4.2)\n19 Circuitos de Iluminación"]
        FUT["Futuros Dispositivos (Hitos 8.4.3 - 8.4.5)\nPV / Baterías / HVAC / Sensores"]
    end

    FPS -->|SmartLightSwitch.Interact| SHC
    UI -->|ApplyScenario / ToggleRoom / SetTime| SHC
    EXT <-->|OnExternalCommandReceived / PublishDeviceEvent| SHC

    SHC -->|SendCommand| REG
    REG -->|ExecuteCommand| LUM
    REG -.->|ExecuteCommand| FUT
    LUM -->|OnStateChanged: SmartDeviceEvent| REG
    REG -->|Evento propagado| SHC
    SHC -->|Recalculate| NRG
    SHC -->|Indexación espacial| ROOM
    SHC <-->|SaveState / LoadState| PER
    CLK -->|OnTimeUpdated: Hora e Irradiancia| SHC
```

---

## 3. Contratos y Clases Principales (`unity/Assets/HomeProject/Scripts/SmartHome/`)

| Archivo | Clase / Interfaz / Enum | Responsabilidad Técnica |
|---|---|---|
| `SmartHomeContracts.cs` | `SmartDeviceType` | Enumeración extensible de dominios domóticos: `Lighting`, `Hvac`, `SolarPv`, `BatteryStorage`, `HybridInverter`, `OccupancySensor`, `DoorWindowSensor`, `EnvironmentalSensor`, `SmartAppliance`. |
| `SmartHomeContracts.cs` | `SmartDeviceState` | Estructura serializable de estado por dispositivo: `IsOn`, `IsAvailable`, `IntensityNormalized` (`0.0..1.0`), `ColorTemperatureKelvin` (`2700..6500 K`), `InstantPowerWatts` y `ActiveScenarioTag`. |
| `SmartHomeContracts.cs` | `SmartDeviceCommand` | Comando estandarizado (`CommandName`: `TURN_ON`, `TURN_OFF`, `TOGGLE`, `SET_INTENSITY`, `SET_COLOR_TEMP`, `SET_AVAILABILITY`, `NumericValue`, `TextValue`, `Source`). |
| `SmartHomeContracts.cs` | `SmartDeviceEvent` | Evento emitido tras cada transición válida (`DeviceId`, `RoomName`, `DeviceType`, `EventName`, `PreviousState`, `CurrentState`, `SimulatedHour`). |
| `SmartHomeContracts.cs` | `ISmartDevice` | Contrato obligatorio para cualquier dispositivo domótico: identidad, ubicación (`RoomName`, `FloorLevel`), consumo eléctrico, ejecución de comandos, restauración de estado y notificación de eventos. |
| `SmartHomeContracts.cs` | `ISmartHomeExternalAdapter` | Punto de extensión desacoplado para pasarelas externas (MQTT / Home Assistant / WebSockets). |
| `SmartDeviceRegistry.cs` | `SmartDeviceRegistry` | Registro central con validación estricta de unicidad de `DeviceId` (rechaza duplicados con excepción controlada verificada en `NEG_10_DUPLICATE_SMART_DEVICE_ID`). |
| `SmartDeviceRegistry.cs` | `RoomDeviceRegistry` | Índice espacial por habitación y planta que permite encender, apagar o consultar circuitos por zona arquitectónica. |
| `SmartDeviceRegistry.cs` | `EnergyConsumer` | Agregador energético que calcula `TotalInstantPowerWatts`, `LightingPowerWatts`, `HvacPowerWatts`, `ActiveDeviceCount` y `CumulativeEnergyWh`. |
| `SimulationClock.cs` | `SimulationClock` | Reloj solar de 24 horas calibrado para **Soledad, Atlántico (`10.92° N`)**, con presets rápidos (`06:00`, `12:00`, `18:00`, `22:00`), control de velocidad y cálculo de factor de irradiancia solar (`SolarIrradianceFactor`) para el modelo fotovoltaico del Hito 8.4.3. |
| `SmartLuminaireDevice.cs` | `SmartLuminaireDevice` | Implementación de `ISmartDevice` para luminarias URP: gestiona luz puntual/focal, intensidad regulable (`IsDimmable`), temperatura de color (`KelvinToRgb`), emisión visual sincronizada mediante `MaterialPropertyBlock` (`_EmissionColor`) y cálculo cuadrático/lineal de potencia en vatios. |
| `SmartLightSwitch.cs` | `SmartLightSwitch` | Interruptor físico de pared/poste vinculado por `TargetDeviceId` a un circuito `SmartLuminaireDevice`, accionable en primera persona con la tecla `E`. |
| `SmartHomePersistence.cs` | `SmartHomePersistence` | Guardado y carga determinista de instantáneas (`SmartHomePersistenceData`) en disco local (`validation/SMART_HOME_STATE.json`). |
| `SmartHomeController.cs` | `SmartHomeController` | Fachada principal del sistema domótico: inicializa los 19 circuitos y 19 interruptores, coordina los 4 escenarios residenciales, expone la UI provisional (`H`) y exporta `docs/SMART_DEVICE_CATALOG.json`. |

---

## 4. Preparación para Hitos Posteriores (8.4.3 a 8.6)

- **Hito 8.4.3 (Generación Fotovoltaica y Baterías)**: `SimulationClock.SolarIrradianceFactor` entrega una curva continua `0.0..1.0` sincronizada con la elevación solar real para alimentar los 14 paneles de `550 W` (`7.70 kWp`), el inversor híbrido y el banco de baterías, mientras que `EnergyConsumer.TotalInstantPowerWatts` provee la carga instantánea de consumo.
- **Hito 8.4.4 (Climatización HVAC)**: `SmartDeviceType.Hvac` y `EnergyConsumer.HvacPowerWatts` ya están contemplados en el modelo de datos para integrar los 5 sistemas Mini-Split Inverter instalados en el Hito 8.3.4.
- **Hito 8.6 (Integración Home Assistant / MQTT)**: `SmartHomeController.AttachExternalAdapter(ISmartHomeExternalAdapter)` conecta cualquier adaptador de red al bus de comandos y eventos sin alterar las clases de dispositivos ni la lógica de escena.
