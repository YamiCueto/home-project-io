using System;
using System.Collections.Generic;
using UnityEngine;

namespace HomeProject.SmartHome
{
    public class SmartLuminaireDevice : MonoBehaviour, ISmartDevice
    {
        private static readonly string[] Commands =
        {
            SmartDeviceCommand.CmdTurnOn,
            SmartDeviceCommand.CmdTurnOff,
            SmartDeviceCommand.CmdToggle,
            SmartDeviceCommand.CmdSetIntensity,
            SmartDeviceCommand.CmdSetColorTemp,
            SmartDeviceCommand.CmdSetAvailability
        };

        [SerializeField] private string deviceId;
        [SerializeField] private string displayName;
        [SerializeField] private int floorLevel = 1;
        [SerializeField] private string roomName;
        [SerializeField] private float nominalPowerWatts = 18f;
        [SerializeField] private float lightRange = 4.2f;
        [SerializeField] private float maxLuxIntensity = 3.2f;
        [SerializeField] private bool isDimmable = true;
        [SerializeField] private bool isAvailable = true;
        [SerializeField] private bool isOn;
        [SerializeField] private float intensity = 1.0f;
        [SerializeField] private float colorTemperatureKelvin = 3000f;

        private Light pointLight;
        private readonly List<Renderer> emissiveRenderers = new List<Renderer>();
        private MaterialPropertyBlock propBlock;

        public string DeviceId => deviceId;
        public string DisplayName => displayName;
        public SmartDeviceType DeviceType => SmartDeviceType.Lighting;
        public int FloorLevel => floorLevel;
        public string RoomName => roomName;
        public bool IsAvailable => isAvailable;
        public bool IsOn => isOn;
        public bool IsDimmable => isDimmable;
        public float Intensity => intensity;
        public float ColorTemperatureKelvin => colorTemperatureKelvin;
        public float NominalPowerWatts => nominalPowerWatts;
        public float InstantPowerWatts => (isAvailable && isOn) ? Mathf.Round(nominalPowerWatts * Mathf.Clamp(intensity, 0.05f, 1.0f) * 100f) / 100f : 0f;
        public IReadOnlyList<string> SupportedCommands => Commands;
        public Light PointLight => pointLight;

        public event Action<SmartDeviceEvent> OnDeviceStateChanged;

        public void Configure(
            string id,
            string title,
            int floor,
            string room,
            float watts,
            float range,
            float maxLightIntensity,
            float defaultKelvin,
            bool dimmable,
            Vector3 lightOffset)
        {
            deviceId = id;
            displayName = title;
            floorLevel = floor;
            roomName = room;
            nominalPowerWatts = watts;
            lightRange = range;
            maxLuxIntensity = maxLightIntensity;
            colorTemperatureKelvin = Mathf.Clamp(defaultKelvin, 2200f, 6500f);
            isDimmable = dimmable;
            isAvailable = true;

            EnsureLightSource(lightOffset);
            CollectEmissiveRenderers();
            ApplyVisualState();
        }

        public void AddLinkedRenderer(Renderer rend)
        {
            if (rend != null && !emissiveRenderers.Contains(rend))
            {
                emissiveRenderers.Add(rend);
                ApplyVisualState();
            }
        }

        private void Awake()
        {
            EnsureLightSource(new Vector3(0f, -0.08f, 0f));
            CollectEmissiveRenderers();
            ApplyVisualState();
        }

        private void EnsureLightSource(Vector3 offset)
        {
            string lightChildName = "URP_SmartLight_" + gameObject.name;
            Transform oldChild = transform.Find("URP_SmartLight");
            if (oldChild != null)
            {
                DestroyImmediate(oldChild.gameObject);
            }
            Transform child = transform.Find(lightChildName);
            if (child == null)
            {
                GameObject lgo = new GameObject(lightChildName);
                lgo.transform.SetParent(transform, false);
                child = lgo.transform;
            }
            child.localPosition = offset;
            pointLight = child.GetComponent<Light>();
            if (pointLight == null)
            {
                pointLight = child.gameObject.AddComponent<Light>();
            }
            pointLight.type = LightType.Point;
            pointLight.range = lightRange;
            pointLight.shadows = LightShadows.Soft;
            pointLight.shadowStrength = 0.75f;
            pointLight.shadowBias = 0.03f;
            pointLight.shadowNormalBias = 0.4f;
        }

        private void CollectEmissiveRenderers()
        {
            Renderer own = GetComponent<Renderer>();
            if (own != null && !emissiveRenderers.Contains(own))
            {
                emissiveRenderers.Add(own);
            }
            Collider col = GetComponent<Collider>();
            if (col != null && !(col is MeshCollider mc && !mc.convex))
            {
                col.isTrigger = true;
            }
            else if (col is MeshCollider concave)
            {
                concave.enabled = false;
            }
        }

