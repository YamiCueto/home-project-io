# Reporte Técnico — Hito 8.4.1: Arquitectura del Núcleo Domótico

## 1. Resumen Ejecutivo

- **Proyecto**: HOME PROJECT (`home-project-io`)
- **Rama**: `feature/hito-08-4-1-2-smart-home-lighting`
- **Commit base en `main`**: `5a1ac7f8e7e04c0a7b1af60cce6bf4099cb5796f`
- **Motor**: Unity `6000.6.11f1` — Universal Render Pipeline (`URP 17.6.0`, Forward+, HDR, MSAA 4x, SSAO, Shadows 4096)
- **Estado del Hito 8.4.1**: **APROBADO / VERIFICADO (100 % PASS)**

En el **Hito 8.4.1** se diseñó e implementó la arquitectura base del núcleo domótico (`HomeProject.SmartHome`), completamente desacoplada de la capa visual, libre de dependencias en la nube, orientada a comandos/eventos y preparada mediante contratos explícitos para integrar los subsistemas de iluminación (Hito 8.4.2), generación solar y baterías (Hito 8.4.3), climatización HVAC (Hito 8.4.4), sensores (Hito 8.4.5) y conectividad externa con Home Assistant / MQTT (Hito 8.6).

---

## 2. Entregables Implementados del Núcleo Domótico

| Componente / Entregable | Ubicación | Estado |
|---|---|---|
| Contratos base (`ISmartDevice`, `SmartDeviceState`, `SmartDeviceType`, `SmartDeviceCommand`, `SmartDeviceEvent`, `ISmartHomeExternalAdapter`) | `unity/Assets/HomeProject/Scripts/SmartHome/SmartHomeContracts.cs` | Completado |
| Registro único y agrupación espacial (`SmartDeviceRegistry`, `RoomDeviceRegistry`, `EnergyConsumer`) | `unity/Assets/HomeProject/Scripts/SmartHome/SmartDeviceRegistry.cs` | Completado |
| Reloj de simulación 24 h para Soledad, Atlántico (`10.92° N`) (`SimulationClock`) | `unity/Assets/HomeProject/Scripts/SmartHome/SimulationClock.cs` | Completado |
| Persistencia local JSON (`SmartHomePersistence`) | `unity/Assets/HomeProject/Scripts/SmartHome/SmartHomePersistence.cs` | Completado |
| Orquestador y escenarios (`SmartHomeController`) | `unity/Assets/HomeProject/Scripts/SmartHome/SmartHomeController.cs` | Completado |
| Documentación de arquitectura | `docs/SMART_HOME_ARCHITECTURE.md` | Completado |
| Catálogo JSON de dispositivos registrados | `docs/SMART_DEVICE_CATALOG.json` y `validation/SMART_DEVICE_CATALOG.json` | Completado |

---

## 3. Verificación Automatizada de Contratos y Pruebas Negativas

El núcleo domótico fue auditado tanto en pruebas unitarias/estructurales (**EditMode 6/6 PASS**) como en pruebas negativas (**11/11 PASS**, incluyendo dos pruebas negativas específicas de domótica):

- **`NEG_10_DUPLICATE_SMART_DEVICE_ID`**: Verifica que `SmartDeviceRegistry.RegisterDevice` rechaza el registro de un dispositivo con `DeviceId` duplicado (`Identificador duplicado: LIGHT_P1_SALA`), garantizando integridad referencial en el catálogo.
- **`NEG_11_OFFLINE_SMART_DEVICE`**: Verifica que un dispositivo marcado como no disponible (`IsAvailable = false` mediante comando `SET_AVAILABILITY`) rechaza cualquier orden de encendido o cambio de intensidad (`offline_command_rejected = True`) y conserva `InstantPowerWatts = 0 W`.
- **Persistencia JSON (`SmartHomePersistence`)**: Verificada en PlayMode guardando el estado completo de los 19 dispositivos y la hora simulada en `validation/SMART_HOME_STATE.json`, mutando los circuitos y restaurando exactamente la configuración previa y la demanda en vatios.
