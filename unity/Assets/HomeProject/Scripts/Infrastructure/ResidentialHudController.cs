using System.Collections.Generic;
using HomeProject.Interaction;
using HomeProject.SmartHome;
using UnityEngine;

namespace HomeProject.Infrastructure
{
    public class ResidentialHudController : MonoBehaviour
    {
        private const int WarmupFrames = 60;

        private ResidentialFirstPersonController player;
        private readonly List<float> frameTimesMs = new List<float>();
        private float smoothedDeltaTime = 0.016f;
        private int totalFrames;

        public float CurrentFps => smoothedDeltaTime > 0.0001f ? 1.0f / smoothedDeltaTime : 0f;
        public float CurrentFrameTimeMs => smoothedDeltaTime * 1000f;

        private void Awake()
        {
            player = Object.FindAnyObjectByType<ResidentialFirstPersonController>();
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt <= 0.0001f)
            {
                return;
            }

            smoothedDeltaTime += (dt - smoothedDeltaTime) * 0.1f;
            totalFrames++;
            if (totalFrames > WarmupFrames)
            {
                frameTimesMs.Add(dt * 1000f);
            }
        }

        public void GetPerformanceSummary(out float avgFps, out float avgFrameMs, out float p95FrameMs, out float p99FrameMs, out float onePercentLowFps)
        {
            if (frameTimesMs.Count == 0)
            {
                avgFps = CurrentFps;
                avgFrameMs = CurrentFrameTimeMs;
                p95FrameMs = avgFrameMs;
                p99FrameMs = avgFrameMs;
                onePercentLowFps = avgFps;
                return;
            }

            List<float> sorted = new List<float>(frameTimesMs);
            sorted.Sort();

            float sum = 0f;
            for (int i = 0; i < sorted.Count; i++)
            {
                sum += sorted[i];
            }

            avgFrameMs = sum / sorted.Count;
            avgFps = avgFrameMs > 0.001f ? 1000f / avgFrameMs : 0f;

            int p95Idx = Mathf.Clamp(Mathf.CeilToInt(sorted.Count * 0.95f) - 1, 0, sorted.Count - 1);
            int p99Idx = Mathf.Clamp(Mathf.CeilToInt(sorted.Count * 0.99f) - 1, 0, sorted.Count - 1);
            p95FrameMs = sorted[p95Idx];
            p99FrameMs = sorted[p99Idx];

            int topOnePercentCount = Mathf.Max(1, Mathf.CeilToInt(sorted.Count * 0.01f));
            float slowSum = 0f;
            for (int i = sorted.Count - topOnePercentCount; i < sorted.Count; i++)
            {
                slowSum += sorted[i];
            }
            float slowAvgMs = slowSum / topOnePercentCount;
            onePercentLowFps = slowAvgMs > 0.001f ? 1000f / slowAvgMs : 0f;
        }

        public string GetActiveHoverPrompt()
        {
            if (player == null || player.IsOrbitalMode)
            {
                return string.Empty;
            }

            if (player.LastHoveredSwitch != null)
            {
                SmartHomeController shc = SmartHomeController.Instance != null ? SmartHomeController.Instance : Object.FindAnyObjectByType<SmartHomeController>();
                ISmartDevice dev = shc != null ? shc.DeviceRegistry.GetById(player.LastHoveredSwitch.TargetDeviceId) : null;
                if (dev != null)
                {
                    string st = dev.IsOn ? "ENCENDIDO" : "APAGADO";
                    return "[E] Interruptor: " + dev.DisplayName + " (" + st + " - " + dev.InstantPowerWatts.ToString("F0") + " W)";
                }
                return "[E] Interruptor: " + player.LastHoveredSwitch.SwitchId;
            }

            if (player.LastHoveredDoor != null)
            {
                return player.LastHoveredDoor.IsOpen ? "[E] Cerrar puerta" : "[E] Abrir puerta";
            }

            return string.Empty;
        }

