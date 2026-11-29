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

        public void ResetPerformanceSamples()
        {
            frameTimesMs.Clear();
            totalFrames = 0;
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

            SmartHomeController shc = SmartHomeController.Instance != null ? SmartHomeController.Instance : Object.FindAnyObjectByType<SmartHomeController>();

            if (player.LastHoveredHvacControl != null)
            {
                SmartHvacDevice hvac = shc != null ? shc.GetHvacById(player.LastHoveredHvacControl.TargetHvacDeviceId) : null;
                if (hvac != null)
                {
                    string st = hvac.IsOn ? ("ENCENDIDO " + hvac.OperatingMode) : "APAGADO";
                    return $"[E] Climatizacion: {hvac.DisplayName} ({st} | Obj: {hvac.TargetTemperatureCelsius:F1} C | Amb: {hvac.AmbientTemperatureCelsius:F1} C | {hvac.InstantPowerWatts:F0} W)";
                }
                return "[E] Control HVAC: " + player.LastHoveredHvacControl.ControllerId;
            }

            if (player.LastHoveredSwitch != null)
            {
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
                if (player.LastHoveredDoor.IsFrontSecurityGate)
                {
                    return player.LastHoveredDoor.IsOpen
                        ? "[E] Cerrar Reja Frontal de Seguridad (GATE_P1_FRONT_SECURITY)"
                        : "[E] Abrir Reja Frontal de Seguridad (GATE_P1_FRONT_SECURITY)";
                }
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
                ? shc.Energy.TotalInstantPowerWatts.ToString("F0") + " W (" + shc.Energy.ActiveDeviceCount + " disp. activos)"
                : "0 W";
            string scenarioStr = shc != null ? shc.ActiveScenarioName : "Manual";

            float roomTempC = 29.0f;
            float outTempC = 31.2f;
            if (shc != null && shc.ThermalSimulator != null)
            {
                outTempC = shc.ThermalSimulator.CurrentOutdoorTemperatureCelsius;
                RoomThermalState rState = shc.ThermalSimulator.GetRoomThermalState(player.CurrentZoneName);
                if (rState != null)
                {
                    roomTempC = rState.AmbientTemperatureCelsius;
                }
                else
                {
                    roomTempC = outTempC;
                }
            }

            string info = "HOME PROJECT — Domotica y Climatizacion 8.4.3\n" +
                          "Modo: " + mode + " | " + inspectionLabel + "\n" +
                          "Ubicacion: " + player.CurrentZoneName + " (Y=" + player.CurrentElevationY.ToString("F2") + " m)\n" +
                          "Clima: Amb " + roomTempC.ToString("F1") + " C | Ext " + outTempC.ToString("F1") + " C (Soledad)\n" +
                          "Reloj Solar: " + clockStr + " | Escenario: " + scenarioStr + "\n" +
                          "Demanda Electrica Total: " + powerStr + "\n" +
                          "Rendimiento: " + CurrentFps.ToString("F0") + " FPS (" + CurrentFrameTimeMs.ToString("F1") + " ms)";

            GUI.Box(new Rect(14, 14, 420, 152), info, boxStyle);

            if (inspection != null && !string.IsNullOrEmpty(inspection.LastBlockedReason))
            {
                GUI.Box(new Rect(14, 172, 460, 28), inspection.LastBlockedReason, boxStyle);
            }

            string hoverPrompt = GetActiveHoverPrompt();
            if (!string.IsNullOrEmpty(hoverPrompt))
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 240, Screen.height * 0.5f + 24, 480, 28), hoverPrompt, boxStyle);
            }

            if (shc != null && (shc.ShowControlPanel || player.IsPaused))
            {
                DrawSmartHomePanel(shc, boxStyle);
            }

            string controls = "WASD: Caminar | E: Puerta/Reja/Interruptor/HVAC | H: Panel Domotico | M: Modo | V: Orbital | R: Inicio | Esc: Pausa";
            GUI.Box(new Rect(14, Screen.height - 42, 830, 28), controls, boxStyle);
        }

        private static void DrawSmartHomePanel(SmartHomeController shc, GUIStyle boxStyle)
        {
            float px = Screen.width - 354f;
            float py = 14f;
            GUI.Box(new Rect(px, py, 340f, 445f), "PANEL DOMOTICO — Hito 8.4.3 (Luz + HVAC)", boxStyle);

            GUI.Label(new Rect(px + 12f, py + 28f, 310f, 20f), "Ciclo Solar (Soledad, Atlantico):");
            if (GUI.Button(new Rect(px + 12f, py + 48f, 74f, 24f), "06:00")) shc.Clock.SetPresetDawn();
            if (GUI.Button(new Rect(px + 92f, py + 48f, 74f, 24f), "12:00")) shc.Clock.SetPresetNoon();
            if (GUI.Button(new Rect(px + 172f, py + 48f, 74f, 24f), "18:00")) shc.Clock.SetPresetDusk();
            if (GUI.Button(new Rect(px + 252f, py + 48f, 74f, 24f), "22:00")) shc.Clock.SetPresetNight();

            GUI.Label(new Rect(px + 12f, py + 78f, 310f, 20f), "Escenarios Domoticos e Inteligencia Termica:");
            if (GUI.Button(new Rect(px + 12f, py + 100f, 154f, 24f), "Llegada a casa")) shc.ActivateScenarioArrival();
            if (GUI.Button(new Rect(px + 172f, py + 100f, 154f, 24f), "Modo noche")) shc.ActivateScenarioNightMode();
            if (GUI.Button(new Rect(px + 12f, py + 128f, 154f, 24f), "Modo ausencia")) shc.ActivateScenarioAwayMode();
            if (GUI.Button(new Rect(px + 172f, py + 128f, 154f, 24f), "Reunion familiar")) shc.ActivateScenarioFamilyGathering();
            if (GUI.Button(new Rect(px + 12f, py + 156f, 154f, 24f), "Confort residencial")) shc.ActivateScenarioResidentialComfort();
            if (GUI.Button(new Rect(px + 172f, py + 156f, 154f, 24f), "Descanso nocturno")) shc.ActivateScenarioNightRest();
            if (GUI.Button(new Rect(px + 12f, py + 184f, 314f, 24f), "Ahorro energetico (Eco Inverter)")) shc.ActivateScenarioEnergySaving();

            GUI.Label(new Rect(px + 12f, py + 214f, 310f, 20f), "Sistemas Mini Split Inverter (5 Zonas):");
            IReadOnlyList<SmartHvacDevice> hvacs = shc.HvacDevices;
            for (int i = 0; i < hvacs.Count; i++)
            {
                SmartHvacDevice h = hvacs[i];
                if (h == null) continue;
                float ry = py + 236f + i * 28f;
                string label = $"{h.DeviceId}: {(h.IsOn ? h.OperatingMode.ToString() : "OFF")} | {h.TargetTemperatureCelsius:0.0}C (Amb {h.AmbientTemperatureCelsius:0.0}C) | {h.InstantPowerWatts:0}W";
                if (GUI.Button(new Rect(px + 12f, ry, 254f, 24f), label))
                {
                    shc.ExecuteDeviceCommand(SmartDeviceCommand.Toggle(h.DeviceId));
                }
                if (GUI.Button(new Rect(px + 270f, ry, 26f, 24f), "-"))
                {
                    shc.ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature(h.DeviceId, h.TargetTemperatureCelsius - 0.5f));
                }
                if (GUI.Button(new Rect(px + 298f, ry, 28f, 24f), "+"))
                {
                    shc.ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature(h.DeviceId, h.TargetTemperatureCelsius + 0.5f));
                }
            }

            if (GUI.Button(new Rect(px + 12f, py + 382f, 154f, 24f), "HVAC Encender 5")) shc.TurnAllHvac(true);
            if (GUI.Button(new Rect(px + 172f, py + 382f, 154f, 24f), "HVAC Apagar 5")) shc.TurnAllHvac(false);
            if (GUI.Button(new Rect(px + 12f, py + 410f, 154f, 24f), "Guardar Estado")) shc.SavePersistentState();
            if (GUI.Button(new Rect(px + 172f, py + 410f, 154f, 24f), "Cargar Estado")) shc.LoadPersistentState();
        }
    }
}
