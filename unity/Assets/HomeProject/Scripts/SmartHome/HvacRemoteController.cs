using UnityEngine;

namespace HomeProject.SmartHome
{
    public class HvacRemoteController : MonoBehaviour
    {
        [SerializeField] private string controllerId;
        [SerializeField] private string targetHvacDeviceId;
        [SerializeField] private string roomName;
        [SerializeField] private int floorLevel = 1;

        public string ControllerId => controllerId;
        public string TargetHvacDeviceId => targetHvacDeviceId;
        public string RoomName => roomName;
        public int FloorLevel => floorLevel;

        public void Configure(string id, string targetDevice, string room, int floor)
        {
            controllerId = id;
            targetHvacDeviceId = targetDevice;
            roomName = room;
            floorLevel = floor;

            BoxCollider col = GetComponent<BoxCollider>();
            if (col == null)
            {
                col = gameObject.AddComponent<BoxCollider>();
            }
            col.isTrigger = true;
            col.size = new Vector3(0.22f, 0.26f, 0.95f);
        }

        public bool Interact()
        {
            SmartHomeController controller = SmartHomeController.Instance != null
                ? SmartHomeController.Instance
                : FindAnyObjectByType<SmartHomeController>();
            if (controller == null)
            {
                return false;
            }
            return controller.ExecuteDeviceCommand(SmartDeviceCommand.Toggle(targetHvacDeviceId));
        }

        public bool AdjustTargetTemperature(float deltaCelsius)
        {
            SmartHomeController controller = SmartHomeController.Instance != null
                ? SmartHomeController.Instance
                : FindAnyObjectByType<SmartHomeController>();
            if (controller == null)
            {
                return false;
            }
            SmartHvacDevice hvac = controller.GetHvacById(targetHvacDeviceId);
            if (hvac == null)
            {
                return false;
            }
            float nextTemp = HvacEnergyModel.ClampTargetTemperature(hvac.TargetTemperatureCelsius + deltaCelsius);
            return controller.ExecuteDeviceCommand(SmartDeviceCommand.SetTargetTemperature(targetHvacDeviceId, nextTemp));
        }

        public bool CycleOperatingMode()
        {
            SmartHomeController controller = SmartHomeController.Instance != null
                ? SmartHomeController.Instance
                : FindAnyObjectByType<SmartHomeController>();
            if (controller == null)
            {
                return false;
            }
            SmartHvacDevice hvac = controller.GetHvacById(targetHvacDeviceId);
            if (hvac == null)
            {
                return false;
            }
            int next = ((int)hvac.OperatingMode + 1) % 5;
            return controller.ExecuteDeviceCommand(SmartDeviceCommand.SetHvacMode(targetHvacDeviceId, (HvacOperatingMode)next));
        }
    }
}