        private void OnGUI()
        {
            if (player == null)
            {
                player = Object.FindAnyObjectByType<ResidentialFirstPersonController>();
                if (player == null) return;
            }

            GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
            boxStyle.alignment = TextAnchor.UpperLeft;
            boxStyle.fontSize = 13;
            boxStyle.padding = new RectOffset(10, 10, 8, 8);

            ArchitecturalInspectionMode inspection = Object.FindAnyObjectByType<ArchitecturalInspectionMode>();
            string inspectionLabel = inspection != null && inspection.CurrentMode == InspectionMode.FullFurnished
                ? "FULL FURNISHED [M]"
                : "ARCHITECTURE ONLY [M]";
            string mode = player.IsOrbitalMode ? "Inspeccion Orbital" : (player.IsPaused ? "Pausado" : "Primera Persona");

            SmartHomeController shc = SmartHomeController.Instance != null ? SmartHomeController.Instance : Object.FindAnyObjectByType<SmartHomeController>();
            string clockStr = shc != null && shc.Clock != null
                ? shc.Clock.GetFormattedTime() + " (" + shc.Clock.GetPeriodLabel() + ")"
                : "12:00 (Mediodia)";
            string powerStr = shc != null && shc.Energy != null
                ? shc.Energy.TotalInstantPowerWatts.ToString("F0") + " W (" + shc.Energy.ActiveDeviceCount + "/19 circuitos)"
                : "0 W";
            string scenarioStr = shc != null ? shc.ActiveScenarioName : "Manual";

            string info = "HOME PROJECT — Nucleo Domotico 8.4\n" +
                          "Modo: " + mode + " | " + inspectionLabel + "\n" +
                          "Ubicacion: " + player.CurrentZoneName + " (Y=" + player.CurrentElevationY.ToString("F2") + " m)\n" +
                          "Reloj Solar: " + clockStr + "\n" +
                          "Escenario: " + scenarioStr + "\n" +
                          "Consumo Iluminacion: " + powerStr + "\n" +
                          "Rendimiento: " + CurrentFps.ToString("F0") + " FPS (" + CurrentFrameTimeMs.ToString("F1") + " ms)";

            GUI.Box(new Rect(14, 14, 390, 148), info, boxStyle);

            if (inspection != null && !string.IsNullOrEmpty(inspection.LastBlockedReason))
            {
                GUI.Box(new Rect(14, 168, 460, 28), inspection.LastBlockedReason, boxStyle);
            }

            string hoverPrompt = GetActiveHoverPrompt();
            if (!string.IsNullOrEmpty(hoverPrompt))
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 170, Screen.height * 0.5f + 24, 340, 28), hoverPrompt, boxStyle);
            }

            if (shc != null && (shc.ShowControlPanel || player.IsPaused))
            {
                DrawSmartHomePanel(shc, boxStyle);
            }

            string controls = "WASD: Caminar | E: Puerta/Interruptor | H: Panel Domotico | M: Modo | V: Orbital | R: Inicio | Esc: Pausa";
            GUI.Box(new Rect(14, Screen.height - 42, 790, 28), controls, boxStyle);
        }

        private static void DrawSmartHomePanel(SmartHomeController shc, GUIStyle boxStyle)
        {
            float px = Screen.width - 334f;
            float py = 14f;
            GUI.Box(new Rect(px, py, 320f, 270f), "PANEL DOMOTICO — Hito 8.4.1 / 8.4.2", boxStyle);

            GUI.Label(new Rect(px + 12f, py + 30f, 290f, 20f), "Ciclo Solar (Soledad, Atlantico):");
            if (GUI.Button(new Rect(px + 12f, py + 52f, 68f, 24f), "06:00")) shc.Clock.SetPresetDawn();
            if (GUI.Button(new Rect(px + 86f, py + 52f, 68f, 24f), "12:00")) shc.Clock.SetPresetNoon();
            if (GUI.Button(new Rect(px + 160f, py + 52f, 68f, 24f), "18:00")) shc.Clock.SetPresetDusk();
            if (GUI.Button(new Rect(px + 234f, py + 52f, 68f, 24f), "22:00")) shc.Clock.SetPresetNight();

            GUI.Label(new Rect(px + 12f, py + 84f, 290f, 20f), "Escenarios Domoticos:");
            if (GUI.Button(new Rect(px + 12f, py + 106f, 142f, 26f), "Llegada a casa")) shc.ActivateScenarioArrival();
            if (GUI.Button(new Rect(px + 160f, py + 106f, 142f, 26f), "Modo noche")) shc.ActivateScenarioNightMode();
            if (GUI.Button(new Rect(px + 12f, py + 138f, 142f, 26f), "Modo ausencia")) shc.ActivateScenarioAwayMode();
            if (GUI.Button(new Rect(px + 160f, py + 138f, 142f, 26f), "Reunion familiar")) shc.ActivateScenarioFamilyGathering();

            GUI.Label(new Rect(px + 12f, py + 172f, 290f, 20f), "Control Global y Persistencia:");
            if (GUI.Button(new Rect(px + 12f, py + 194f, 142f, 24f), "Encender Todo")) shc.TurnAllLights(true);
            if (GUI.Button(new Rect(px + 160f, py + 194f, 142f, 24f), "Apagar Todo")) shc.TurnAllLights(false);
            if (GUI.Button(new Rect(px + 12f, py + 224f, 142f, 24f), "Guardar Estado")) shc.SavePersistentState();
            if (GUI.Button(new Rect(px + 160f, py + 224f, 142f, 24f), "Cargar Estado")) shc.LoadPersistentState();
        }
    }
}
