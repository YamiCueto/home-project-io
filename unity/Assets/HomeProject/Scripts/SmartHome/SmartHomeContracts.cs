using System;
using System.Collections.Generic;

namespace HomeProject.SmartHome
{
    public enum SmartDeviceType
    {
        Lighting = 0,
        WallSwitch = 1,
        ClimateControl = 2,
        SecurityLock = 3,
        SecurityCamera = 4,
        SolarGenerator = 5,
        BatteryStorage = 6,
        HybridInverter = 7,
        Sensor = 8
    }

    [Serializable]
    public class SmartDeviceState
    {
        public string deviceId;
        public bool isOn;
        public bool isOnline = true;
        public float intensity = 1.0f;
        public float colorTemperatureKelvin = 3000f;
        public float instantPowerWatts;
        public float targetTemperatureCelsius = 22.0f;
        public float ambientTemperatureCelsius = 28.5f;
        public string operatingMode = "Cooling";
        public string fanSpeed = "Auto";
        public float cumulativeEnergyWh;
        public float cumulativeEnergyKwh;
        public bool evaporatorActive;
        public bool condenserActive;
    }

    [Serializable]
    public class SmartDeviceCommand
    {
        public const string CmdTurnOn = "TURN_ON";
        public const string CmdTurnOff = "TURN_OFF";
        public const string CmdToggle = "TOGGLE";
        public const string CmdSetIntensity = "SET_INTENSITY";
        public const string CmdSetColorTemp = "SET_COLOR_TEMP";
        public const string CmdSetAvailability = "SET_AVAILABILITY";
        public const string CmdSetTargetTemp = "SET_TARGET_TEMP";
        public const string CmdSetHvacMode = "SET_HVAC_MODE";
        public const string CmdSetFanSpeed = "SET_FAN_SPEED";

        public string deviceId;
        public string commandName;
        public float numericValue;
        public bool boolValue;
        public string textValue;

        public static SmartDeviceCommand TurnOn(string id)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdTurnOn, boolValue = true, numericValue = 1f };
        }

        public static SmartDeviceCommand TurnOff(string id)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdTurnOff, boolValue = false, numericValue = 0f };
        }

        public static SmartDeviceCommand Toggle(string id)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdToggle };
        }

        public static SmartDeviceCommand SetIntensity(string id, float intensity)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdSetIntensity, numericValue = intensity };
        }

        public static SmartDeviceCommand SetColorTemperature(string id, float kelvin)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdSetColorTemp, numericValue = kelvin };
        }

        public static SmartDeviceCommand SetAvailability(string id, bool available)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdSetAvailability, boolValue = available };
        }

        public static SmartDeviceCommand SetTargetTemperature(string id, float celsius)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdSetTargetTemp, numericValue = celsius };
        }

        public static SmartDeviceCommand SetHvacMode(string id, HvacOperatingMode mode)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdSetHvacMode, numericValue = (float)mode, textValue = mode.ToString() };
        }

        public static SmartDeviceCommand SetFanSpeed(string id, HvacFanSpeed speed)
        {
            return new SmartDeviceCommand { deviceId = id, commandName = CmdSetFanSpeed, numericValue = (float)speed, textValue = speed.ToString() };
        }
    }

    [Serializable]
    public class SmartDeviceEvent
    {
        public string deviceId;
        public string displayName;
        public string roomName;
        public int floorLevel;
        public string eventType;
        public float simulationHour;
        public SmartDeviceState stateSnapshot;
    }

    public interface ISmartDevice
    {
        string DeviceId { get; }
        string DisplayName { get; }
        SmartDeviceType DeviceType { get; }
        int FloorLevel { get; }
        string RoomName { get; }
        bool IsAvailable { get; }
        bool IsOn { get; }
        float NominalPowerWatts { get; }
        float InstantPowerWatts { get; }
        IReadOnlyList<string> SupportedCommands { get; }
        SmartDeviceState GetStateSnapshot();
        void ApplyStateSnapshot(SmartDeviceState snapshot);
        bool ExecuteCommand(SmartDeviceCommand command);
        event Action<SmartDeviceEvent> OnDeviceStateChanged;
    }

    public interface ISmartHomeExternalAdapter
    {
        string AdapterName { get; }
        void PublishEvent(SmartDeviceEvent deviceEvent);
    }
}
