using System;
using System.Collections.Generic;
using HomeProject.Interaction;
using UnityEngine;

namespace HomeProject.SmartHome
{
    public class RoomThermalSimulator : MonoBehaviour
    {
        [SerializeField] private float baseNocturnalOutdoorTempC = 25.6f;
        [SerializeField] private float peakAfternoonOutdoorTempC = 33.8f;
        [SerializeField] private float thermalTimeAcceleration = 18.0f;

        private readonly Dictionary<string, RoomThermalState> roomsById = new Dictionary<string, RoomThermalState>(StringComparer.OrdinalIgnoreCase);
        private readonly List<RoomThermalState> allRooms = new List<RoomThermalState>();
        private SimulationClock clock;
        private SmartHomeController controller;
        private InteractiveDoor[] sceneDoors;
        private bool initialized;

        public IReadOnlyList<RoomThermalState> AllRooms => allRooms;
        public float CurrentOutdoorTemperatureCelsius { get; private set; } = 31.2f;

        private void Awake()
        {
            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            if (initialized && allRooms.Count >= 5)
            {
                return;
            }

            clock = GetComponent<SimulationClock>();
            if (clock == null)
            {
                clock = FindAnyObjectByType<SimulationClock>();
            }
            controller = GetComponent<SmartHomeController>();
            if (controller == null)
            {
                controller = FindAnyObjectByType<SmartHomeController>();
            }
            sceneDoors = FindObjectsByType<InteractiveDoor>(FindObjectsInactive.Include);

            roomsById.Clear();
            allRooms.Clear();

            float hour = clock != null ? clock.CurrentHour : 12.0f;
            float irr = clock != null ? clock.SolarIrradianceFactor : 0.85f;
            CurrentOutdoorTemperatureCelsius = ComputeOutdoorTemperature(hour, irr);

            RegisterRoom("Sala", 1, 56.0f, 0.72f, 29.4f, 68f);
            RegisterRoom("Habitacion de Huespedes", 1, 34.0f, 0.58f, 28.8f, 66f);
            RegisterRoom("Habitacion Principal", 2, 42.0f, 0.85f, 30.2f, 70f);
            RegisterRoom("Habitacion Hija 1", 2, 31.0f, 0.78f, 29.8f, 69f);
            RegisterRoom("Habitacion Hija 2", 2, 31.0f, 0.82f, 30.0f, 69f);
            RegisterRoom("Cocina", 1, 28.0f, 0.55f, 29.6f, 67f);
            RegisterRoom("Comedor", 1, 30.0f, 0.60f, 29.3f, 67f);
            RegisterRoom("Corredor Superior", 2, 26.0f, 0.65f, 29.7f, 68f);

            initialized = true;
        }

        private void RegisterRoom(string roomName, int floor, float volumeM3, float solarFactor, float initialTempC, float initialHumidity)
        {
            RoomThermalState state = new RoomThermalState
            {
                RoomName = roomName,
                FloorLevel = floor,
                ApproximateVolumeM3 = volumeM3,
                SolarExposureFactor = solarFactor,
                AmbientTemperatureCelsius = initialTempC,
                OutdoorTemperatureCelsius = CurrentOutdoorTemperatureCelsius,
                RelativeHumidityPercent = initialHumidity,
                OpenDoorsCount = 0,
                InternalHeatGainWatts = 85f,
                ActiveCoolingOutputBtuPerHour = 0f,
                NetThermalFluxWatts = 0f
            };
            roomsById[roomName] = state;
            allRooms.Add(state);
        }

        public float ComputeOutdoorTemperature(float simulatedHour, float solarIrradiance)
        {
            float shiftedPhase = ((simulatedHour - 14.5f) / 24.0f) * Mathf.PI * 2.0f;
            float diurnalWave = (Mathf.Cos(shiftedPhase) + 1.0f) * 0.5f;
            float rawTemp = Mathf.Lerp(baseNocturnalOutdoorTempC, peakAfternoonOutdoorTempC, diurnalWave * 0.75f + solarIrradiance * 0.25f);
            return Mathf.Round(rawTemp * 100f) / 100f;
        }

        private void Update()
        {
            StepThermalSimulation(Time.deltaTime);
        }

