using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HomeProject.SmartHome
{
    [Serializable]
    public class SmartCircuitSpec
    {
        public string deviceId;
        public string displayName;
        public int floorLevel;
        public string roomName;
        public string luminaireObjectName;
        public string switchObjectName;
        public float nominalWatts;
        public float lightRange;
        public float maxLightIntensity;
        public float defaultKelvin;
        public bool isDimmable;
        public bool isEssentialExterior;
    }

    [Serializable]
    public class SmartHvacSpec
    {
        public string deviceId;
        public string displayName;
        public int floorLevel;
        public string roomName;
        public string evaporatorObjectName;
        public string condenserObjectName;
        public string controllerObjectName;
        public float capacityBtuPerHour;
        public float nominalWatts;
        public float initialAmbientTempC;
        public float defaultTargetTempC;
    }

    [Serializable]
    public class SmartDeviceCatalogEntry
    {
        public bool registeredSmartDevice = true;
        public string interactionComponent;
        public string deviceId;
        public string displayName;
        public string deviceType;
        public int floorLevel;
        public string roomName;
        public float nominalPowerWatts;
        public float thermalCapacityBtuPerHour;
        public bool isDimmable;
        public string luminaireObject;
        public string switchObject;
        public string evaporatorObject;
        public string condenserObject;
        public string controllerObject;
        public string[] supportedCommands;
    }

    [Serializable]
    public class SmartDeviceCatalogDocument
    {
        public string project = "HOME PROJECT";
        public string milestone = "Hito 8.4.3";
        public int totalCircuits;
        public int totalHvacSystems;
        public int totalSecurityGates = 1;
        public int totalRegisteredSmartDevices;
        public int totalCatalogElements;
        public float totalNominalLightingWatts;
        public float totalNominalHvacWatts;
        public float totalThermalCapacityBtuPerHour;
        public List<SmartDeviceCatalogEntry> devices = new List<SmartDeviceCatalogEntry>();
    }

    public class SmartHomeController : MonoBehaviour
    {
        public const string ScenarioArrival = "Llegada a casa";
        public const string ScenarioNight = "Modo noche";
        public const string ScenarioAway = "Modo ausencia";
        public const string ScenarioFamilyGathering = "Reunion familiar";
        public const string ScenarioResidentialComfort = "Confort residencial";
        public const string ScenarioNightRest = "Descanso nocturno";
        public const string ScenarioEnergySaving = "Ahorro energetico";

        public static SmartHomeController Instance { get; private set; }

        private static readonly SmartCircuitSpec[] CircuitSpecs =
        {
            new SmartCircuitSpec { deviceId = "LIGHT_P1_ACCESO", displayName = "Luz Acceso Peatonal", floorLevel = 1, roomName = "Acceso Peatonal", luminaireObjectName = "Lum_P1_Acceso_Peatonal", switchObjectName = "Switch_P1_Acceso_Peatonal", nominalWatts = 24f, lightRange = 5.5f, maxLightIntensity = 3.2f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = true },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_HALL", displayName = "Luz Hall de Bienvenida", floorLevel = 1, roomName = "Hall de Bienvenida", luminaireObjectName = "Lum_P1_Hall_Bienvenida", switchObjectName = "Switch_P1_Hall_Bienvenida", nominalWatts = 15f, lightRange = 3.6f, maxLightIntensity = 2.8f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_SALA", displayName = "Luz Sala Principal", floorLevel = 1, roomName = "Sala", luminaireObjectName = "Lum_P1_Sala", switchObjectName = "Switch_P1_Sala", nominalWatts = 32f, lightRange = 4.6f, maxLightIntensity = 3.6f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_GARAJE", displayName = "Luz Garaje", floorLevel = 1, roomName = "Garaje", luminaireObjectName = "Lum_P1_Garaje", switchObjectName = "Switch_P1_Garaje", nominalWatts = 36f, lightRange = 4.8f, maxLightIntensity = 3.8f, defaultKelvin = 4500f, isDimmable = false, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_COMEDOR", displayName = "Luz Comedor", floorLevel = 1, roomName = "Comedor", luminaireObjectName = "Lum_P1_Comedor", switchObjectName = "Switch_P1_Comedor", nominalWatts = 24f, lightRange = 3.8f, maxLightIntensity = 3.2f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_COCINA", displayName = "Luz Cocina", floorLevel = 1, roomName = "Cocina", luminaireObjectName = "Lum_P1_Cocina", switchObjectName = "Switch_P1_Cocina", nominalWatts = 28f, lightRange = 3.6f, maxLightIntensity = 3.6f, defaultKelvin = 4000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_BANO_SOCIAL", displayName = "Luz Bano Social", floorLevel = 1, roomName = "Bano Social", luminaireObjectName = "Lum_P1_Bano_Social", switchObjectName = "Switch_P1_Bano_Social", nominalWatts = 14f, lightRange = 3.0f, maxLightIntensity = 2.6f, defaultKelvin = 3500f, isDimmable = false, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_HUESPEDES", displayName = "Luz Habitacion de Huespedes", floorLevel = 1, roomName = "Habitacion de Huespedes", luminaireObjectName = "Lum_P1_Habitacion_Huespedes", switchObjectName = "Switch_P1_Habitacion_Huespedes", nominalWatts = 18f, lightRange = 4.0f, maxLightIntensity = 3.0f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_LAVANDERIA", displayName = "Luz Patio y Lavanderia", floorLevel = 1, roomName = "Lavanderia / Patio", luminaireObjectName = "Lum_P1_Lavanderia_Patio", switchObjectName = "Switch_P1_Lavanderia_Patio", nominalWatts = 22f, lightRange = 4.2f, maxLightIntensity = 3.2f, defaultKelvin = 4000f, isDimmable = false, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P1_P2_ESCALERA", displayName = "Luz Escalera", floorLevel = 1, roomName = "Escalera", luminaireObjectName = "Lum_P1_P2_Escalera", switchObjectName = "Switch_P1_Escalera", nominalWatts = 16f, lightRange = 4.2f, maxLightIntensity = 2.8f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P2_CORREDOR", displayName = "Luz Corredor Superior", floorLevel = 2, roomName = "Corredor Superior", luminaireObjectName = "Lum_P2_Corredor_Superior", switchObjectName = "Switch_P2_Corredor_Superior", nominalWatts = 16f, lightRange = 4.2f, maxLightIntensity = 2.8f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P2_MASTER", displayName = "Luz Habitacion Principal", floorLevel = 2, roomName = "Habitacion Principal", luminaireObjectName = "Lum_P2_Habitacion_Principal", switchObjectName = "Switch_P2_Habitacion_Principal", nominalWatts = 24f, lightRange = 4.6f, maxLightIntensity = 3.4f, defaultKelvin = 2700f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P2_VESTIER", displayName = "Luz Vestier Principal", floorLevel = 2, roomName = "Vestidor", luminaireObjectName = "Lum_P2_Vestier", switchObjectName = "Switch_P2_Vestier", nominalWatts = 14f, lightRange = 3.2f, maxLightIntensity = 2.8f, defaultKelvin = 3500f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P2_BANO_PRINCIPAL", displayName = "Luz Bano Principal", floorLevel = 2, roomName = "Bano Principal", luminaireObjectName = "Lum_P2_Bano_Principal", switchObjectName = "Switch_P2_Bano_Principal", nominalWatts = 16f, lightRange = 3.4f, maxLightIntensity = 3.0f, defaultKelvin = 3500f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P2_HIJA_1", displayName = "Luz Habitacion Hija 1", floorLevel = 2, roomName = "Habitacion Hija 1", luminaireObjectName = "Lum_P2_Habitacion_Hija_1", switchObjectName = "Switch_P2_Habitacion_Hija_1", nominalWatts = 18f, lightRange = 3.8f, maxLightIntensity = 3.0f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P2_HIJA_2", displayName = "Luz Habitacion Hija 2", floorLevel = 2, roomName = "Habitacion Hija 2", luminaireObjectName = "Lum_P2_Habitacion_Hija_2", switchObjectName = "Switch_P2_Habitacion_Hija_2", nominalWatts = 18f, lightRange = 3.8f, maxLightIntensity = 3.0f, defaultKelvin = 3000f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P2_BANO_COMPARTIDO", displayName = "Luz Bano Compartido", floorLevel = 2, roomName = "Bano Compartido", luminaireObjectName = "Lum_P2_Bano_Compartido", switchObjectName = "Switch_P2_Bano_Compartido", nominalWatts = 14f, lightRange = 3.0f, maxLightIntensity = 2.6f, defaultKelvin = 3500f, isDimmable = false, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P3_ROOF_GRILL", displayName = "Luz Terraza Roof Grill", floorLevel = 3, roomName = "Cubierta Tecnica", luminaireObjectName = "Lum_P3_Terraza_Roof_Grill", switchObjectName = "Switch_P3_Terraza_Roof_Grill", nominalWatts = 42f, lightRange = 6.2f, maxLightIntensity = 4.0f, defaultKelvin = 2800f, isDimmable = true, isEssentialExterior = false },
            new SmartCircuitSpec { deviceId = "LIGHT_P3_ZONA_TECNICA", displayName = "Luz Zona Tecnica Exterior", floorLevel = 3, roomName = "Zona Tecnica Exterior", luminaireObjectName = "Lum_P3_Zona_Tecnica", switchObjectName = "Switch_P3_Zona_Tecnica", nominalWatts = 20f, lightRange = 4.5f, maxLightIntensity = 3.2f, defaultKelvin = 4500f, isDimmable = false, isEssentialExterior = false }
        };

        private static readonly SmartHvacSpec[] HvacSpecs =
        {
            new SmartHvacSpec { deviceId = "AC-P1-01", displayName = "Aire Hall y Sala Principal", floorLevel = 1, roomName = "Sala", evaporatorObjectName = "HVAC_Indoor_AC_P1_01", condenserObjectName = "HVAC_Outdoor_AC_P1_01", controllerObjectName = "HVAC_Control_AC_P1_01", capacityBtuPerHour = 18000f, nominalWatts = 1525.4f, initialAmbientTempC = 29.4f, defaultTargetTempC = 22.0f },
            new SmartHvacSpec { deviceId = "AC-P1-02", displayName = "Aire Habitacion de Huespedes", floorLevel = 1, roomName = "Habitacion de Huespedes", evaporatorObjectName = "HVAC_Indoor_AC_P1_02", condenserObjectName = "HVAC_Outdoor_AC_P1_02", controllerObjectName = "HVAC_Control_AC_P1_02", capacityBtuPerHour = 12000f, nominalWatts = 1016.9f, initialAmbientTempC = 28.8f, defaultTargetTempC = 23.0f },
            new SmartHvacSpec { deviceId = "AC-P2-01", displayName = "Aire Habitacion Principal", floorLevel = 2, roomName = "Habitacion Principal", evaporatorObjectName = "HVAC_Indoor_AC_P2_01", condenserObjectName = "HVAC_Outdoor_AC_P2_01", controllerObjectName = "HVAC_Control_AC_P2_01", capacityBtuPerHour = 12000f, nominalWatts = 1016.9f, initialAmbientTempC = 30.2f, defaultTargetTempC = 22.0f },
            new SmartHvacSpec { deviceId = "AC-P2-02", displayName = "Aire Habitacion Hija 1", floorLevel = 2, roomName = "Habitacion Hija 1", evaporatorObjectName = "HVAC_Indoor_AC_P2_02", condenserObjectName = "HVAC_Outdoor_AC_P2_02", controllerObjectName = "HVAC_Control_AC_P2_02", capacityBtuPerHour = 12000f, nominalWatts = 1016.9f, initialAmbientTempC = 29.8f, defaultTargetTempC = 23.0f },
            new SmartHvacSpec { deviceId = "AC-P2-03", displayName = "Aire Habitacion Hija 2", floorLevel = 2, roomName = "Habitacion Hija 2", evaporatorObjectName = "HVAC_Indoor_AC_P2_03", condenserObjectName = "HVAC_Outdoor_AC_P2_03", controllerObjectName = "HVAC_Control_AC_P2_03", capacityBtuPerHour = 12000f, nominalWatts = 1016.9f, initialAmbientTempC = 30.0f, defaultTargetTempC = 23.0f }
        };

        private SmartDeviceRegistry deviceRegistry;
        private RoomDeviceRegistry roomRegistry;
        private EnergyConsumer energyConsumer;
        private SmartHomePersistence persistence;
        private SimulationClock simulationClock;
        private RoomThermalSimulator thermalSimulator;
        private readonly List<ISmartHomeExternalAdapter> externalAdapters = new List<ISmartHomeExternalAdapter>();
        private readonly List<SmartLightSwitch> switches = new List<SmartLightSwitch>();
        private readonly List<SmartHvacDevice> hvacDevices = new List<SmartHvacDevice>();
        private readonly List<HvacRemoteController> hvacControllers = new List<HvacRemoteController>();
        private bool initialized;

        public SmartDeviceRegistry DeviceRegistry
        {
            get { EnsureInitialized(); return deviceRegistry; }
        }
        public RoomDeviceRegistry RoomRegistry
        {
            get { EnsureInitialized(); return roomRegistry; }
        }
        public EnergyConsumer Energy
        {
            get { EnsureInitialized(); return energyConsumer; }
        }
        public SmartHomePersistence Persistence
        {
            get { EnsureInitialized(); return persistence; }
        }
        public SimulationClock Clock
        {
            get { EnsureInitialized(); return simulationClock; }
        }
        public RoomThermalSimulator ThermalSimulator
        {
            get { EnsureInitialized(); return thermalSimulator; }
        }
        public IReadOnlyList<SmartLightSwitch> Switches
        {
            get { EnsureInitialized(); return switches; }
        }
        public IReadOnlyList<SmartHvacDevice> HvacDevices
        {
            get { EnsureInitialized(); return hvacDevices; }
        }
        public IReadOnlyList<HvacRemoteController> HvacControllers
        {
            get { EnsureInitialized(); return hvacControllers; }
        }
        public string ActiveScenarioName { get; private set; } = "Manual";
        public bool ShowControlPanel { get; set; }

        public event Action<SmartDeviceEvent> OnSmartEventDispatched;
        public event Action<string> OnScenarioActivated;

        public static IReadOnlyList<SmartCircuitSpec> GetCircuitSpecifications()
        {
            return CircuitSpecs;
        }

        public static IReadOnlyList<SmartHvacSpec> GetHvacSpecifications()
        {
            return HvacSpecs;
        }

        private void Awake()
        {
            Instance = this;
            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            if (initialized && deviceRegistry != null && deviceRegistry.Count >= CircuitSpecs.Length + HvacSpecs.Length)
            {
                return;
            }

            Instance = this;
            deviceRegistry = new SmartDeviceRegistry();
            roomRegistry = new RoomDeviceRegistry();
            energyConsumer = new EnergyConsumer(deviceRegistry);
            persistence = new SmartHomePersistence();

            simulationClock = GetComponent<SimulationClock>();
            if (simulationClock == null)
            {
                simulationClock = gameObject.AddComponent<SimulationClock>();
            }

            deviceRegistry.OnAnyDeviceStateChanged += HandleDeviceEvent;

            switches.Clear();
            hvacDevices.Clear();
            hvacControllers.Clear();
            BuildAndRegisterLightingCircuits();
            BuildAndRegisterHvacSystems();

            thermalSimulator = GetComponent<RoomThermalSimulator>();
            if (thermalSimulator == null)
            {
                thermalSimulator = gameObject.AddComponent<RoomThermalSimulator>();
            }
            thermalSimulator.EnsureInitialized();

            energyConsumer.RecalculateTotalPower();
            initialized = true;
        }

        private void BuildAndRegisterLightingCircuits()
        {
            for (int i = 0; i < CircuitSpecs.Length; i++)
            {
                SmartCircuitSpec spec = CircuitSpecs[i];
                GameObject lumGo = GameObject.Find(spec.luminaireObjectName);
                if (lumGo == null)
                {
                    lumGo = new GameObject(spec.luminaireObjectName);
                    lumGo.transform.SetParent(transform, false);
                }

                SmartLuminaireDevice lum = lumGo.GetComponent<SmartLuminaireDevice>();
                if (lum == null)
                {
                    lum = lumGo.AddComponent<SmartLuminaireDevice>();
                }

                Vector3 offset = spec.floorLevel == 3 ? new Vector3(0f, -0.20f, 0f) : new Vector3(0f, -0.12f, 0f);
                lum.Configure(
                    spec.deviceId,
                    spec.displayName,
                    spec.floorLevel,
                    spec.roomName,
                    spec.nominalWatts,
                    spec.lightRange,
                    spec.maxLightIntensity,
                    spec.defaultKelvin,
                    spec.isDimmable,
                    offset);

                if (spec.deviceId == "LIGHT_P1_ACCESO")
                {
                    for (int a = 1; a <= 5; a++)
                    {
                        GameObject apl = GameObject.Find("Aplique_Ext_" + a);
                        if (apl != null)
                        {
                            lum.AddLinkedRenderer(apl.GetComponent<Renderer>());
                        }
                    }
                }
                else if (spec.deviceId == "LIGHT_P3_ROOF_GRILL")
                {
                    for (int l = 0; l <= 1; l++)
                    {
                        GameObject strip = GameObject.Find("Luz_Pergola_Lineal_" + l);
                        if (strip != null)
                        {
                            lum.AddLinkedRenderer(strip.GetComponent<Renderer>());
                        }
                    }
                }

                if (deviceRegistry.TryRegister(lum, out _))
                {
                    roomRegistry.IndexDevice(lum);
                }

                GameObject swGo = GameObject.Find(spec.switchObjectName);
                if (swGo == null)
                {
                    swGo = new GameObject(spec.switchObjectName);
                    swGo.transform.SetParent(transform, false);
                }
                SmartLightSwitch sw = swGo.GetComponent<SmartLightSwitch>();
                if (sw == null)
                {
                    sw = swGo.AddComponent<SmartLightSwitch>();
                }
                sw.Configure(spec.switchObjectName, spec.deviceId, spec.roomName, spec.floorLevel);
                switches.Add(sw);
            }
        }

        private void BuildAndRegisterHvacSystems()
        {
            for (int i = 0; i < HvacSpecs.Length; i++)
            {
                SmartHvacSpec spec = HvacSpecs[i];
                GameObject evapGo = GameObject.Find(spec.evaporatorObjectName);
                if (evapGo == null)
                {
                    evapGo = new GameObject(spec.evaporatorObjectName);
                    evapGo.transform.SetParent(transform, false);
                }

                SmartHvacDevice hvac = evapGo.GetComponent<SmartHvacDevice>();
                if (hvac == null)
                {
                    hvac = evapGo.AddComponent<SmartHvacDevice>();
                }

                hvac.Configure(
                    spec.deviceId,
                    spec.displayName,
                    spec.floorLevel,
                    spec.roomName,
                    spec.capacityBtuPerHour,
                    spec.initialAmbientTempC,
                    spec.defaultTargetTempC,
                    spec.evaporatorObjectName,
                    spec.condenserObjectName);

                if (deviceRegistry.TryRegister(hvac, out _))
                {
                    roomRegistry.IndexDevice(hvac);
                }
                hvacDevices.Add(hvac);

                GameObject ctrlGo = GameObject.Find(spec.controllerObjectName);
                if (ctrlGo == null)
                {
                    ctrlGo = new GameObject(spec.controllerObjectName);
                    ctrlGo.transform.SetParent(transform, false);
                }

                HvacRemoteController remote = ctrlGo.GetComponent<HvacRemoteController>();
                if (remote == null)
                {
                    remote = ctrlGo.AddComponent<HvacRemoteController>();
                }
                remote.Configure(spec.controllerObjectName, spec.deviceId, spec.roomName, spec.floorLevel);
                hvacControllers.Add(remote);
            }
        }

        public SmartHvacDevice GetHvacById(string id)
        {
            EnsureInitialized();
            ISmartDevice dev = deviceRegistry.GetById(id);
            return dev as SmartHvacDevice;
        }

        public void RegisterExternalAdapter(ISmartHomeExternalAdapter adapter)
        {
            if (adapter != null && !externalAdapters.Contains(adapter))
            {
                externalAdapters.Add(adapter);
            }
        }

        public bool ExecuteDeviceCommand(SmartDeviceCommand command)
        {
            EnsureInitialized();
            if (command == null || string.IsNullOrEmpty(command.deviceId))
            {
                return false;
            }
            ISmartDevice dev = deviceRegistry.GetById(command.deviceId);
            if (dev == null)
            {
                return false;
            }
            bool ok = dev.ExecuteCommand(command);
            if (ok)
            {
                energyConsumer.RecalculateTotalPower();
            }
            return ok;
        }

        public void TurnAllLights(bool turnOn)
        {
            EnsureInitialized();
            IReadOnlyList<ISmartDevice> all = deviceRegistry.AllDevices;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i] != null && all[i].DeviceType == SmartDeviceType.Lighting)
                {
                    all[i].ExecuteCommand(turnOn
                        ? SmartDeviceCommand.TurnOn(all[i].DeviceId)
                        : SmartDeviceCommand.TurnOff(all[i].DeviceId));
                }
            }
            ActiveScenarioName = turnOn ? "Todo Encendido" : "Todo Apagado";
            energyConsumer.RecalculateTotalPower();
        }

        public void TurnAllHvac(bool turnOn)
        {
            EnsureInitialized();
            for (int i = 0; i < hvacDevices.Count; i++)
            {
                if (hvacDevices[i] != null)
                {
                    hvacDevices[i].ExecuteCommand(turnOn
                        ? SmartDeviceCommand.TurnOn(hvacDevices[i].DeviceId)
                        : SmartDeviceCommand.TurnOff(hvacDevices[i].DeviceId));
                }
            }
            energyConsumer.RecalculateTotalPower();
        }

        public void ActivateScenarioArrival()
        {
            EnsureInitialized();
            TurnAllLights(false);
            TurnAllHvac(false);
            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_ACCESO", 1.0f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P1_ACCESO", 3000f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_ACCESO"));

            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_HALL", 1.0f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P1_HALL", 3000f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_HALL"));

            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_SALA", 0.90f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P1_SALA", 3000f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_SALA"));

            ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode("AC-P1-01", HvacOperatingMode.Cooling));
            ExecuteDeviceCommand(SmartDeviceCommand.SetFanSpeed("AC-P1-01", HvacFanSpeed.Auto));
            ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature("AC-P1-01", 23.0f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("AC-P1-01"));

            ActiveScenarioName = ScenarioArrival;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioNightMode()
        {
            EnsureInitialized();
            TurnAllLights(false);
            TurnAllHvac(false);

            string[] dimCirculation = { "LIGHT_P1_HALL", "LIGHT_P1_P2_ESCALERA", "LIGHT_P2_CORREDOR" };
            for (int i = 0; i < dimCirculation.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature(dimCirculation[i], 2700f));
                ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity(dimCirculation[i], 0.25f));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(dimCirculation[i]));
            }

            string[] nightBedrooms = { "AC-P2-01", "AC-P2-02", "AC-P2-03" };
            for (int i = 0; i < nightBedrooms.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode(nightBedrooms[i], HvacOperatingMode.Sleep));
                ExecuteDeviceCommand(SmartDeviceCommand.SetFanSpeed(nightBedrooms[i], HvacFanSpeed.Low));
                ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature(nightBedrooms[i], 24.0f));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(nightBedrooms[i]));
            }

            ActiveScenarioName = ScenarioNight;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioAwayMode()
        {
            EnsureInitialized();
            for (int i = 0; i < CircuitSpecs.Length; i++)
            {
                string id = CircuitSpecs[i].deviceId;
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOff(id));
            }
            TurnAllHvac(false);

            ActiveScenarioName = ScenarioAway;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioFamilyGathering()
        {
            EnsureInitialized();
            TurnAllLights(false);
            TurnAllHvac(false);

            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P3_ROOF_GRILL", 2800f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P3_ROOF_GRILL", 1.0f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P3_ROOF_GRILL"));

            string[] accessIds = { "LIGHT_P1_ACCESO", "LIGHT_P1_HALL", "LIGHT_P1_SALA", "LIGHT_P1_COMEDOR", "LIGHT_P1_P2_ESCALERA", "LIGHT_P2_CORREDOR" };
            for (int i = 0; i < accessIds.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature(accessIds[i], 3000f));
                ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity(accessIds[i], 0.85f));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(accessIds[i]));
            }

            ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode("AC-P1-01", HvacOperatingMode.Cooling));
            ExecuteDeviceCommand(SmartDeviceCommand.SetFanSpeed("AC-P1-01", HvacFanSpeed.High));
            ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature("AC-P1-01", 21.5f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("AC-P1-01"));

            ActiveScenarioName = ScenarioFamilyGathering;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioResidentialComfort()
        {
            EnsureInitialized();
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_SALA"));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P2_MASTER"));

            TurnAllHvac(false);
            string[] occupiedHvac = { "AC-P1-01", "AC-P2-01", "AC-P2-02", "AC-P2-03" };
            float[] targets = { 22.0f, 22.0f, 23.0f, 23.0f };
            for (int i = 0; i < occupiedHvac.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode(occupiedHvac[i], HvacOperatingMode.Cooling));
                ExecuteDeviceCommand(SmartDeviceCommand.SetFanSpeed(occupiedHvac[i], HvacFanSpeed.Auto));
                ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature(occupiedHvac[i], targets[i]));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(occupiedHvac[i]));
            }

            ActiveScenarioName = ScenarioResidentialComfort;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioNightRest()
        {
            EnsureInitialized();
            TurnAllLights(false);
            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P2_CORREDOR", 0.20f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P2_CORREDOR"));

            TurnAllHvac(false);
            string[] bedroomHvac = { "AC-P1-02", "AC-P2-01", "AC-P2-02", "AC-P2-03" };
            float[] sleepTargets = { 24.0f, 23.5f, 24.0f, 24.0f };
            for (int i = 0; i < bedroomHvac.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode(bedroomHvac[i], HvacOperatingMode.Sleep));
                ExecuteDeviceCommand(SmartDeviceCommand.SetFanSpeed(bedroomHvac[i], HvacFanSpeed.Low));
                ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature(bedroomHvac[i], sleepTargets[i]));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(bedroomHvac[i]));
            }

            ActiveScenarioName = ScenarioNightRest;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioEnergySaving()
        {
            EnsureInitialized();
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOff("AC-P1-02"));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOff("AC-P2-02"));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOff("AC-P2-03"));

            string[] ecoHvac = { "AC-P1-01", "AC-P2-01" };
            for (int i = 0; i < ecoHvac.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode(ecoHvac[i], HvacOperatingMode.Auto));
                ExecuteDeviceCommand(SmartDeviceCommand.SetFanSpeed(ecoHvac[i], HvacFanSpeed.Low));
                ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature(ecoHvac[i], 25.5f));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(ecoHvac[i]));
            }

            ActiveScenarioName = ScenarioEnergySaving;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public bool SavePersistentState(string customPath = null)
        {
            EnsureInitialized();
            return persistence.SaveState(deviceRegistry, simulationClock, ActiveScenarioName, customPath);
        }

        public bool LoadPersistentState(string customPath = null)
        {
            EnsureInitialized();
            bool ok = persistence.LoadState(deviceRegistry, simulationClock, out string restoredScenario, customPath);
            if (ok)
            {
                ActiveScenarioName = restoredScenario;
                for (int i = 0; i < hvacDevices.Count; i++)
                {
                    SmartHvacDevice hvac = hvacDevices[i];
                    thermalSimulator.SetRoomAmbientTemperature(hvac.RoomName, hvac.AmbientTemperatureCelsius);
                }
                energyConsumer.RecalculateTotalPower();
            }
            return ok;
        }

        public static void WriteDeviceCatalogJson(string outputPath)
        {
            SmartDeviceCatalogDocument doc = new SmartDeviceCatalogDocument
            {
                totalCircuits = CircuitSpecs.Length,
                totalHvacSystems = HvacSpecs.Length,
                totalSecurityGates = 1,
                totalRegisteredSmartDevices = CircuitSpecs.Length + HvacSpecs.Length,
                totalCatalogElements = CircuitSpecs.Length + HvacSpecs.Length + 1
            };
            float sumLightW = 0f;
            for (int i = 0; i < CircuitSpecs.Length; i++)
            {
                SmartCircuitSpec s = CircuitSpecs[i];
                sumLightW += s.nominalWatts;
                doc.devices.Add(new SmartDeviceCatalogEntry
                {
                    deviceId = s.deviceId,
                    displayName = s.displayName,
                    deviceType = SmartDeviceType.Lighting.ToString(),
                    floorLevel = s.floorLevel,
                    roomName = s.roomName,
                    nominalPowerWatts = s.nominalWatts,
                    isDimmable = s.isDimmable,
                    luminaireObject = s.luminaireObjectName,
                    switchObject = s.switchObjectName,
                    supportedCommands = new[]
                    {
                        SmartDeviceCommand.CmdTurnOn,
                        SmartDeviceCommand.CmdTurnOff,
                        SmartDeviceCommand.CmdToggle,
                        SmartDeviceCommand.CmdSetIntensity,
                        SmartDeviceCommand.CmdSetColorTemp,
                        SmartDeviceCommand.CmdSetAvailability
                    }
                });
            }

            float sumHvacW = 0f;
            float sumBtu = 0f;
            for (int i = 0; i < HvacSpecs.Length; i++)
            {
                SmartHvacSpec h = HvacSpecs[i];
                sumHvacW += h.nominalWatts;
                sumBtu += h.capacityBtuPerHour;
                doc.devices.Add(new SmartDeviceCatalogEntry
                {
                    deviceId = h.deviceId,
                    displayName = h.displayName,
                    deviceType = SmartDeviceType.ClimateControl.ToString(),
                    floorLevel = h.floorLevel,
                    roomName = h.roomName,
                    nominalPowerWatts = h.nominalWatts,
                    thermalCapacityBtuPerHour = h.capacityBtuPerHour,
                    isDimmable = true,
                    evaporatorObject = h.evaporatorObjectName,
                    condenserObject = h.condenserObjectName,
                    controllerObject = h.controllerObjectName,
                    supportedCommands = new[]
                    {
                        SmartDeviceCommand.CmdTurnOn,
                        SmartDeviceCommand.CmdTurnOff,
                        SmartDeviceCommand.CmdToggle,
                        SmartDeviceCommand.CmdSetTargetTemp,
                        SmartDeviceCommand.CmdSetHvacMode,
                        SmartDeviceCommand.CmdSetFanSpeed,
                        SmartDeviceCommand.CmdSetAvailability
                    }
                });
            }

            doc.devices.Add(new SmartDeviceCatalogEntry
            {
                deviceId = "GATE_P1_FRONT_SECURITY",
                registeredSmartDevice = false,
                interactionComponent = "InteractiveDoor (E / Toggle; independent of SmartDeviceRegistry)",
                displayName = "Reja Frontal de Seguridad P1",
                deviceType = SmartDeviceType.SecurityLock.ToString(),
                floorLevel = 1,
                roomName = "Acceso Peatonal",
                nominalPowerWatts = 0.0f,
                isDimmable = false,
                switchObject = "Fach_Porton_Peatonal_Puerta1",
                supportedCommands = new[]
                {
                    "InteractiveDoor.SetOpen",
                    "InteractiveDoor.Toggle"
                }
            });

            doc.totalNominalLightingWatts = Mathf.Round(sumLightW * 100f) / 100f;
            doc.totalNominalHvacWatts = Mathf.Round(sumHvacW * 100f) / 100f;
            doc.totalThermalCapacityBtuPerHour = sumBtu;
            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }
            File.WriteAllText(outputPath, JsonUtility.ToJson(doc, true));
        }

        private void HandleDeviceEvent(SmartDeviceEvent evt)
        {
            if (evt != null && simulationClock != null)
            {
                evt.simulationHour = simulationClock.CurrentHour;
            }
            OnSmartEventDispatched?.Invoke(evt);
            for (int i = 0; i < externalAdapters.Count; i++)
            {
                externalAdapters[i]?.PublishEvent(evt);
            }
        }
    }
}
