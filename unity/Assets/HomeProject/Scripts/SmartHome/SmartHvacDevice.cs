using System;
using System.Collections.Generic;
using UnityEngine;

namespace HomeProject.SmartHome
{
    public class SmartHvacDevice : MonoBehaviour, ISmartDevice
    {
        private static readonly string[] Commands =
        {
            SmartDeviceCommand.CmdTurnOn,
            SmartDeviceCommand.CmdTurnOff,
            SmartDeviceCommand.CmdToggle,
            SmartDeviceCommand.CmdSetTargetTemp,
            SmartDeviceCommand.CmdSetHvacMode,
            SmartDeviceCommand.CmdSetFanSpeed,
            SmartDeviceCommand.CmdSetAvailability
        };

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private string deviceId = "AC-P1-01";
        [SerializeField] private string displayName = "Mini Split Sala y Hall";
        [SerializeField] private int floorLevel = 1;
        [SerializeField] private string roomName = "Sala";
        [SerializeField] private float nominalCapacityBtuPerHour = 18000f;
        [SerializeField] private float nominalPowerWatts = 1525f;
        [SerializeField] private bool isAvailable = true;
        [SerializeField] private bool isOn;
        [SerializeField] private float targetTemperatureCelsius = 22.0f;
        [SerializeField] private float ambientTemperatureCelsius = 29.4f;
        [SerializeField] private float outdoorTemperatureCelsius = 31.2f;
        [SerializeField] private HvacOperatingMode operatingMode = HvacOperatingMode.Cooling;
        [SerializeField] private HvacFanSpeed fanSpeed = HvacFanSpeed.Auto;
        [SerializeField] private bool enableSubtleAudio = true;

        private Transform evaporatorFlapTransform;
        private Quaternion flapClosedRotation;
        private Transform condenserFanTransform;
        private Renderer evaporatorLedRenderer;
        private Renderer condenserLedRenderer;
        private TextMesh digitalDisplayText;
        private AudioSource subtleHumAudio;
        private MaterialPropertyBlock ledPropertyBlock;
        private float currentFlapAngle;
        private float flapSwingPhase;

        public string DeviceId => deviceId;
        public string DisplayName => displayName;
        public SmartDeviceType DeviceType => SmartDeviceType.ClimateControl;
        public int FloorLevel => floorLevel;
        public string RoomName => roomName;
        public bool IsAvailable => isAvailable;
        public bool IsOn => isOn;
        public float NominalCapacityBtuPerHour => nominalCapacityBtuPerHour;
        public float NominalPowerWatts => nominalPowerWatts;
        public float InstantPowerWatts { get; private set; }
        public float CumulativeEnergyWh { get; private set; }
        public float CumulativeEnergyKwh => CumulativeEnergyWh * 0.001f;
        public float TargetTemperatureCelsius => targetTemperatureCelsius;
        public float AmbientTemperatureCelsius => ambientTemperatureCelsius;
        public HvacOperatingMode OperatingMode => operatingMode;
        public HvacFanSpeed FanSpeed => fanSpeed;
        public bool IsEvaporatorActive { get; private set; }
        public bool IsCondenserActive { get; private set; }
        public float CurrentInverterModulation { get; private set; }
        public float CurrentCoolingOutputBtuPerHour { get; private set; }
        public float CurrentFlapAngleDegrees => currentFlapAngle;
        public float CurrentCondenserFanRpm { get; private set; }
        public IReadOnlyList<string> SupportedCommands => Commands;

        public event Action<SmartDeviceEvent> OnDeviceStateChanged;

        public void Configure(
            string id,
            string label,
            int floor,
            string room,
            float btuPerHour,
            float initialAmbientTempC,
            float defaultTargetTempC,
            string evaporatorObjectName,
            string condenserObjectName)
        {
            deviceId = id;
            displayName = label;
            floorLevel = floor;
            roomName = room;
            nominalCapacityBtuPerHour = btuPerHour;
            nominalPowerWatts = Mathf.Round((btuPerHour / HvacEnergyModel.NominalEerBtuPerWattHour) * 10f) / 10f;
            ambientTemperatureCelsius = initialAmbientTempC;
            targetTemperatureCelsius = HvacEnergyModel.ClampTargetTemperature(defaultTargetTempC);
            isAvailable = true;

            BindVisualElements(evaporatorObjectName, condenserObjectName);
            RecalculateOperatingTelemetry(0f);
            UpdateVisualsAndDisplay(0f);
        }