        public void StepThermalSimulation(float deltaTimeSeconds)
        {
            EnsureInitialized();
            if (deltaTimeSeconds <= 0.0001f)
            {
                return;
            }

            float hour = clock != null ? clock.CurrentHour : 12.0f;
            float irr = clock != null ? clock.SolarIrradianceFactor : 0.8f;
            CurrentOutdoorTemperatureCelsius = ComputeOutdoorTemperature(hour, irr);

            IReadOnlyList<SmartHvacDevice> hvacDevices = controller != null ? controller.HvacDevices : null;

            for (int i = 0; i < allRooms.Count; i++)
            {
                RoomThermalState room = allRooms[i];
                room.OutdoorTemperatureCelsius = CurrentOutdoorTemperatureCelsius;
                room.OpenDoorsCount = CountOpenDoorsForRoom(room.RoomName);

                float lightingWatts = GetRoomLightingWatts(room.RoomName);
                float baseInternalGain = room.RoomName == "Sala" ? 140f : 90f;
                room.InternalHeatGainWatts = baseInternalGain + lightingWatts;

                float coolingBtu = 0f;
                SmartHvacDevice roomHvac = FindHvacForRoom(hvacDevices, room.RoomName);
                if (roomHvac != null)
                {
                    roomHvac.RefreshThermalTelemetry(room.AmbientTemperatureCelsius, CurrentOutdoorTemperatureCelsius, deltaTimeSeconds);
                    coolingBtu = roomHvac.CurrentCoolingOutputBtuPerHour;
                }
                room.ActiveCoolingOutputBtuPerHour = coolingBtu;

                float coolingThermalWatts = coolingBtu * HvacEnergyModel.BtuPerHourToThermalWatts;
                float envelopeConductanceWK = 14.5f + room.ApproximateVolumeM3 * 0.32f;
                float doorLeakageConductanceWK = room.OpenDoorsCount * 28.0f;
                float outdoorExchangeWatts = (CurrentOutdoorTemperatureCelsius - room.AmbientTemperatureCelsius) * (envelopeConductanceWK + doorLeakageConductanceWK);
                float solarGainWatts = irr * room.SolarExposureFactor * (160f + room.FloorLevel * 55f);

                float netHeatWatts = outdoorExchangeWatts + solarGainWatts + room.InternalHeatGainWatts - coolingThermalWatts;
                room.NetThermalFluxWatts = Mathf.Round(netHeatWatts * 10f) / 10f;

                float effectiveAirHeatCapacityJK = Mathf.Max(18000f, room.ApproximateVolumeM3 * 1210f);
                float dTemp = (netHeatWatts * deltaTimeSeconds * thermalTimeAcceleration) / effectiveAirHeatCapacityJK;
                room.AmbientTemperatureCelsius = Mathf.Clamp(room.AmbientTemperatureCelsius + dTemp, 15.5f, 36.5f);

                if (roomHvac != null && roomHvac.IsOn && roomHvac.IsAvailable)
                {
                    float humidityDrop = roomHvac.OperatingMode == HvacOperatingMode.Dry ? 1.8f : 0.7f;
                    room.RelativeHumidityPercent = Mathf.MoveTowards(room.RelativeHumidityPercent, 48f, humidityDrop * deltaTimeSeconds);
                }
                else
                {
                    room.RelativeHumidityPercent = Mathf.MoveTowards(room.RelativeHumidityPercent, 70f, 0.35f * deltaTimeSeconds);
                }

                if (roomHvac != null)
                {
                    roomHvac.RefreshThermalTelemetry(room.AmbientTemperatureCelsius, CurrentOutdoorTemperatureCelsius, 0f);
                }
            }
        }

        public RoomThermalState GetRoomThermalState(string roomName)
        {
            EnsureInitialized();
            if (!string.IsNullOrEmpty(roomName) && roomsById.TryGetValue(roomName, out RoomThermalState state))
            {
                return state;
            }
            return null;
        }

        public void SetRoomAmbientTemperature(string roomName, float ambientTempCelsius)
        {
            EnsureInitialized();
            if (!string.IsNullOrEmpty(roomName) && roomsById.TryGetValue(roomName, out RoomThermalState state))
            {
                state.AmbientTemperatureCelsius = Mathf.Clamp(ambientTempCelsius, 15.5f, 36.5f);
                if (controller != null)
                {
                    SmartHvacDevice hvac = FindHvacForRoom(controller.HvacDevices, roomName);
                    if (hvac != null)
                    {
                        hvac.RefreshThermalTelemetry(state.AmbientTemperatureCelsius, CurrentOutdoorTemperatureCelsius, 0f);
                    }
                }
            }
        }

        private SmartHvacDevice FindHvacForRoom(IReadOnlyList<SmartHvacDevice> list, string roomName)
        {
            if (list == null)
            {
                return null;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && string.Equals(list[i].RoomName, roomName, StringComparison.OrdinalIgnoreCase))
                {
                    return list[i];
                }
            }
            return null;
        }

        private float GetRoomLightingWatts(string roomName)
        {
            if (controller == null || controller.RoomRegistry == null)
            {
                return 0f;
            }
            IReadOnlyList<ISmartDevice> devs = controller.RoomRegistry.GetByRoom(roomName);
            float watts = 0f;
            for (int i = 0; i < devs.Count; i++)
            {
                if (devs[i] != null && devs[i].DeviceType == SmartDeviceType.Lighting)
                {
                    watts += devs[i].InstantPowerWatts;
                }
            }
            return watts;
        }

        private int CountOpenDoorsForRoom(string roomName)
        {
            if (sceneDoors == null || sceneDoors.Length == 0)
            {
                return 0;
            }
            int openCount = 0;
            for (int i = 0; i < sceneDoors.Length; i++)
            {
                InteractiveDoor d = sceneDoors[i];
                if (d == null || !d.IsOpen)
                {
                    continue;
                }
                string dn = d.gameObject.name;
                if (roomName == "Sala" && (dn.Contains("Sala") || dn.Contains("Porton_Peatonal")))
                {
                    openCount++;
                }
                else if (roomName == "Habitacion de Huespedes" && dn.Contains("Huesped_Norte_Cocina_Puerta1"))
                {
                    openCount++;
                }
                else if (roomName == "Habitacion Principal" && (dn.Contains("Banda_Sur_Puerta1") || dn.Contains("Master_Este")))
                {
                    openCount++;
                }
                else if (roomName == "Habitacion Hija 1" && dn.Contains("Banda_Norte_Puerta1"))
                {
                    openCount++;
                }
                else if (roomName == "Habitacion Hija 2" && dn.Contains("Banda_Norte_Puerta3"))
                {
                    openCount++;
                }
            }
            return openCount;
        }
    }
}
