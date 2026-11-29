using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HomeProject.SmartHome
{
    [Serializable]
    public class SmartHomePersistentPayload
    {
        public string version = "8.4.2";
        public float simulationHour = 12.0f;
        public string activeScenario = "Manual";
        public float totalInstantPowerWatts;
        public List<SmartDeviceState> deviceStates = new List<SmartDeviceState>();
    }

    public class SmartHomePersistence
    {
        private readonly string defaultFilePath;

        public string DefaultFilePath => defaultFilePath;

        public SmartHomePersistence(string customPath = null)
        {
            defaultFilePath = string.IsNullOrWhiteSpace(customPath)
                ? Path.GetFullPath(Path.Combine(Application.dataPath, "../../validation/HITO_08_4_2_PERSISTENCE_STATE.json"))
                : customPath;
        }

        public bool SaveState(SmartDeviceRegistry registry, SimulationClock clock, string activeScenario, string targetPath = null)
        {
            if (registry == null)
            {
                return false;
            }

            string path = string.IsNullOrWhiteSpace(targetPath) ? defaultFilePath : targetPath;
            SmartHomePersistentPayload payload = new SmartHomePersistentPayload
            {
                simulationHour = clock != null ? clock.CurrentHour : 12.0f,
                activeScenario = string.IsNullOrEmpty(activeScenario) ? "Manual" : activeScenario
            };

            float totalW = 0f;
            IReadOnlyList<ISmartDevice> all = registry.AllDevices;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i] != null)
                {
                    SmartDeviceState snap = all[i].GetStateSnapshot();
                    payload.deviceStates.Add(snap);
                    totalW += snap.instantPowerWatts;
                }
            }
            payload.totalInstantPowerWatts = Mathf.Round(totalW * 100f) / 100f;

            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }
            File.WriteAllText(path, JsonUtility.ToJson(payload, true));
            return true;
        }

        public bool LoadState(SmartDeviceRegistry registry, SimulationClock clock, out string restoredScenario, string sourcePath = null)
        {
            restoredScenario = "Manual";
            if (registry == null)
            {
                return false;
            }

            string path = string.IsNullOrWhiteSpace(sourcePath) ? defaultFilePath : sourcePath;
            if (!File.Exists(path))
            {
                return false;
            }

            string json = File.ReadAllText(path);
            SmartHomePersistentPayload payload = JsonUtility.FromJson<SmartHomePersistentPayload>(json);
            if (payload == null || payload.deviceStates == null)
            {
                return false;
            }

            if (clock != null)
            {
                clock.SetTimeHours(payload.simulationHour);
            }

            for (int i = 0; i < payload.deviceStates.Count; i++)
            {
                SmartDeviceState st = payload.deviceStates[i];
                if (st == null || string.IsNullOrEmpty(st.deviceId))
                {
                    continue;
                }
                ISmartDevice dev = registry.GetById(st.deviceId);
                if (dev != null)
                {
                    dev.ApplyStateSnapshot(st);
                }
            }

            restoredScenario = string.IsNullOrEmpty(payload.activeScenario) ? "Manual" : payload.activeScenario;
            return true;
        }
    }
}