        private void BindVisualElements(string evapName, string condName)
        {
            GameObject flapGo = GameObject.Find(evapName + "_Aleta");
            if (flapGo != null)
            {
                evaporatorFlapTransform = flapGo.transform;
                flapClosedRotation = evaporatorFlapTransform.localRotation;
            }

            GameObject evapLedGo = GameObject.Find(evapName + "_LED");
            if (evapLedGo != null)
            {
                evaporatorLedRenderer = evapLedGo.GetComponent<Renderer>();
            }

            GameObject condFanGo = GameObject.Find(condName + "_Ventilador");
            if (condFanGo != null)
            {
                condenserFanTransform = condFanGo.transform;
            }

            GameObject condLedGo = GameObject.Find(condName + "_LED");
            if (condLedGo != null)
            {
                condenserLedRenderer = condLedGo.GetComponent<Renderer>();
            }

            GameObject dispGo = GameObject.Find(evapName + "_Display");
            Transform dispTarget = dispGo != null ? dispGo.transform : transform;
            SmartHomeController shc = SmartHomeController.Instance != null ? SmartHomeController.Instance : FindAnyObjectByType<SmartHomeController>();
            Transform uiRoot = shc != null ? shc.transform : dispTarget;
            Transform existingText = uiRoot.Find("URP_HvacDigitalText_" + deviceId);
            if (existingText == null)
            {
                GameObject textGo = new GameObject("URP_HvacDigitalText_" + deviceId);
                textGo.transform.SetParent(uiRoot, false);
                textGo.transform.position = dispTarget.position + dispTarget.TransformVector(new Vector3(0.012f, 0f, 0f));
                textGo.transform.rotation = dispTarget.rotation * Quaternion.Euler(0f, 90f, 0f);
                textGo.transform.localScale = new Vector3(0.0045f, 0.0045f, 0.0045f);
                digitalDisplayText = textGo.AddComponent<TextMesh>();
                digitalDisplayText.anchor = TextAnchor.MiddleCenter;
                digitalDisplayText.alignment = TextAlignment.Center;
                digitalDisplayText.fontSize = 36;
                digitalDisplayText.characterSize = 0.25f;
            }
            else
            {
                digitalDisplayText = existingText.GetComponent<TextMesh>();
            }

            if (enableSubtleAudio)
            {
                subtleHumAudio = GetComponent<AudioSource>();
                if (subtleHumAudio == null)
                {
                    subtleHumAudio = gameObject.AddComponent<AudioSource>();
                }
                subtleHumAudio.playOnAwake = false;
                subtleHumAudio.loop = true;
                subtleHumAudio.spatialBlend = 1.0f;
                subtleHumAudio.minDistance = 0.6f;
                subtleHumAudio.maxDistance = 4.5f;
                subtleHumAudio.volume = 0.035f;
            }
        }

        private void Update()
        {
            UpdateVisualsAndDisplay(Time.deltaTime);
        }

        public void RefreshThermalTelemetry(float currentRoomAmbientC, float currentOutdoorC, float deltaTimeSeconds)
        {
            ambientTemperatureCelsius = Mathf.Round(currentRoomAmbientC * 100f) / 100f;
            outdoorTemperatureCelsius = Mathf.Round(currentOutdoorC * 100f) / 100f;
            RecalculateOperatingTelemetry(deltaTimeSeconds);
        }

        private void RecalculateOperatingTelemetry(float deltaTimeSeconds)
        {
            if (!isOn || !isAvailable)
            {
                IsEvaporatorActive = false;
                IsCondenserActive = false;
                CurrentInverterModulation = 0f;
                CurrentCoolingOutputBtuPerHour = 0f;
                InstantPowerWatts = 0f;
                CurrentCondenserFanRpm = 0f;
                return;
            }

            IsEvaporatorActive = true;
            CurrentInverterModulation = HvacEnergyModel.CalculateInverterModulationFactor(
                isOn,
                isAvailable,
                operatingMode,
                ambientTemperatureCelsius,
                targetTemperatureCelsius);

            IsCondenserActive = operatingMode != HvacOperatingMode.FanOnly && CurrentInverterModulation > 0.01f;

            CurrentCoolingOutputBtuPerHour = HvacEnergyModel.CalculateEffectiveCoolingBtuPerHour(
                nominalCapacityBtuPerHour,
                isOn,
                isAvailable,
                operatingMode,
                fanSpeed,
                ambientTemperatureCelsius,
                targetTemperatureCelsius);

            InstantPowerWatts = HvacEnergyModel.CalculateElectricalPowerWatts(
                nominalCapacityBtuPerHour,
                isOn,
                isAvailable,
                operatingMode,
                fanSpeed,
                ambientTemperatureCelsius,
                targetTemperatureCelsius,
                outdoorTemperatureCelsius);

            CurrentCondenserFanRpm = IsCondenserActive ? Mathf.Lerp(320f, 860f, CurrentInverterModulation) : 0f;

            if (deltaTimeSeconds > 0f && InstantPowerWatts > 0f)
            {
                CumulativeEnergyWh += InstantPowerWatts * (deltaTimeSeconds / 3600f);
            }
        }

