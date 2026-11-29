using UnityEngine;

namespace HomeProject.SmartHome
{
    public class SmartLightSwitch : MonoBehaviour
    {
        [SerializeField] private string switchId;
        [SerializeField] private string targetDeviceId;
        [SerializeField] private string roomName;
        [SerializeField] private int floorLevel = 1;

        public string SwitchId => switchId;
        public string TargetDeviceId => targetDeviceId;
        public string RoomName => roomName;
        public int FloorLevel => floorLevel;

        public void Configure(string id, string targetId, string room, int floor)
        {
            switchId = id;
            targetDeviceId = targetId;
            roomName = room;
            floorLevel = floor;
            EnsureInteractiveCollider();
        }

        private void Awake()
        {
            EnsureInteractiveCollider();
        }

        private void EnsureInteractiveCollider()
        {
            Collider[] existing = GetComponents<Collider>();
            BoxCollider box = null;
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] is BoxCollider bc)
                {
                    box = bc;
                }
                else if (existing[i] != null)
                {
                    existing[i].enabled = false;
                }
            }
            if (box == null)
            {
                box = gameObject.AddComponent<BoxCollider>();
            }
            box.isTrigger = true;
            box.size = new Vector3(0.18f, 0.24f, 1.25f);
        }

        public bool Interact()
        {
            SmartHomeController controller = SmartHomeController.Instance;
            if (controller == null)
            {
                controller = Object.FindAnyObjectByType<SmartHomeController>();
            }
            if (controller == null || string.IsNullOrEmpty(targetDeviceId))
            {
                return false;
            }
            return controller.ExecuteDeviceCommand(SmartDeviceCommand.Toggle(targetDeviceId));
        }
    }
}
