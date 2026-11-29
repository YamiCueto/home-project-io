using System;
using System.Collections.Generic;
using UnityEngine;

namespace HomeProject.SmartHome
{
    public class SmartDeviceRegistry
    {
        private readonly Dictionary<string, ISmartDevice> devicesById = new Dictionary<string, ISmartDevice>(StringComparer.Ordinal);
        private readonly List<ISmartDevice> orderedDevices = new List<ISmartDevice>();

        public int Count => orderedDevices.Count;
        public IReadOnlyList<ISmartDevice> AllDevices => orderedDevices;

        public event Action<ISmartDevice> OnDeviceRegistered;
        public event Action<SmartDeviceEvent> OnAnyDeviceStateChanged;

        public bool TryRegister(ISmartDevice device, out string error)
        {
            if (device == null)
            {
                error = "Dispositivo nulo.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(device.DeviceId))
            {
                error = "Identificador de dispositivo vacio.";
                return false;
            }

            if (devicesById.ContainsKey(device.DeviceId))
            {
                error = "Identificador duplicado: " + device.DeviceId;
                return false;
            }

            devicesById.Add(device.DeviceId, device);
            orderedDevices.Add(device);
            device.OnDeviceStateChanged += HandleDeviceStateChanged;
            OnDeviceRegistered?.Invoke(device);
            error = string.Empty;
            return true;
        }

        public bool Contains(string deviceId)
        {
            return !string.IsNullOrEmpty(deviceId) && devicesById.ContainsKey(deviceId);
        }

        public ISmartDevice GetById(string deviceId)
        {
            if (string.IsNullOrEmpty(deviceId))
            {
                return null;
            }
            devicesById.TryGetValue(deviceId, out ISmartDevice device);
            return device;
        }

        public void Clear()
        {
            for (int i = 0; i < orderedDevices.Count; i++)
            {
                if (orderedDevices[i] != null)
                {
                    orderedDevices[i].OnDeviceStateChanged -= HandleDeviceStateChanged;
                }
            }
            devicesById.Clear();
            orderedDevices.Clear();
        }

        private void HandleDeviceStateChanged(SmartDeviceEvent evt)
        {
            OnAnyDeviceStateChanged?.Invoke(evt);
        }
    }

    public class RoomDeviceRegistry
    {
        private readonly Dictionary<string, List<ISmartDevice>> byRoom = new Dictionary<string, List<ISmartDevice>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<int, List<ISmartDevice>> byFloor = new Dictionary<int, List<ISmartDevice>>();
        private readonly List<string> rooms = new List<string>();

        public IReadOnlyList<string> RegisteredRooms => rooms;

        public void IndexDevice(ISmartDevice device)
        {
            if (device == null)
            {
                return;
            }

            string room = string.IsNullOrWhiteSpace(device.RoomName) ? "General" : device.RoomName;
            if (!byRoom.TryGetValue(room, out List<ISmartDevice> roomList))
            {
                roomList = new List<ISmartDevice>();
                byRoom.Add(room, roomList);
                rooms.Add(room);
            }
            if (!roomList.Contains(device))
            {
                roomList.Add(device);
            }

            if (!byFloor.TryGetValue(device.FloorLevel, out List<ISmartDevice> floorList))
            {
                floorList = new List<ISmartDevice>();
                byFloor.Add(device.FloorLevel, floorList);
            }
            if (!floorList.Contains(device))
            {
                floorList.Add(device);
            }
        }

        public IReadOnlyList<ISmartDevice> GetByRoom(string roomName)
        {
            if (!string.IsNullOrEmpty(roomName) && byRoom.TryGetValue(roomName, out List<ISmartDevice> list))
            {
                return list;
            }
            return Array.Empty<ISmartDevice>();
        }

        public IReadOnlyList<ISmartDevice> GetByFloor(int floorLevel)
        {
            if (byFloor.TryGetValue(floorLevel, out List<ISmartDevice> list))
            {
                return list;
            }
            return Array.Empty<ISmartDevice>();
        }

        public void Clear()
        {
            byRoom.Clear();
            byFloor.Clear();
            rooms.Clear();
        }
    }

    public class EnergyConsumer
    {
        private readonly SmartDeviceRegistry registry;

        public float TotalInstantPowerWatts { get; private set; }
        public float AccumulatedEnergyWattHours { get; private set; }
        public int ActiveDeviceCount { get; private set; }

        public event Action<float, int> OnPowerUpdated;

        public EnergyConsumer(SmartDeviceRegistry deviceRegistry)
        {
            registry = deviceRegistry;
            if (registry != null)
            {
                registry.OnAnyDeviceStateChanged += _ => RecalculateTotalPower();
                registry.OnDeviceRegistered += _ => RecalculateTotalPower();
            }
        }

        public void RecalculateTotalPower()
        {
            float sum = 0f;
            int active = 0;
            if (registry != null)
            {
                IReadOnlyList<ISmartDevice> all = registry.AllDevices;
                for (int i = 0; i < all.Count; i++)
                {
                    ISmartDevice d = all[i];
                    if (d != null && d.IsAvailable && d.IsOn)
                    {
                        active++;
                        sum += Mathf.Max(0f, d.InstantPowerWatts);
                    }
                }
            }
            TotalInstantPowerWatts = Mathf.Round(sum * 100f) / 100f;
            ActiveDeviceCount = active;
            OnPowerUpdated?.Invoke(TotalInstantPowerWatts, ActiveDeviceCount);
        }

        public void StepSimulationHours(float deltaSimulationHours)
        {
            if (deltaSimulationHours > 0f)
            {
                AccumulatedEnergyWattHours += TotalInstantPowerWatts * deltaSimulationHours;
            }
        }

        public void ResetAccumulatedEnergy()
        {
            AccumulatedEnergyWattHours = 0f;
        }
    }
}