        public void AccrueSimulatedEnergyHours(float simulatedHours)
        {
            if (simulatedHours > 0f && InstantPowerWatts > 0f)
            {
                CumulativeEnergyWh += InstantPowerWatts * simulatedHours;
            }
        }

        private void UpdateVisualsAndDisplay(float dt)
        {
            float targetFlap = 0f;
            if (IsEvaporatorActive)
            {
                flapSwingPhase += dt * 1.4f;
                targetFlap = 42f + Mathf.Sin(flapSwingPhase) * 14f;
            }
            currentFlapAngle = Mathf.MoveTowards(currentFlapAngle, targetFlap, dt * 65f);
            if (evaporatorFlapTransform != null)
            {
                evaporatorFlapTransform.localRotation = flapClosedRotation * Quaternion.Euler(0f, currentFlapAngle, 0f);
            }

            if (condenserFanTransform != null && IsCondenserActive && dt > 0f)
            {
                float degPerSec = (CurrentCondenserFanRpm / 60f) * 360f;
                condenserFanTransform.Rotate(Vector3.forward, degPerSec * dt, Space.Self);
            }

            Color ledColor = GetModeLedColor();
            ApplyLedColor(evaporatorLedRenderer, IsEvaporatorActive, ledColor);
            ApplyLedColor(condenserLedRenderer, IsCondenserActive, ledColor);

            if (digitalDisplayText != null)
            {
                if (!isAvailable)
                {
                    digitalDisplayText.text = "ERR";
                    digitalDisplayText.color = new Color(1f, 0.25f, 0.25f);
                }
                else if (!isOn)
                {
                    digitalDisplayText.text = $"OFF | {ambientTemperatureCelsius:0.0}C";
                    digitalDisplayText.color = new Color(0.45f, 0.52f, 0.58f);
                }
                else
                {
                    digitalDisplayText.text = $"{targetTemperatureCelsius:0.0}C | {ambientTemperatureCelsius:0.0}C";
                    digitalDisplayText.color = ledColor;
                }
            }
        }

        private Color GetModeLedColor()
        {
            if (!isOn || !isAvailable)
            {
                return Color.black;
            }
            switch (operatingMode)
            {
                case HvacOperatingMode.Cooling:
                    return new Color(0.05f, 0.85f, 1.0f, 1.0f);
                case HvacOperatingMode.FanOnly:
                    return new Color(0.95f, 0.78f, 0.20f, 1.0f);
                case HvacOperatingMode.Dry:
                    return new Color(1.0f, 0.55f, 0.15f, 1.0f);
                case HvacOperatingMode.Auto:
                    return new Color(0.20f, 0.95f, 0.45f, 1.0f);
                case HvacOperatingMode.Sleep:
                    return new Color(0.55f, 0.45f, 1.0f, 1.0f);
                default:
                    return new Color(0.05f, 0.85f, 1.0f, 1.0f);
            }
        }

        private void ApplyLedColor(Renderer targetRenderer, bool active, Color color)
        {
            if (targetRenderer == null)
            {
                return;
            }
            if (ledPropertyBlock == null)
            {
                ledPropertyBlock = new MaterialPropertyBlock();
            }
            targetRenderer.GetPropertyBlock(ledPropertyBlock);
            if (active)
            {
                ledPropertyBlock.SetColor(BaseColorId, color);
                ledPropertyBlock.SetColor(EmissionColorId, color * 2.4f);
            }
            else
            {
                ledPropertyBlock.SetColor(BaseColorId, new Color(0.12f, 0.14f, 0.16f, 1.0f));
                ledPropertyBlock.SetColor(EmissionColorId, Color.black);
            }
            targetRenderer.SetPropertyBlock(ledPropertyBlock);
        }

