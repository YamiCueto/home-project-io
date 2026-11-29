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
    public class SmartDeviceCatalogEntry
    {
        public string deviceId;
        public string displayName;
        public string deviceType;
        public int floorLevel;
        public string roomName;
        public float nominalPowerWatts;
        public bool isDimmable;
        public string luminaireObject;
        public string switchObject;
        public string[] supportedCommands;
    }

    [Serializable]
    public class SmartDeviceCatalogDocument
    {
        public string project = "HOME PROJECT";
        public string milestone = "Hito 8.4.1 / 8.4.2";
        public int totalCircuits;
        public float totalNominalLightingWatts;
        public List<SmartDeviceCatalogEntry> devices = new List<SmartDeviceCatalogEntry>();
    }

    public class SmartHomeController : MonoBehaviour
    {
        public const string ScenarioArrival = "Llegada a casa";
        public const string ScenarioNight = "Modo noche";
        public const string ScenarioAway = "Modo ausencia";
        public const string ScenarioFamilyGathering = "Reunion familiar";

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

        private SmartDeviceRegistry deviceRegistry;
        private RoomDeviceRegistry roomRegistry;
        private EnergyConsumer energyConsumer;
        private SmartHomePersistence persistence;
        private SimulationClock simulationClock;
        private readonly List<ISmartHomeExternalAdapter> externalAdapters = new List<ISmartHomeExternalAdapter>();
        private readonly List<SmartLightSwitch> switches = new List<SmartLightSwitch>();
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
        public IReadOnlyList<SmartLightSwitch> Switches
        {
            get { EnsureInitialized(); return switches; }
        }
        public string ActiveScenarioName { get; private set; } = "Manual";
        public bool ShowControlPanel { get; set; }

        public event Action<SmartDeviceEvent> OnSmartEventDispatched;
        public event Action<string> OnScenarioActivated;

        public static IReadOnlyList<SmartCircuitSpec> GetCircuitSpecifications()
        {
            return CircuitSpecs;
        }

        private void Awake()
        {
            Instance = this;
            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            if (initialized && deviceRegistry != null && deviceRegistry.Count > 0)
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
            BuildAndRegisterLightingCircuits();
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

        public void ActivateScenarioArrival()
        {
            EnsureInitialized();
            TurnAllLights(false);
            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_ACCESO", 1.0f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P1_ACCESO", 3000f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_ACCESO"));

            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_HALL", 1.0f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P1_HALL", 3000f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_HALL"));

            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_SALA", 0.90f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P1_SALA", 3000f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_SALA"));

            ActiveScenarioName = ScenarioArrival;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioNightMode()
        {
            EnsureInitialized();
            TurnAllLights(false);

            string[] dimCirculation = { "LIGHT_P1_HALL", "LIGHT_P1_P2_ESCALERA", "LIGHT_P2_CORREDOR" };
            for (int i = 0; i < dimCirculation.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature(dimCirculation[i], 2700f));
                ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity(dimCirculation[i], 0.25f));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(dimCirculation[i]));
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

            ActiveScenarioName = ScenarioAway;
            energyConsumer.RecalculateTotalPower();
            OnScenarioActivated?.Invoke(ActiveScenarioName);
        }

        public void ActivateScenarioFamilyGathering()
        {
            EnsureInitialized();
            TurnAllLights(false);

            ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P3_ROOF_GRILL", 2800f));
            ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P3_ROOF_GRILL", 1.0f));
            ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P3_ROOF_GRILL"));

            string[] accessIds = { "LIGHT_P1_ACCESO", "LIGHT_P1_HALL", "LIGHT_P1_P2_ESCALERA", "LIGHT_P2_CORREDOR" };
            for (int i = 0; i < accessIds.Length; i++)
            {
                ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature(accessIds[i], 3000f));
                ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity(accessIds[i], 0.85f));
                ExecuteDeviceCommand(SmartDeviceCommand.TurnOn(accessIds[i]));
            }

            ActiveScenarioName = ScenarioFamilyGathering;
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
                energyConsumer.RecalculateTotalPower();
            }
            return ok;
        }

        public static void WriteDeviceCatalogJson(string outputPath)
        {
            SmartDeviceCatalogDocument doc = new SmartDeviceCatalogDocument
            {
                totalCircuits = CircuitSpecs.Length
            };
            float sumW = 0f;
            for (int i = 0; i < CircuitSpecs.Length; i++)
            {
                SmartCircuitSpec s = CircuitSpecs[i];
                sumW += s.nominalWatts;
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
            doc.totalNominalLightingWatts = Mathf.Round(sumW * 100f) / 100f;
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
