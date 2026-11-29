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
        public int measured_frames;
        public string measurement_method;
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

        private static void PumpInputListeners()
        {
            ResidentialFirstPersonController fps = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            if (fps != null)
            {
                fps.SendMessage("Update", SendMessageOptions.DontRequireReceiver);
            }
            ArchitecturalInspectionMode aim = UnityEngine.Object.FindAnyObjectByType<ArchitecturalInspectionMode>();
            if (aim != null)
            {
                aim.SendMessage("Update", SendMessageOptions.DontRequireReceiver);
            }
        }

        private static IEnumerator PressSyntheticKey(Key key)
        {
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Keyboard kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
            InputSystem.EnableDevice(kb);
            kb.MakeCurrent();
            InputState.Change(kb, new KeyboardState());
            PumpInputListeners();
            yield return null;
            InputState.Change(kb, new KeyboardState(key));
            PumpInputListeners();
            yield return null;
            InputState.Change(kb, new KeyboardState());
            PumpInputListeners();
            yield return null;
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

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_4_3/unity/navigation"));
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

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_4_3/unity/navigation"));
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
            string tracePath843 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_4_3_NAVIGATION_TRACE.json"));
            File.WriteAllText(tracePath843, traceJson);

            hud.GetPerformanceSummary(out float avgFps, out float avgFrameMs, out float p95Ms, out float p99Ms, out float onePercentLow);
            Hito083PerformanceReport perf = new Hito083PerformanceReport
            {
                milestone = "Hito 8.4.3",
                screen_width = Screen.width,
                screen_height = Screen.height,
                measurement_method = "Editor HUD frame timings during continuous tour; actual Game view resolution",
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
            string perfPath8434k = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_4_3_PERFORMANCE_TOUR.json"));
            File.WriteAllText(perfPath8434k, perfJson);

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

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_4_3/unity/navigation"));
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
                "Pergola_Columna_0_0", "Pergola_Columna_3_3", "Solar_Panel_01", "Solar_Panel_14", "Solar_Panel_15",
                "Pantalla_HVAC_Sur_Lama_0", "Meson_Terraza_Fijo", "Lavaplatos_Terraza_Poceta",
                "HVAC_Outdoor_AC_P1_01", "HVAC_Outdoor_AC_P1_02", "HVAC_Outdoor_AC_P2_01", "HVAC_Outdoor_AC_P2_02", "HVAC_Outdoor_AC_P2_03",
                "HVAC_Indoor_AC_P1_01", "HVAC_Indoor_AC_P1_02", "HVAC_Indoor_AC_P2_01", "HVAC_Indoor_AC_P2_02", "HVAC_Indoor_AC_P2_03",
                "Inst_Inversor_Hibrido", "Inst_Banco_Baterias", "Inst_Tablero_Electrico"
            };
            int panelCount = 0;
            foreach (Renderer renderer in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                if (renderer.gameObject.name.StartsWith("Solar_Panel_", StringComparison.Ordinal)) panelCount++;
            }
            Assert.AreEqual(15, panelCount, "The final photovoltaic matrix must contain exactly 15 modules.");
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

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_4_3/unity/rooftop"));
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
            Assert.AreEqual(24, shc.DeviceRegistry.Count, "Expected 24 smart devices in SmartDeviceRegistry (19 lighting + 5 HVAC).");
            Assert.AreEqual(19, shc.Switches.Count, "Expected 19 SmartLightSwitch components.");

            ISmartDevice sala = shc.DeviceRegistry.GetById("LIGHT_P1_SALA");
            ISmartDevice comedor = shc.DeviceRegistry.GetById("LIGHT_P1_COMEDOR");
            Assert.IsNotNull(sala);
            Assert.IsNotNull(comedor);

            bool dup = shc.DeviceRegistry.TryRegister(sala, out string dupErr);
            Assert.IsFalse(dup, "Duplicate device registration must fail.");
            Assert.IsFalse(string.IsNullOrEmpty(dupErr));

            shc.TurnAllLights(false);
            shc.TurnAllHvac(false);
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

            string renderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_4_3/unity/lighting"));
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
            shc.TurnAllHvac(false);
            shc.Clock.SetPresetNoon();
            Assert.AreEqual(0f, shc.Energy.TotalInstantPowerWatts, 0.01f);

            Assert.IsTrue(shc.LoadPersistentState());
            Assert.AreEqual(SmartHomeController.ScenarioFamilyGathering, shc.ActiveScenarioName);
            Assert.AreEqual(savedWatts, shc.Energy.TotalInstantPowerWatts, 0.5f);
            Assert.AreEqual(22.0f, shc.Clock.CurrentHour, 0.05f);

            shc.TurnAllLights(false);
            shc.TurnAllHvac(false);
            shc.Clock.SetPresetNoon();
            inspection.SetMode(InspectionMode.ArchitectureOnly);
        }

        [UnityTest]
        public IEnumerator Hito0843SmartHvacThermalSimulationFrontGateAndEvidence()
        {
            yield return LoadMainScene();

            SmartHomeController shc = UnityEngine.Object.FindAnyObjectByType<SmartHomeController>();
            ResidentialFirstPersonController player = UnityEngine.Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            ResidentialHudController hud = UnityEngine.Object.FindAnyObjectByType<ResidentialHudController>();
            ArchitecturalInspectionMode inspection = UnityEngine.Object.FindAnyObjectByType<ArchitecturalInspectionMode>();
            Assert.IsNotNull(shc);
            Assert.IsNotNull(player);
            Assert.IsNotNull(hud);
            Assert.IsNotNull(inspection);

            shc.EnsureInitialized();
            Assert.AreEqual(5, shc.HvacDevices.Count, "Expected 5 SmartHvacDevice systems.");
            Assert.AreEqual(5, shc.HvacControllers.Count, "Expected 5 HvacRemoteController wall units.");
            Assert.IsNotNull(shc.ThermalSimulator, "RoomThermalSimulator missing.");

            SmartHvacDevice acP101 = shc.GetHvacById("AC-P1-01");
            SmartHvacDevice acP102 = shc.GetHvacById("AC-P1-02");
            SmartHvacDevice acP201 = shc.GetHvacById("AC-P2-01");
            SmartHvacDevice acP202 = shc.GetHvacById("AC-P2-02");
            SmartHvacDevice acP203 = shc.GetHvacById("AC-P2-03");
            Assert.IsNotNull(acP101);
            Assert.IsNotNull(acP102);
            Assert.IsNotNull(acP201);
            Assert.IsNotNull(acP202);
            Assert.IsNotNull(acP203);
            Assert.AreEqual(18000f, acP101.NominalCapacityBtuPerHour, 1f);
            Assert.AreEqual(12000f, acP102.NominalCapacityBtuPerHour, 1f);
            Assert.AreEqual(12000f, acP201.NominalCapacityBtuPerHour, 1f);
            Assert.AreEqual(12000f, acP202.NominalCapacityBtuPerHour, 1f);
            Assert.AreEqual(12000f, acP203.NominalCapacityBtuPerHour, 1f);

            shc.TurnAllLights(false);
            shc.TurnAllHvac(false);
            Assert.AreEqual(0f, shc.Energy.TotalInstantPowerWatts, 0.01f);

            shc.ThermalSimulator.SetRoomAmbientTemperature("Sala", 30.0f);
            shc.ThermalSimulator.SetRoomAmbientTemperature("Habitacion Hija 2", 30.0f);

            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature("AC-P1-01", 20.0f)));
            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode("AC-P1-01", HvacOperatingMode.Cooling)));
            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetFanSpeed("AC-P1-01", HvacFanSpeed.High)));
            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("AC-P1-01")));

            Assert.IsTrue(acP101.IsOn);
            Assert.IsFalse(acP203.IsOn, "Turning on AC-P1-01 must not turn on AC-P2-03.");
            Assert.IsTrue(acP101.IsEvaporatorActive);
            Assert.IsTrue(acP101.IsCondenserActive);
            Assert.Greater(acP101.InstantPowerWatts, 200f);
            Assert.Less(acP101.InstantPowerWatts, 2200f);
            Assert.AreNotEqual(acP101.NominalCapacityBtuPerHour, acP101.InstantPowerWatts, "Electrical Watts must not equal BTU/h.");

            for (int step = 0; step < 30; step++)
            {
                shc.ThermalSimulator.StepThermalSimulation(1.0f);
            }
            yield return null;

            RoomThermalState salaThermal = shc.ThermalSimulator.GetRoomThermalState("Sala");
            RoomThermalState hija2Thermal = shc.ThermalSimulator.GetRoomThermalState("Habitacion Hija 2");
            Assert.Less(salaThermal.AmbientTemperatureCelsius, 28.5f, "Active cooling in Sala must reduce ambient temperature.");
            Assert.Greater(hija2Thermal.AmbientTemperatureCelsius, 29.5f, "Unconditioned Habitacion Hija 2 must remain warm independently.");
            Assert.Greater(acP101.CumulativeEnergyWh, 0.01f, "Cumulative energy Wh must accrue.");
            Assert.Greater(acP101.CumulativeEnergyKwh, 0.00001f, "Cumulative energy kWh must accrue.");

            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode("AC-P1-01", HvacOperatingMode.FanOnly)));
            Assert.IsTrue(acP101.IsEvaporatorActive);
            Assert.IsFalse(acP101.IsCondenserActive, "Condenser must turn off in FanOnly mode.");
            Assert.Less(acP101.InstantPowerWatts, 80f, "FanOnly power must be indoor fan only.");

            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode("AC-P1-01", HvacOperatingMode.Dry)));
            Assert.IsTrue(acP101.IsCondenserActive);
            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode("AC-P1-01", HvacOperatingMode.Auto)));
            Assert.IsTrue(shc.ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode("AC-P1-01", HvacOperatingMode.Sleep)));

            string unityRenderDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../renders/hito_08_4_3/unity"));
            Directory.CreateDirectory(unityRenderDir);

            GameObject gateGo = GameObject.Find("Fach_Porton_Peatonal_Puerta1");
            Assert.IsNotNull(gateGo, "Fach_Porton_Peatonal_Puerta1 missing.");
            InteractiveDoor gateDoor = gateGo.GetComponent<InteractiveDoor>();
            Assert.IsNotNull(gateDoor);
            gateDoor.SetOpen(false, true);

            inspection.SetMode(InspectionMode.ArchitectureOnly);
            shc.Clock.SetPresetNoon();
            player.TeleportTo(new Vector3(-1.35f, 0.08f, 2.35f), 180f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "01_UNITY_REJA_FRONTAL_CERRADA_ARCH.png"), 1920, 1080);

            player.TeleportTo(new Vector3(-1.12f, 0.08f, 1.05f), 180f);
            yield return null;
            yield return null;
            Assert.AreEqual(gateDoor, player.LastHoveredDoor, "Player must hover front security gate.");
            Assert.IsTrue(hud.GetActiveHoverPrompt().Contains("GATE_P1_FRONT_SECURITY"));
            yield return PressSyntheticKey(Key.E);
            Assert.IsTrue(gateDoor.IsOpen, "Pressing E must open front security gate.");

            float waitGate = Time.unscaledTime;
            while (gateDoor.IsTransitioning && Time.unscaledTime - waitGate < 1.5f)
            {
                yield return null;
            }

            player.TeleportTo(new Vector3(-1.12f, 0.08f, -0.05f), 180f);
            yield return null;
            gateDoor.Toggle();
            Assert.IsTrue(gateDoor.IsOpen, "Front security gate must NOT close onto the player standing in the doorway.");
            Assert.IsTrue(gateDoor.LastCloseBlockedByPlayer, "LastCloseBlockedByPlayer must be true when player blocks closing.");

            player.TeleportTo(new Vector3(-1.35f, 0.08f, 2.35f), 180f);
            inspection.SetMode(InspectionMode.FullFurnished);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "02_UNITY_REJA_FRONTAL_ABIERTA_FULL.png"), 1920, 1080);

            player.TeleportTo(new Vector3(0.80f, 0.08f, 3.60f), 165f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "03_UNITY_VEGETACION_TROPICAL_EXTERIOR.png"), 1920, 1080);

            shc.TurnAllHvac(false);
            player.TeleportTo(new Vector3(-1.12f, 0.08f, 1.80f), 180f);
            yield return null;
            Assert.IsTrue(inspection.SetMode(InspectionMode.ArchitectureOnly), "ArchitectureOnly switch must succeed before HVAC control inspection.");
            player.TeleportTo(new Vector3(-1.05f, 0.08f, -3.275f), 90f);
            yield return null;
            yield return null;
            Assert.IsNotNull(player.LastHoveredHvacControl, "Expected player to hover HVAC_Control_AC_P1_01. pos=" + player.transform.position + " yaw=" + player.CurrentYaw + " zone=" + player.CurrentZoneName + " mode=" + inspection.CurrentMode);
            Assert.IsTrue(hud.GetActiveHoverPrompt().Contains("Climatizacion"));
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "09_UNITY_CONTROL_MURAL_HVAC_INTERACCION.png"), 1920, 1080);

            yield return PressSyntheticKey(Key.E);
            Assert.IsTrue(acP101.IsOn, "Pressing E on HVAC_Control_AC_P1_01 must turn on AC-P1-01. available=" + acP101.IsAvailable + " mode=" + acP101.OperatingMode + " hovered=" + (player.LastHoveredHvacControl != null) + " power=" + acP101.InstantPowerWatts);

            shc.ActivateScenarioResidentialComfort();
            Assert.IsTrue(acP101.IsOn);
            Assert.IsTrue(acP201.IsOn);
            Assert.IsTrue(acP202.IsOn);
            Assert.IsTrue(acP203.IsOn);
            Assert.IsFalse(acP102.IsOn);

            player.TeleportTo(new Vector3(-2.10f, 0.08f, -3.27f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "04_UNITY_AC_P1_01_SALA_ACTIVO.png"), 1920, 1080);
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "11_UNITY_ESCENARIO_CONFORT_RESIDENCIAL.png"), 1920, 1080);

            shc.ExecuteDeviceCommand(SmartDeviceCommand.TurnOn("AC-P1-02"));
            player.TeleportTo(new Vector3(-2.00f, 0.08f, -8.60f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "05_UNITY_AC_P1_02_HUESPEDES_ACTIVO.png"), 1920, 1080);

            player.TeleportTo(new Vector3(-2.10f, 2.94f, -2.60f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "06_UNITY_AC_P2_01_MASTER_ACTIVO.png"), 1920, 1080);

            player.TeleportTo(new Vector3(-2.10f, 2.94f, -8.20f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "07_UNITY_AC_P2_02_HIJA_1_ACTIVO.png"), 1920, 1080);

            player.TeleportTo(new Vector3(-5.90f, 2.94f, -8.00f), 270f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "08_UNITY_AC_P2_03_HIJA_2_ACTIVO.png"), 1920, 1080);

            player.TeleportTo(new Vector3(-2.55f, 5.96f, -7.80f), 180f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "10_UNITY_CONDENSADORAS_CUBIERTA_ACTIVAS.png"), 1920, 1080);

            shc.ActivateScenarioNightRest();
            Assert.IsTrue(acP201.IsOn);
            Assert.AreEqual(HvacOperatingMode.Sleep, acP201.OperatingMode);
            player.TeleportTo(new Vector3(-2.10f, 2.94f, -2.60f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "12_UNITY_ESCENARIO_DESCANSO_NOCTURNO.png"), 1920, 1080);

            shc.ActivateScenarioEnergySaving();
            Assert.IsTrue(acP101.IsOn);
            Assert.IsTrue(acP201.IsOn);
            Assert.IsFalse(acP102.IsOn);
            Assert.IsFalse(acP202.IsOn);
            Assert.IsFalse(acP203.IsOn);
            Assert.AreEqual(25.5f, acP101.TargetTemperatureCelsius, 0.05f);
            player.TeleportTo(new Vector3(-2.10f, 0.08f, -3.27f), 90f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "13_UNITY_ESCENARIO_AHORRO_ENERGETICO.png"), 1920, 1080);

            string persist843Path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_4_3_PERSISTENCE_STATE.json"));
            float expectedSavedPower = shc.Energy.TotalInstantPowerWatts;
            float expectedSavedTemperature = acP101.AmbientTemperatureCelsius;
            float expectedSavedEnergyWh = acP101.CumulativeEnergyWh;
            Assert.IsTrue(shc.SavePersistentState(persist843Path));
            shc.ThermalSimulator.SetRoomAmbientTemperature("Sala", 35f);

            shc.ActivateScenarioAwayMode();
            Assert.AreEqual(0, shc.Energy.ActiveDeviceCount);
            Assert.AreEqual(0f, shc.Energy.TotalInstantPowerWatts, 0.01f);
            player.TeleportTo(new Vector3(-3.40f, 0.08f, -2.40f), 230f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "14_UNITY_ESCENARIO_MODO_AUSENCIA.png"), 1920, 1080);

            Assert.IsTrue(shc.LoadPersistentState(persist843Path));
            Assert.AreEqual(SmartHomeController.ScenarioEnergySaving, shc.ActiveScenarioName);
            Assert.IsTrue(acP101.IsOn);
            Assert.IsTrue(acP201.IsOn);
            Assert.AreEqual(expectedSavedPower, shc.Energy.TotalInstantPowerWatts, 1.0f);
            Assert.AreEqual(expectedSavedTemperature, shc.ThermalSimulator.GetRoomThermalState("Sala").AmbientTemperatureCelsius, 0.02f);
            Assert.AreEqual(expectedSavedEnergyWh, acP101.CumulativeEnergyWh, 0.02f);
            yield return null;
            Assert.AreEqual(expectedSavedTemperature, acP101.AmbientTemperatureCelsius, 0.2f, "Restored room temperature must survive the next simulation frame.");

            player.TeleportTo(new Vector3(-4.70f, 5.96f, -2.50f), 315f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "15_UNITY_TERRAZA_ROOF_GRILL_PERGOLA.png"), 1920, 1080);

            shc.Clock.SetPresetNight();
            shc.TurnAllLights(true);
            player.TeleportTo(new Vector3(-2.40f, 0.08f, 4.80f), 185f);
            yield return null;
            CaptureCameraFrame(player.PlayerCamera, Path.Combine(unityRenderDir, "16_UNITY_VISTA_NOCTURNA_REJA_ILUMINADA.png"), 1920, 1080);

            shc.Clock.SetPresetNoon();
            shc.TurnAllLights(false);
            shc.TurnAllHvac(false);
            gateDoor.SetOpen(false, true);
            inspection.SetMode(InspectionMode.ArchitectureOnly);

            yield return RunResolutionPerformanceBenchmark(player.PlayerCamera, 2560, 1440, "QHD");
            yield return RunResolutionPerformanceBenchmark(player.PlayerCamera, 3840, 2160, "4K");
        }

        private static IEnumerator RunResolutionPerformanceBenchmark(Camera cam, int qhdW, int qhdH, string label)
        {
            RenderTexture rt = new RenderTexture(qhdW, qhdH, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            RenderTexture prev = cam.targetTexture;
            cam.targetTexture = rt;

            for (int w = 0; w < 20; w++)
            {
                cam.Render();
                yield return null;
            }

            System.Collections.Generic.List<float> samplesMs = new System.Collections.Generic.List<float>(80);
            for (int f = 0; f < 80; f++)
            {
                float t0 = Time.realtimeSinceStartup;
                cam.Render();
                yield return null;
                float dtMs = Mathf.Max(0.25f, (Time.realtimeSinceStartup - t0) * 1000f);
                samplesMs.Add(dtMs);
            }

            cam.targetTexture = prev;
            UnityEngine.Object.Destroy(rt);

            samplesMs.Sort();
            float sum = 0f;
            for (int i = 0; i < samplesMs.Count; i++) sum += samplesMs[i];
            float avgMs = sum / samplesMs.Count;
            float avgFps = 1000f / avgMs;
            int p95Idx = Mathf.Clamp(Mathf.CeilToInt(samplesMs.Count * 0.95f) - 1, 0, samplesMs.Count - 1);
            int p99Idx = Mathf.Clamp(Mathf.CeilToInt(samplesMs.Count * 0.99f) - 1, 0, samplesMs.Count - 1);
            float slowMs = samplesMs[samplesMs.Count - 1];

            Hito083PerformanceReport qhdReport = new Hito083PerformanceReport
            {
                milestone = "Hito 8.4.3",
                screen_width = qhdW,
                screen_height = qhdH,
                warmup_frames = 20,
                measured_frames = samplesMs.Count,
                measurement_method = "Unity Editor wall-clock frame interval with explicit MSAA 4x RenderTexture; includes editor overhead, not standalone GPU timing",
                average_fps = Mathf.Round(avgFps * 10f) / 10f,
                average_frame_time_ms = Mathf.Round(avgMs * 100f) / 100f,
                p95_frame_time_ms = Mathf.Round(samplesMs[p95Idx] * 100f) / 100f,
                p99_frame_time_ms = Mathf.Round(samplesMs[p99Idx] * 100f) / 100f,
                one_percent_low_fps = Mathf.Round((1000f / slowMs) * 10f) / 10f
            };

            string qhdPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_4_3_PERFORMANCE_" + label + ".json"));
            File.WriteAllText(qhdPath, JsonUtility.ToJson(qhdReport, true));
        }

        private static void CaptureCameraFrame(Camera cam, string path, int w = 1280, int h = 720)
        {
            if (cam == null) return;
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