        public bool ExecuteCommand(SmartDeviceCommand command)
        {
            if (command == null || string.IsNullOrEmpty(command.commandName))
            {
                return false;
            }

            if (command.commandName == SmartDeviceCommand.CmdSetAvailability)
            {
                isAvailable = command.boolValue;
                if (!isAvailable)
                {
                    isOn = false;
                }
                RecalculateOperatingTelemetry(0f);
                UpdateVisualsAndDisplay(0f);
                EmitEvent("AVAILABILITY_CHANGED");
                return true;
            }

            if (!isAvailable)
            {
                return false;
            }

            switch (command.commandName)
            {
                case SmartDeviceCommand.CmdTurnOn:
                    isOn = true;
                    break;
                case SmartDeviceCommand.CmdTurnOff:
                    isOn = false;
                    break;
                case SmartDeviceCommand.CmdToggle:
                    isOn = !isOn;
                    break;
                case SmartDeviceCommand.CmdSetTargetTemp:
                    targetTemperatureCelsius = HvacEnergyModel.ClampTargetTemperature(command.numericValue);
                    break;
                case SmartDeviceCommand.CmdSetHvacMode:
                    if (!string.IsNullOrEmpty(command.textValue) && Enum.TryParse(command.textValue, true, out HvacOperatingMode parsedMode))
                    {
                        operatingMode = parsedMode;
                    }
                    else
                    {
                        int modeIdx = Mathf.Clamp(Mathf.RoundToInt(command.numericValue), 0, 4);
                        operatingMode = (HvacOperatingMode)modeIdx;
                    }
                    break;
                case SmartDeviceCommand.CmdSetFanSpeed:
                    if (!string.IsNullOrEmpty(command.textValue) && Enum.TryParse(command.textValue, true, out HvacFanSpeed parsedFan))
                    {
                        fanSpeed = parsedFan;
                    }
                    else
                    {
                        int fanIdx = Mathf.Clamp(Mathf.RoundToInt(command.numericValue), 0, 3);
                        fanSpeed = (HvacFanSpeed)fanIdx;
                    }
                    break;
                default:
                    return false;
            }

            RecalculateOperatingTelemetry(0f);
            UpdateVisualsAndDisplay(0f);
            EmitEvent(command.commandName);
            return true;
        }

        public SmartDeviceState GetStateSnapshot()
        {
            return new SmartDeviceState
            {
                deviceId = deviceId,
                isOn = isOn,
                isOnline = isAvailable,
                intensity = CurrentInverterModulation,
                colorTemperatureKelvin = 0f,
                instantPowerWatts = InstantPowerWatts,
                targetTemperatureCelsius = targetTemperatureCelsius,
                ambientTemperatureCelsius = ambientTemperatureCelsius,
                operatingMode = operatingMode.ToString(),
                fanSpeed = fanSpeed.ToString(),
                cumulativeEnergyWh = Mathf.Round(CumulativeEnergyWh * 100f) / 100f,
                cumulativeEnergyKwh = Mathf.Round(CumulativeEnergyKwh * 10000f) / 10000f,
                evaporatorActive = IsEvaporatorActive,
                condenserActive = IsCondenserActive
            };
        }

        public void ApplyStateSnapshot(SmartDeviceState snapshot)
        {
            if (snapshot == null)
            {
                return;
            }
            isAvailable = snapshot.isOnline;
            isOn = isAvailable && snapshot.isOn;
            if (snapshot.targetTemperatureCelsius >= 10f)
            {
                targetTemperatureCelsius = HvacEnergyModel.ClampTargetTemperature(snapshot.targetTemperatureCelsius);
            }
            if (snapshot.ambientTemperatureCelsius >= 10f)
            {
                ambientTemperatureCelsius = snapshot.ambientTemperatureCelsius;
            }
            if (!string.IsNullOrEmpty(snapshot.operatingMode) && Enum.TryParse(snapshot.operatingMode, true, out HvacOperatingMode mode))
            {
                operatingMode = mode;
            }
            if (!string.IsNullOrEmpty(snapshot.fanSpeed) && Enum.TryParse(snapshot.fanSpeed, true, out HvacFanSpeed speed))
            {
                fanSpeed = speed;
            }
            CumulativeEnergyWh = Mathf.Max(0f, snapshot.cumulativeEnergyWh);
            RecalculateOperatingTelemetry(0f);
            UpdateVisualsAndDisplay(0f);
            EmitEvent("STATE_RESTORED");
        }

        private void EmitEvent(string eventType)
        {
            OnDeviceStateChanged?.Invoke(new SmartDeviceEvent
            {
                deviceId = deviceId,
                displayName = displayName,
                roomName = roomName,
                floorLevel = floorLevel,
                eventType = eventType,
                simulationHour = 12f,
                stateSnapshot = GetStateSnapshot()
            });
        }
    }
}
