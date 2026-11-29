using System;
using System.Collections;
using System.IO;
using HomeProject.Core;
using HomeProject.Infrastructure;
using HomeProject.Interaction;
using HomeProject.SmartHome;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HomeProject.Tests.PlayMode
{
    [Serializable]
    public class Hito083PerformanceReport
    {
        public string milestone = "Hito 8.3";
        public int screen_width;
        public int screen_height;
        public int warmup_frames = 60;
        public string render_pipeline = "URP 17.6.0 (Forward+, HDR, MSAA 4x, SSAO, Shadows 4096)";
        public float average_fps;
        public float average_frame_time_ms;
        public float p95_frame_time_ms;
        public float p99_frame_time_ms;
        public float one_percent_low_fps;
    }

    public class HomeProjectPlayModeTests
    {
        private IEnumerator LoadMainScene()
        {
            #if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                HomeProjectConstants.ScenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            #else
            SceneManager.LoadScene("HomeProject_Main", LoadSceneMode.Single);
            yield return null;
            #endif
            yield return null;
        }

        private static int CountEnabledCameras()
        {
            Camera[] cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include);
            int count = 0;
            for (int i = 0; i < cams.Length; i++)
            {
                if (cams[i].enabled)
                {
                    count++;
                }
            }
            return count;
        }

        [UnityTest]
        public IEnumerator OrbitalModeSingleActiveCameraRotationAndZoom()
        {
            yield return LoadMainScene();

            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            OrbitalInspectionCamera orbital = UnityEngine.Object.FindAnyObjectByType<OrbitalInspectionCamera>(FindObjectsInactive.Include);
            Assert.IsNotNull(player);
            Assert.IsNotNull(orbital);

            Assert.AreEqual(1, CountEnabledCameras(), "Expected exactly 1 active camera in FPS mode.");
            Assert.IsFalse(orbital.IsActive);

            player.SetOrbitalMode(true);
            yield return null;
            Assert.AreEqual(1, CountEnabledCameras(), "Expected exactly 1 active camera in Orbital mode.");
            Assert.IsTrue(orbital.IsActive);

            Vector3 posBefore = orbital.transform.position;
            float distBefore = orbital.Distance;
            orbital.ApplyOrbitInput(25f, 10f, -3f);
            yield return null;
            Assert.AreNotEqual(posBefore, orbital.transform.position, "Orbital camera did not rotate.");
            Assert.Less(orbital.Distance, distBefore, "Orbital camera did not zoom in.");

            orbital.ApplyOrbitInput(-10f, -5f, 4f);
            yield return null;
            Assert.Greater(orbital.Distance, distBefore - 3f, "Orbital camera did not zoom out.");

            player.SetOrbitalMode(false);
            yield return null;
            Assert.AreEqual(1, CountEnabledCameras(), "Expected exactly 1 active camera after returning to FPS.");
        }

        private static IEnumerator PressSyntheticKey(Key key)
        {
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Keyboard kb = InputSystem.AddDevice<Keyboard>();
            InputSystem.EnableDevice(kb);
            kb.MakeCurrent();
            yield return null;
            yield return null;
            InputState.Change(kb, new KeyboardState());
            yield return null;
            InputState.Change(kb, new KeyboardState(key));
            yield return null;
            yield return null;
            InputState.Change(kb, new KeyboardState());
            yield return null;
            InputSystem.RemoveDevice(kb);
        }

        [UnityTest]
        public IEnumerator InputSystemEKeyOpensDoorAndWindowBlocksPlayer()
        {
            yield return LoadMainScene();

            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            GameObject doorGo = GameObject.Find("P1_M_Sur_Sala_Puerta1");
            Assert.IsNotNull(player);
            Assert.IsNotNull(doorGo);
            InteractiveDoor door = doorGo.GetComponent<InteractiveDoor>();
            door.SetOpen(false, true);

            player.TeleportTo(new Vector3(-1.12f, 0.08f, -1.10f), 180f);
            yield return null;

            yield return PressSyntheticKey(Key.E);

            Assert.IsTrue(door.IsOpen, "Pressing E via InputSystem did not open P1_M_Sur_Sala_Puerta1.");

            GameObject winGlass = GameObject.Find("P2_M_Sur_Win1_Glass");
            Assert.IsNotNull(winGlass, "Window glass P2_M_Sur_Win1_Glass missing.");
            Assert.IsNotNull(winGlass.GetComponent<Collider>(), "Window glass must have a Collider.");
        }

        [UnityTest]
        public IEnumerator ArchitecturalInspectionModeTogglesAndPreventsPlayerOverlap()
        {
            yield return LoadMainScene();

            ArchitecturalInspectionMode inspection = UnityEngine.Object.FindAnyObjectByType<ArchitecturalInspectionMode>();
            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            Assert.IsNotNull(inspection, "ArchitecturalInspectionMode missing in scene.");
            Assert.IsNotNull(player);

            Assert.AreEqual(InspectionMode.ArchitectureOnly, inspection.CurrentMode, "Scene must start in ArchitectureOnly.");
            Assert.AreEqual(0, inspection.ActiveManagedRendererCount, "Non-architectural renderers must be hidden in ArchitectureOnly.");
            Assert.AreEqual(0, inspection.ActiveManagedColliderCount, "Non-architectural colliders must be disabled in ArchitectureOnly.");

            GameObject wall = GameObject.Find("P1_M_Oeste_S0");
            Assert.IsNotNull(wall);
            Assert.IsTrue(wall.GetComponent<Collider>() != null && wall.GetComponent<Collider>().enabled, "Architectural colliders must stay active.");

            GameObject tree = GameObject.Find("Arbol_Tropical_01_LOD0");
            Assert.IsNotNull(tree, "Arbol_Tropical_01_LOD0 missing.");
            Assert.IsTrue(tree.GetComponent<Renderer>().enabled, "Tropical trees must stay visible in ArchitectureOnly.");

            GameObject solar = GameObject.Find("Solar_Panel_01");
            if (solar == null)
            {
                foreach (MeshRenderer mr in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
                {
                    if (mr.gameObject.name.StartsWith("Solar_"))
                    {
                        solar = mr.gameObject;
                        break;
                    }
                }
            }
            Assert.IsNotNull(solar, "Solar panel object missing.");
            Assert.IsTrue(solar.GetComponent<Renderer>().enabled, "Solar panels must stay visible in ArchitectureOnly.");

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_3_3"));
            Directory.CreateDirectory(renderDir);
            player.TeleportTo(new Vector3(-3.20f, 0.08f, -2.15f), 240f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "COMPARATIVA_ARCHITECTURE_ONLY.png"));

            yield return PressSyntheticKey(Key.M);

            Assert.AreEqual(InspectionMode.FullFurnished, inspection.CurrentMode,
                "Pressing M did not switch to FullFurnished. Blocked: " + inspection.LastBlockedReason);
            Assert.Greater(inspection.ActiveManagedRendererCount, 0, "FullFurnished must restore non-architectural renderers.");
            Assert.Greater(inspection.ActiveManagedColliderCount, 0, "FullFurnished must restore non-architectural colliders.");
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "COMPARATIVA_FULL_FURNISHED.png"));

            Assert.IsTrue(inspection.SetMode(InspectionMode.ArchitectureOnly));
            Assert.AreEqual(0, inspection.ActiveManagedRendererCount);
            Assert.AreEqual(0, inspection.ActiveManagedColliderCount);

            player.TeleportTo(new Vector3(-5.88f, 0.08f, -2.25f), 180f);
            yield return null;
            bool switched = inspection.SetMode(InspectionMode.FullFurnished);
            Assert.IsFalse(switched, "Switching to FullFurnished must be blocked when player overlaps vehicle/furniture volume.");
            Assert.AreEqual(InspectionMode.ArchitectureOnly, inspection.CurrentMode);
            Assert.IsFalse(string.IsNullOrEmpty(inspection.LastBlockedReason));
        }

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator ContinuousAutonomousTourVisitsAll18ZonesAndMeasuresPerformance()
        {
            yield return LoadMainScene();

            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            ResidentialHudController hud = UnityEngine.Object.FindAnyObjectByType<ResidentialHudController>();
            Assert.IsNotNull(player);
            Assert.IsNotNull(hud);

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_3_3"));
            Directory.CreateDirectory(renderDir);

            int shotIndex = 1;
            ResidentialNavigationAgent agent = new ResidentialNavigationAgent(player);
            yield return agent.ExecuteContinuousTour(zoneName =>
            {
                string safeName = zoneName.Replace(" / ", "_").Replace(" ", "_");
                string fileName = shotIndex.ToString("D2") + "_ZONA_" + safeName + ".png";
                CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, fileName));
                shotIndex++;
            });

            NavigationTraceReport traceReport = agent.BuildReport();
            string tracePath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_3_3_NAVIGATION_TRACE.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(tracePath));
            string traceJson = JsonUtility.ToJson(traceReport, true);
            File.WriteAllText(tracePath, traceJson);
            string tracePath4 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_3_4_NAVIGATION_TRACE.json"));
            File.WriteAllText(tracePath4, traceJson);
            string tracePath842 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_4_2_NAVIGATION_TRACE.json"));
            File.WriteAllText(tracePath842, traceJson);

            hud.GetPerformanceSummary(out float avgFps, out float avgFrameMs, out float p95Ms, out float p99Ms, out float onePercentLow);
            Hito083PerformanceReport perf = new Hito083PerformanceReport
            {
                screen_width = Screen.width,
                screen_height = Screen.height,
                average_fps = Mathf.Round(avgFps * 10f) / 10f,
                average_frame_time_ms = Mathf.Round(avgFrameMs * 100f) / 100f,
                p95_frame_time_ms = Mathf.Round(p95Ms * 100f) / 100f,
                p99_frame_time_ms = Mathf.Round(p99Ms * 100f) / 100f,
                one_percent_low_fps = Mathf.Round(onePercentLow * 10f) / 10f
            };
            string perfPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_3_3_PERFORMANCE.json"));
            string perfJson = JsonUtility.ToJson(perf, true);
            File.WriteAllText(perfPath, perfJson);
            string perfPath4 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_3_4_PERFORMANCE.json"));
            File.WriteAllText(perfPath4, perfJson);
            string perfPath842 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_4_2_PERFORMANCE.json"));
            File.WriteAllText(perfPath842, perfJson);

            Assert.AreEqual(0, traceReport.teleport_count, "Teleports prohibited during autonomous tour.");
            Assert.IsTrue(traceReport.exterior_entry_passed, "Exterior pedestrian entry failed.");
            Assert.IsTrue(traceReport.exterior_return_passed, "Return to exterior failed.");
            Assert.AreEqual(18, traceReport.zones_visited_count,
                "Unreachable zones: " + string.Join(", ", traceReport.unreachable_zones));
            Assert.IsTrue(traceReport.all_zones_visited, "Not all 18 zones were visited.");
        }

        [UnityTest]
        public IEnumerator RooftopHatchAndFallProtectionWorkCorrectly()
        {
            yield return LoadMainScene();

            RetractableAtticStair attic = UnityEngine.Object.FindAnyObjectByType<RetractableAtticStair>();
            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            Assert.IsNotNull(attic, "RetractableAtticStair missing.");
            Assert.IsNotNull(player);

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_3_3"));
            Directory.CreateDirectory(renderDir);

            Assert.AreEqual(AtticStairState.Closed, attic.CurrentState, "Stair must start Closed.");
            GameObject tramo1 = GameObject.Find("Esc_Techo_Tramo_1");
            Assert.IsNotNull(tramo1, "Esc_Techo_Tramo_1 missing.");
            Assert.IsFalse(tramo1.GetComponent<Renderer>().enabled, "Retractable stair segments must be hidden when Closed.");

            player.TeleportTo(new Vector3(-4.10f, 2.96f, -6.20f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "ESCALERA_RETRACTIL_1_CLOSED.png"));

            attic.SetStateImmediate(AtticStairState.Opening);
            yield return null;
            Assert.AreEqual(AtticStairState.Opening, attic.CurrentState);
            Assert.IsTrue(tramo1.GetComponent<Renderer>().enabled, "Stair segments must become visible while Opening.");
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "ESCALERA_RETRACTIL_2_OPENING.png"));

            attic.SetStateImmediate(AtticStairState.Open);
            yield return null;
            Assert.AreEqual(AtticStairState.Open, attic.CurrentState);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "ESCALERA_RETRACTIL_3_OPEN.png"));

            player.TeleportTo(new Vector3(-5.70f, 4.30f, -6.20f), 270f);
            yield return null;
            bool closedWhileOnStair = attic.Close();
            Assert.IsFalse(closedWhileOnStair, "Closing must be blocked while player is on the stair.");
            Assert.AreEqual(AtticStairState.Open, attic.CurrentState);
            Assert.IsFalse(string.IsNullOrEmpty(attic.LastBlockedReason));

            player.TeleportTo(new Vector3(-4.10f, 2.96f, -6.20f), 270f);
            yield return null;
            attic.SetStateImmediate(AtticStairState.Closing);
            yield return null;
            Assert.AreEqual(AtticStairState.Closing, attic.CurrentState);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "ESCALERA_RETRACTIL_4_CLOSING.png"));

            attic.SetStateImmediate(AtticStairState.Open);
            attic.Close();
            float waitS = Time.unscaledTime;
            while (attic.CurrentState != AtticStairState.Closed && Time.unscaledTime - waitS < 3.0f)
            {
                yield return null;
            }
            Assert.AreEqual(AtticStairState.Closed, attic.CurrentState, "Stair failed to return to Closed.");
            Assert.IsFalse(tramo1.GetComponent<Renderer>().enabled, "Stair segments must hide again when Closed.");

            player.TeleportTo(new Vector3(-4.95f, 2.96f, -6.20f), 270f);
            yield return null;
            yield return PressSyntheticKey(Key.E);
            Assert.IsTrue(attic.CurrentState == AtticStairState.Opening || attic.CurrentState == AtticStairState.Open,
                "Pressing E near the pull cord did not trigger Opening.");

            string[] guardrailNames =
            {
                "Baranda_Cubierta_Oeste",
                "Baranda_Cubierta_Este",
                "Baranda_Cubierta_Sur",
                "Baranda_Cubierta_Norte",
                "Baranda_Escotilla_Oeste"
            };
            for (int i = 0; i < guardrailNames.Length; i++)
            {
                GameObject rail = GameObject.Find(guardrailNames[i]);
                Assert.IsNotNull(rail, "Missing rooftop guardrail: " + guardrailNames[i]);
                Collider col = rail.GetComponent<Collider>();
                Assert.IsNotNull(col, "Missing collider on guardrail: " + guardrailNames[i]);
                Assert.IsTrue(col.enabled, "Collider disabled on guardrail: " + guardrailNames[i]);
            }
        }

        [UnityTest]
        public IEnumerator Hito0834SolarTerrazaAndHvacInspection()
        {
            yield return LoadMainScene();

            ArchitecturalInspectionMode inspection = UnityEngine.Object.FindAnyObjectByType<ArchitecturalInspectionMode>();
            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            Assert.IsNotNull(inspection);
            Assert.IsNotNull(player);
            Assert.AreEqual(InspectionMode.ArchitectureOnly, inspection.CurrentMode);

            string[] archOnlyVisible =
            {
                "Pergola_Columna_0_0", "Solar_Panel_01", "Solar_Panel_14",
                "Pantalla_HVAC_Sur_Lama_0", "Meson_Terraza_Fijo", "Lavaplatos_Terraza_Poceta",
                "HVAC_Outdoor_AC_P1_01", "HVAC_Outdoor_AC_P1_02", "HVAC_Outdoor_AC_P2_01", "HVAC_Outdoor_AC_P2_02", "HVAC_Outdoor_AC_P2_03",
                "HVAC_Indoor_AC_P1_01", "HVAC_Indoor_AC_P1_02", "HVAC_Indoor_AC_P2_01", "HVAC_Indoor_AC_P2_02", "HVAC_Indoor_AC_P2_03",
                "Inst_Inversor_Hibrido", "Inst_Banco_Baterias", "Inst_Tablero_Electrico"
            };
            for (int i = 0; i < archOnlyVisible.Length; i++)
            {
                GameObject go = GameObject.Find(archOnlyVisible[i]);
                Assert.IsNotNull(go, "Missing permanent object: " + archOnlyVisible[i]);
                Renderer r = go.GetComponent<Renderer>();
                Assert.IsNotNull(r, "Missing renderer on: " + archOnlyVisible[i]);
                Assert.IsTrue(r.enabled, "Must stay visible in ArchitectureOnly: " + archOnlyVisible[i]);
            }

            string[] furnHiddenInArch = { "Parrilla_Roof_Grill_Base", "Mesa_Terraza_Comedor_Top", "Sofa_Terraza_Base" };
            for (int i = 0; i < furnHiddenInArch.Length; i++)
            {
                GameObject go = GameObject.Find(furnHiddenInArch[i]);
                Assert.IsNotNull(go, "Missing terrace furniture: " + furnHiddenInArch[i]);
                Assert.IsFalse(go.GetComponent<Renderer>().enabled, "Must be hidden in ArchitectureOnly: " + furnHiddenInArch[i]);
            }

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_3_4"));
            Directory.CreateDirectory(renderDir);

            player.TeleportTo(new Vector3(-4.70f, 5.96f, -2.50f), 315f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_TERRAZA_ARCHITECTURE_ONLY.png"));

            Assert.IsTrue(inspection.SetMode(InspectionMode.FullFurnished));
            for (int i = 0; i < furnHiddenInArch.Length; i++)
            {
                Assert.IsTrue(GameObject.Find(furnHiddenInArch[i]).GetComponent<Renderer>().enabled, "Must be visible in FullFurnished: " + furnHiddenInArch[i]);
            }

            player.TeleportTo(new Vector3(-4.70f, 5.96f, -2.50f), 315f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_ROOF_GRILL_EQUIPPED.png"));

            player.TeleportTo(new Vector3(-2.60f, 5.96f, -1.00f), 340f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_PERGOLA_UNDERSIDE.png"));

            player.TeleportTo(new Vector3(-5.25f, 5.96f, -8.00f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_HVAC_CONDENSERS.png"));

            player.TeleportTo(new Vector3(-5.20f, 5.96f, -5.60f), 35f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_HVAC_SCREEN.png"));

            player.TeleportTo(new Vector3(-5.80f, 0.08f, -8.80f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_INVERTER_BATTERIES.png"));

            player.TeleportTo(new Vector3(-2.40f, 0.08f, -3.20f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_EVAP_AC_P1_01.png"));

            player.TeleportTo(new Vector3(-2.20f, 0.08f, -8.80f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_EVAP_AC_P1_02.png"));

            player.TeleportTo(new Vector3(-2.40f, 2.94f, -2.60f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_EVAP_AC_P2_01.png"));

            player.TeleportTo(new Vector3(-1.80f, 2.94f, -8.20f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_EVAP_AC_P2_02.png"));

            player.TeleportTo(new Vector3(-5.80f, 2.94f, -8.00f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_EVAP_AC_P2_03.png"));

            player.TeleportTo(new Vector3(-5.00f, 5.96f, -7.20f), 0f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_CONDUITS.png"));

            player.TeleportTo(new Vector3(-4.10f, 2.94f, -6.20f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "UNITY_P2_ACCESS.png"));

            Assert.IsTrue(inspection.SetMode(InspectionMode.ArchitectureOnly));
        }

        [UnityTest]
        public IEnumerator Hito0841And0842SmartLightingClockScenariosAndPersistence()
        {
            yield return LoadMainScene();

            SmartHomeController shc = UnityEngine.Object.FindAnyObjectByType<SmartHomeController>();
            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            ResidentialHudController hud = UnityEngine.Object.FindAnyObjectByType<ResidentialHudController>();
            ArchitecturalInspectionMode inspection = UnityEngine.Object.FindAnyObjectByType<ArchitecturalInspectionMode>();
            Assert.IsNotNull(shc, "SmartHomeController missing.");
            Assert.IsNotNull(player);
            Assert.IsNotNull(hud);
            Assert.IsNotNull(inspection);

            shc.EnsureInitialized();
            Assert.AreEqual(19, shc.DeviceRegistry.Count, "Expected 19 lighting circuits in SmartDeviceRegistry.");
            Assert.AreEqual(19, shc.Switches.Count, "Expected 19 SmartLightSwitch components.");

            ISmartDevice sala = shc.DeviceRegistry.GetById("LIGHT_P1_SALA");
            ISmartDevice comedor = shc.DeviceRegistry.GetById("LIGHT_P1_COMEDOR");
            Assert.IsNotNull(sala);
            Assert.IsNotNull(comedor);

            bool dup = shc.DeviceRegistry.TryRegister(sala, out string dupErr);
            Assert.IsFalse(dup, "Duplicate device registration must fail.");
            Assert.IsFalse(string.IsNullOrEmpty(dupErr));

            shc.TurnAllLights(false);
            Assert.AreEqual(0f, shc.Energy.TotalInstantPowerWatts, 0.01f);

            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_SALA")));
            Assert.IsTrue(sala.IsOn);
            Assert.IsFalse(comedor.IsOn, "Turning on Sala must not affect Comedor circuit.");
            Assert.AreEqual(32f, sala.InstantPowerWatts, 0.1f);
            Assert.AreEqual(32f, shc.Energy.TotalInstantPowerWatts, 0.1f);

            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_SALA", 0.50f)));
            Assert.AreEqual(16f, sala.InstantPowerWatts, 0.1f);
            Assert.AreEqual(16f, shc.Energy.TotalInstantPowerWatts, 0.1f);

            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetColorTemperature("LIGHT_P1_SALA", 4200f)));
            Assert.AreEqual(4200f, sala.GetStateSnapshot().colorTemperatureKelvin, 1f);

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_4_2"));
            Directory.CreateDirectory(renderDir);

            shc.TurnAllLights(false);
            shc.Clock.SetPresetDawn();
            player.TeleportTo(new Vector3(-3.80f, 0.08f, 6.20f), 195f);
            yield return null;
            Assert.AreEqual(6.0f, shc.Clock.CurrentHour, 0.05f);
            Assert.AreEqual(DayPeriod.Dawn, shc.Clock.CurrentPeriod);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "01_FACHADA_AMANECER_0600.png"));

            shc.Clock.SetPresetNoon();
            yield return null;
            Assert.AreEqual(12.0f, shc.Clock.CurrentHour, 0.05f);
            Assert.AreEqual(DayPeriod.Day, shc.Clock.CurrentPeriod);
            Assert.Greater(shc.Clock.SolarIrradianceFactor, 0.90f);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "02_FACHADA_MEDIODIA_1200.png"));

            shc.Clock.SetPresetDusk();
            yield return null;
            Assert.AreEqual(18.0f, shc.Clock.CurrentHour, 0.05f);
            Assert.AreEqual(DayPeriod.Dusk, shc.Clock.CurrentPeriod);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "03_FACHADA_ATARDECER_1800.png"));

            shc.Clock.SetPresetNight();
            shc.TurnAllLights(true);
            yield return null;
            Assert.AreEqual(22.0f, shc.Clock.CurrentHour, 0.05f);
            Assert.AreEqual(DayPeriod.Night, shc.Clock.CurrentPeriod);
            Assert.AreEqual(0f, shc.Clock.SolarIrradianceFactor, 0.01f);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "04_FACHADA_NOCHE_2200.png"));

            inspection.SetMode(InspectionMode.FullFurnished);
            shc.TurnAllLights(false);
            player.TeleportTo(new Vector3(-3.60f, 0.08f, -2.30f), 235f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "13_COMPARATIVA_SALA_APAGADA.png"));

            shc.ExecuteDeviceCommand(SmartDeviceCommand.SetIntensity("LIGHT_P1_SALA", 1.0f));
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_SALA"));
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "05_SALA_ILUMINADA.png"));
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "14_COMPARATIVA_SALA_ENCENDIDA.png"));

            shc.TurnAllLights(false);
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P2_MASTER"));
            player.TeleportTo(new Vector3(-3.60f, 2.94f, -3.80f), 215f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "06_HAB_PRINCIPAL_ILUMINADA.png"));

            shc.TurnAllLights(false);
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P2_HIJA_1"));
            player.TeleportTo(new Vector3(-3.20f, 2.94f, -7.20f), 230f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "07_HAB_HIJA_1_ILUMINADA.png"));

            shc.TurnAllLights(false);
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P2_HIJA_2"));
            player.TeleportTo(new Vector3(-4.60f, 2.94f, -7.20f), 135f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "08_HAB_HIJA_2_ILUMINADA.png"));

            shc.TurnAllLights(false);
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_HUESPEDES"));
            player.TeleportTo(new Vector3(-3.20f, 0.08f, -8.50f), 225f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "09_HAB_HUESPEDES_ILUMINADA.png"));

            shc.TurnAllLights(false);
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P1_P2_ESCALERA"));
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P2_CORREDOR"));
            player.TeleportTo(new Vector3(-6.20f, 2.94f, -6.10f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "10_ESCALERA_CORREDOR_NOCTURNO.png"));

            shc.TurnAllLights(false);
            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("LIGHT_P3_ROOF_GRILL"));
            player.TeleportTo(new Vector3(-4.70f, 5.96f, -2.50f), 315f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "11_ROOF_GRILL_ILUMINADO.png"));

            shc.TurnAllLights(false);
            player.TeleportTo(new Vector3(-2.05f, 0.08f, -2.50f), 0f);
            yield return null;
            yield return null;
            Assert.IsNotNull(player.LastHoveredSwitch, "Expected player to hover Switch_P1_Sala.");
            Assert.IsTrue(hud.GetActiveHoverPrompt().Contains("Interruptor"), "HUD must identify hovered SmartLightSwitch.");
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "12_INTERACCION_INTERRUPTOR.png"));

            yield return PressSyntheticKey(Key.E);
            Assert.IsTrue(sala.IsOn, "Pressing E on Switch_P1_Sala must turn on LIGHT_P1_SALA.");

            shc.ActivateScenarioArrival();
            player.TeleportTo(new Vector3(-3.50f, 0.08f, -2.40f), 230f);
            yield return null;
            Assert.IsTrue(shc.DeviceRegistry.GetById("LIGHT_P1_ACCESO").IsOn);
            Assert.IsTrue(shc.DeviceRegistry.GetById("LIGHT_P1_HALL").IsOn);
            Assert.IsTrue(shc.DeviceRegistry.GetById("LIGHT_P1_SALA").IsOn);
            Assert.IsFalse(shc.DeviceRegistry.GetById("LIGHT_P2_MASTER").IsOn);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "15_ESCENARIO_LLEGADA_CASA.png"));

            shc.ActivateScenarioNightMode();
            player.TeleportTo(new Vector3(-6.20f, 2.94f, -6.10f), 90f);
            yield return null;
            Assert.IsFalse(shc.DeviceRegistry.GetById("LIGHT_P1_SALA").IsOn);
            Assert.IsTrue(shc.DeviceRegistry.GetById("LIGHT_P1_P2_ESCALERA").IsOn);
            Assert.AreEqual(0.25f, shc.DeviceRegistry.GetById("LIGHT_P1_P2_ESCALERA").GetStateSnapshot().intensity, 0.02f);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "16_ESCENARIO_MODO_NOCHE.png"));

            shc.ActivateScenarioAwayMode();
            player.TeleportTo(new Vector3(-3.50f, 0.08f, -2.40f), 230f);
            yield return null;
            Assert.AreEqual(0, shc.Energy.ActiveDeviceCount);
            Assert.AreEqual(0f, shc.Energy.TotalInstantPowerWatts, 0.01f);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "17_ESCENARIO_MODO_AUSENCIA.png"));

            shc.ActivateScenarioFamilyGathering();
            player.TeleportTo(new Vector3(-4.70f, 5.96f, -2.50f), 315f);
            yield return null;
            Assert.IsTrue(shc.DeviceRegistry.GetById("LIGHT_P3_ROOF_GRILL").IsOn);
            Assert.IsTrue(shc.DeviceRegistry.GetById("LIGHT_P2_CORREDOR").IsOn);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(renderDir, "18_ESCENARIO_REUNION_FAMILIAR.png"));

            float savedWatts = shc.Energy.TotalInstantPowerWatts;
            Assert.IsTrue(shc.SavePersistentState());
            shc.TurnAllLights(false);
            shc.Clock.SetPresetNoon();
            Assert.AreEqual(0f, shc.Energy.TotalInstantPowerWatts, 0.01f);

            Assert.IsTrue(shc.LoadPersistentState());
            Assert.AreEqual(SmartHomeController.ScenarioFamilyGathering, shc.ActiveScenarioName);
            Assert.AreEqual(savedWatts, shc.Energy.TotalInstantPowerWatts, 0.1f);
            Assert.AreEqual(22.0f, shc.Clock.CurrentHour, 0.05f);

            shc.TurnAllLights(false);
            shc.Clock.SetPresetNoon();
            inspection.SetMode(InspectionMode.ArchitectureOnly);
        }

        private static void CaptureCameraFrame(Camera cam, string path)
        {
            if (cam == null) return;
            int w = 1280;
            int h = 720;
            RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            RenderTexture prev = cam.targetTexture;
            RenderTexture prevActive = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            cam.targetTexture = prev;
            RenderTexture.active = prevActive;
            UnityEngine.Object.Destroy(rt);
            UnityEngine.Object.Destroy(tex);
        }
    }
}