        public SmartDeviceState GetStateSnapshot()
        {
            return new SmartDeviceState
            {
                deviceId = deviceId,
                isOn = isOn,
                isOnline = isAvailable,
                intensity = intensity,
                colorTemperatureKelvin = colorTemperatureKelvin,
                instantPowerWatts = InstantPowerWatts
            };
        }

        public void ApplyStateSnapshot(SmartDeviceState snapshot)
        {
            if (snapshot == null)
            {
                return;
            }
            isAvailable = snapshot.isOnline;
            isOn = snapshot.isOn && isAvailable;
            intensity = isDimmable ? Mathf.Clamp(snapshot.intensity, 0.05f, 1.0f) : 1.0f;
            colorTemperatureKelvin = Mathf.Clamp(snapshot.colorTemperatureKelvin, 2200f, 6500f);
            ApplyVisualState();
            EmitEvent("STATE_RESTORED");
        }

        public bool ExecuteCommand(SmartDeviceCommand command)
        {
            if (command == null)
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
                ApplyVisualState();
                EmitEvent(command.commandName);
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
                    if (intensity <= 0.05f)
                    {
                        intensity = 1.0f;
                    }
                    break;
                case SmartDeviceCommand.CmdTurnOff:
                    isOn = false;
                    break;
                case SmartDeviceCommand.CmdToggle:
                    isOn = !isOn;
                    if (isOn && intensity <= 0.05f)
                    {
                        intensity = 1.0f;
                    }
                    break;
                case SmartDeviceCommand.CmdSetIntensity:
                    intensity = isDimmable ? Mathf.Clamp(command.numericValue, 0.05f, 1.0f) : 1.0f;
                    isOn = command.numericValue > 0.01f;
                    break;
                case SmartDeviceCommand.CmdSetColorTemp:
                    colorTemperatureKelvin = Mathf.Clamp(command.numericValue, 2200f, 6500f);
                    break;
                default:
                    return false;
            }

            ApplyVisualState();
            EmitEvent(command.commandName);
            return true;
        }

        private void ApplyVisualState()
        {
            Color lightColor = KelvinToColor(colorTemperatureKelvin);
            if (pointLight == null)
            {
                EnsureLightSource(new Vector3(0f, -0.08f, 0f));
            }
            if (pointLight != null)
            {
                pointLight.enabled = isAvailable && isOn;
                pointLight.color = lightColor;
                pointLight.range = lightRange;
                pointLight.intensity = (isAvailable && isOn) ? maxLuxIntensity * intensity : 0f;
            }

            if (propBlock == null)
            {
                propBlock = new MaterialPropertyBlock();
            }

            Color baseCol = (isAvailable && isOn)
                ? Color.Lerp(new Color(0.85f, 0.85f, 0.85f), lightColor, 0.65f)
                : new Color(0.32f, 0.34f, 0.36f, 1f);
            Color emissionCol = (isAvailable && isOn)
                ? lightColor * (1.8f * intensity)
                : Color.black;

            for (int i = 0; i < emissiveRenderers.Count; i++)
            {
                Renderer r = emissiveRenderers[i];
                if (r == null)
                {
                    continue;
                }
                if (r.sharedMaterial != null)
                {
                    r.sharedMaterial.EnableKeyword("_EMISSION");
                }
                r.GetPropertyBlock(propBlock);
                propBlock.SetColor("_BaseColor", baseCol);
                propBlock.SetColor("_EmissionColor", emissionCol);
                r.SetPropertyBlock(propBlock);
            }
        }

        private void EmitEvent(string evtType)
        {
            OnDeviceStateChanged?.Invoke(new SmartDeviceEvent
            {
                deviceId = deviceId,
                displayName = displayName,
                roomName = roomName,
                floorLevel = floorLevel,
                eventType = evtType,
                simulationHour = 12f,
                stateSnapshot = GetStateSnapshot()
            });
        }

        public static Color KelvinToColor(float kelvin)
        {
            float t = Mathf.Clamp01((kelvin - 2200f) / (6500f - 2200f));
            Color warm = new Color(1.00f, 0.78f, 0.52f);
            Color neutral = new Color(1.00f, 0.95f, 0.86f);
            Color cool = new Color(0.84f, 0.92f, 1.00f);
            return t < 0.5f
                ? Color.Lerp(warm, neutral, t * 2f)
                : Color.Lerp(neutral, cool, (t - 0.5f) * 2f);
        }
    }
}
