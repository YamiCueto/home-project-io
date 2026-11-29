using System;
using UnityEngine;

namespace HomeProject.SmartHome
{
    public enum HvacOperatingMode
    {
        Cooling = 0,
        FanOnly = 1,
        Dry = 2,
        Auto = 3,
        Sleep = 4
    }

    public enum HvacFanSpeed
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Auto = 3
    }

    [Serializable]
    public class RoomThermalState
    {
        public string RoomName;
        public int FloorLevel;
        public float ApproximateVolumeM3;
        public float SolarExposureFactor;
        public float AmbientTemperatureCelsius;
        public float OutdoorTemperatureCelsius;
        public float RelativeHumidityPercent;
        public int OpenDoorsCount;
        public float InternalHeatGainWatts;
        public float ActiveCoolingOutputBtuPerHour;
        public float NetThermalFluxWatts;
    }

    public static class HvacEnergyModel
    {
        public const float MinTargetTemperatureCelsius = 16.0f;
        public const float MaxTargetTemperatureCelsius = 30.0f;
        public const float BtuPerHourToThermalWatts = 0.29307107f;
        public const float NominalEerBtuPerWattHour = 11.8f;

        public static float ClampTargetTemperature(float tempCelsius)
        {
            return Mathf.Clamp(tempCelsius, MinTargetTemperatureCelsius, MaxTargetTemperatureCelsius);
        }

        public static float CalculateInverterModulationFactor(
            bool isOn,
            bool isAvailable,
            HvacOperatingMode mode,
            float ambientTempC,
            float targetTempC)
        {
            if (!isOn || !isAvailable)
            {
                return 0f;
            }

            if (mode == HvacOperatingMode.FanOnly)
            {
                return 0f;
            }

            if (mode == HvacOperatingMode.Dry)
            {
                float dryDelta = Mathf.Max(0f, ambientTempC - (targetTempC - 0.5f));
                return Mathf.Clamp(0.28f + dryDelta * 0.12f, 0.22f, 0.55f);
            }

            float effectiveTarget = mode == HvacOperatingMode.Sleep ? Mathf.Min(MaxTargetTemperatureCelsius, targetTempC + 1.0f) : targetTempC;
            float delta = ambientTempC - effectiveTarget;

            if (delta <= -0.6f)
            {
                return 0.0f;
            }

            if (delta <= 0.2f)
            {
                return mode == HvacOperatingMode.Sleep ? 0.16f : 0.20f;
            }

            float fullLoadDelta = 4.2f;
            float maxModulation = mode == HvacOperatingMode.Sleep ? 0.72f : 1.00f;
            float factor = Mathf.Lerp(0.22f, maxModulation, Mathf.Clamp01(delta / fullLoadDelta));
            return Mathf.Clamp(factor, 0.16f, maxModulation);
        }

        public static float CalculateEffectiveCoolingBtuPerHour(
            float nominalCapacityBtuPerHour,
            bool isOn,
            bool isAvailable,
            HvacOperatingMode mode,
            HvacFanSpeed fanSpeed,
            float ambientTempC,
            float targetTempC)
        {
            float modulation = CalculateInverterModulationFactor(isOn, isAvailable, mode, ambientTempC, targetTempC);
            if (modulation <= 0.001f)
            {
                return 0f;
            }

            float fanMultiplier = GetFanAirflowMultiplier(fanSpeed, modulation);
            return nominalCapacityBtuPerHour * modulation * fanMultiplier;
        }

        public static float CalculateElectricalPowerWatts(
            float nominalCapacityBtuPerHour,
            bool isOn,
            bool isAvailable,
            HvacOperatingMode mode,
            HvacFanSpeed fanSpeed,
            float ambientTempC,
            float targetTempC,
            float outdoorTempC)
        {
            if (!isOn || !isAvailable)
            {
                return 0f;
            }

            float fanWatts = GetIndoorFanPowerWatts(nominalCapacityBtuPerHour, fanSpeed, 0.5f);
            if (mode == HvacOperatingMode.FanOnly)
            {
                return Mathf.Round(fanWatts * 10f) / 10f;
            }

            float modulation = CalculateInverterModulationFactor(isOn, isAvailable, mode, ambientTempC, targetTempC);
            fanWatts = GetIndoorFanPowerWatts(nominalCapacityBtuPerHour, fanSpeed, modulation);
            if (modulation <= 0.001f)
            {
                return Mathf.Round(fanWatts * 10f) / 10f;
            }

            float nominalCompressorWatts = nominalCapacityBtuPerHour / NominalEerBtuPerWattHour;
            float partLoadEfficiencyGain = Mathf.Lerp(0.84f, 1.04f, modulation);
            float outdoorPenalty = 1.0f + Mathf.Max(0f, outdoorTempC - 30.0f) * 0.018f;
            float compressorAndCondenserWatts = nominalCompressorWatts * modulation * partLoadEfficiencyGain * outdoorPenalty;
            float totalWatts = fanWatts + compressorAndCondenserWatts;
            return Mathf.Round(totalWatts * 10f) / 10f;
        }

        public static float GetIndoorFanPowerWatts(float nominalCapacityBtuPerHour, HvacFanSpeed fanSpeed, float modulation)
        {
            float baseFan = nominalCapacityBtuPerHour >= 16000f ? 34f : 24f;
            switch (fanSpeed)
            {
                case HvacFanSpeed.Low:
                    return baseFan * 0.72f;
                case HvacFanSpeed.Medium:
                    return baseFan * 1.00f;
                case HvacFanSpeed.High:
                    return baseFan * 1.32f;
                default:
                    return baseFan * Mathf.Lerp(0.75f, 1.28f, Mathf.Clamp01(modulation));
            }
        }

        public static float GetFanAirflowMultiplier(HvacFanSpeed fanSpeed, float modulation)
        {
            switch (fanSpeed)
            {
                case HvacFanSpeed.Low:
                    return 0.85f;
                case HvacFanSpeed.Medium:
                    return 0.96f;
                case HvacFanSpeed.High:
                    return 1.06f;
                default:
                    return Mathf.Lerp(0.88f, 1.05f, Mathf.Clamp01(modulation));
            }
        }
    }
}
