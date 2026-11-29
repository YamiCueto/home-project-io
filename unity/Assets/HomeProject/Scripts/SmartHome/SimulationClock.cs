using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace HomeProject.SmartHome
{
    public enum DayPeriod
    {
        Night = 0,
        Dawn = 1,
        Day = 2,
        Dusk = 3
    }

    public class SimulationClock : MonoBehaviour
    {
        private const float SoledadLatitudeDeg = 10.92f;

        [SerializeField] private float currentHour = 12.0f;
        [SerializeField] private float simulationMinutesPerRealSecond = 0.0f;
        [SerializeField] private bool isClockRunning;

        private Light sunLight;

        public float CurrentHour => currentHour;
        public float SimulationMinutesPerRealSecond
        {
            get => simulationMinutesPerRealSecond;
            set => simulationMinutesPerRealSecond = Mathf.Clamp(value, 0f, 240f);
        }
        public bool IsClockRunning
        {
            get => isClockRunning;
            set => isClockRunning = value;
        }

        public float SolarElevationDeg { get; private set; }
        public float SolarAzimuthDeg { get; private set; }
        public float SolarIrradianceFactor { get; private set; }
        public DayPeriod CurrentPeriod { get; private set; } = DayPeriod.Day;

        public event Action<float, DayPeriod> OnTimeChanged;

        private void Awake()
        {
            FindSunLight();
            ApplyTimeOfDay(currentHour);
        }

        private void Update()
        {
            if (!isClockRunning || simulationMinutesPerRealSecond <= 0.0001f)
            {
                return;
            }

            float deltaHours = (simulationMinutesPerRealSecond / 60f) * Time.deltaTime;
            SetTimeHours(currentHour + deltaHours);
        }

        public void SetPresetDawn()
        {
            SetTimeHours(6.0f);
        }

        public void SetPresetNoon()
        {
            SetTimeHours(12.0f);
        }

        public void SetPresetDusk()
        {
            SetTimeHours(18.0f);
        }

        public void SetPresetNight()
        {
            SetTimeHours(22.0f);
        }

        public void SetTimeHours(float hour24)
        {
            float normalized = hour24 % 24f;
            if (normalized < 0f)
            {
                normalized += 24f;
            }
            ApplyTimeOfDay(normalized);
        }

        public string GetFormattedTime()
        {
            int hours = Mathf.FloorToInt(currentHour) % 24;
            int minutes = Mathf.FloorToInt((currentHour - Mathf.Floor(currentHour)) * 60f) % 60;
            return hours.ToString("D2") + ":" + minutes.ToString("D2");
        }

        public string GetPeriodLabel()
        {
            switch (CurrentPeriod)
            {
                case DayPeriod.Dawn:
                    return "Amanecer";
                case DayPeriod.Day:
                    return "Mediodia / Dia";
                case DayPeriod.Dusk:
                    return "Atardecer";
                default:
                    return "Noche";
            }
        }

        private void FindSunLight()
        {
            if (sunLight != null)
            {
                return;
            }
            GameObject sunGo = GameObject.Find("Sun_DirectionalLight");
            if (sunGo != null)
            {
                sunLight = sunGo.GetComponent<Light>();
            }
            if (sunLight == null)
            {
                Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
                for (int i = 0; i < lights.Length; i++)
                {
                    if (lights[i] != null && lights[i].type == LightType.Directional)
                    {
                        sunLight = lights[i];
                        break;
                    }
                }
            }
        }

        private void ApplyTimeOfDay(float hour)
        {
            currentHour = hour;
            CurrentPeriod = ClassifyPeriod(hour);

            float hourAngleRad = ((hour - 12f) / 12f) * Mathf.PI;
            float latRad = SoledadLatitudeDeg * Mathf.Deg2Rad;
            float sinElev = Mathf.Cos(latRad) * Mathf.Cos(hourAngleRad);
            SolarElevationDeg = Mathf.Asin(Mathf.Clamp(sinElev, -1f, 1f)) * Mathf.Rad2Deg;
            SolarAzimuthDeg = Mathf.Lerp(90f, 270f, Mathf.Clamp01((hour - 6f) / 12f));
            SolarIrradianceFactor = Mathf.Clamp01(Mathf.Sin(Mathf.Max(0f, SolarElevationDeg) * Mathf.Deg2Rad));

            FindSunLight();

            float dayFactor = EvaluateDayFactor(hour);
            float warmFactor = EvaluateWarmHorizonFactor(hour);

            Color nightSun = new Color(0.14f, 0.20f, 0.34f);
            Color horizonSun = new Color(1.00f, 0.56f, 0.30f);
            Color noonSun = new Color(1.00f, 0.96f, 0.89f);

            Color sunColor = Color.Lerp(nightSun, Color.Lerp(noonSun, horizonSun, warmFactor), Mathf.Clamp01(dayFactor + warmFactor * 0.6f));
            float sunIntensity = Mathf.Lerp(0.04f, 2.40f, dayFactor) + warmFactor * 0.45f;

            if (sunLight != null)
            {
                float pitch = hour >= 5.5f && hour <= 18.5f
                    ? Mathf.Max(6f, SolarElevationDeg)
                    : 22f;
                float yaw = hour >= 5.5f && hour <= 18.5f
                    ? Mathf.Lerp(-82f, 82f, Mathf.Clamp01((hour - 6f) / 12f))
                    : -38f;
                sunLight.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
                sunLight.color = sunColor;
                sunLight.intensity = sunIntensity;
                sunLight.shadowStrength = Mathf.Lerp(0.25f, 0.85f, Mathf.Clamp01(dayFactor + warmFactor * 0.4f));
            }

            Color nightAmbient = new Color(0.06f, 0.08f, 0.13f);
            Color duskAmbient = new Color(0.42f, 0.30f, 0.26f);
            Color dayAmbient = new Color(0.68f, 0.72f, 0.78f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.Lerp(nightAmbient, Color.Lerp(dayAmbient, duskAmbient, warmFactor), Mathf.Clamp01(dayFactor + warmFactor * 0.5f));
            RenderSettings.ambientIntensity = Mathf.Lerp(0.22f, 1.05f, dayFactor);
            RenderSettings.reflectionIntensity = Mathf.Lerp(0.25f, 1.00f, dayFactor);

            OnTimeChanged?.Invoke(currentHour, CurrentPeriod);
        }

        private static DayPeriod ClassifyPeriod(float h)
        {
            if (h >= 5.5f && h < 7.5f)
            {
                return DayPeriod.Dawn;
            }
            if (h >= 7.5f && h < 17.0f)
            {
                return DayPeriod.Day;
            }
            if (h >= 17.0f && h < 19.2f)
            {
                return DayPeriod.Dusk;
            }
            return DayPeriod.Night;
        }

        private static float EvaluateDayFactor(float h)
        {
            if (h <= 5.2f || h >= 18.8f)
            {
                return 0f;
            }
            if (h < 7.2f)
            {
                return Mathf.SmoothStep(0f, 1f, (h - 5.2f) / 2.0f);
            }
            if (h > 16.8f)
            {
                return Mathf.SmoothStep(0f, 1f, (18.8f - h) / 2.0f);
            }
            return 1f;
        }

        private static float EvaluateWarmHorizonFactor(float h)
        {
            float dawnPeak = Mathf.Clamp01(1f - Mathf.Abs(h - 6.1f) / 1.1f);
            float duskPeak = Mathf.Clamp01(1f - Mathf.Abs(h - 17.9f) / 1.1f);
            return Mathf.Max(dawnPeak, duskPeak);
        }
    }
}
