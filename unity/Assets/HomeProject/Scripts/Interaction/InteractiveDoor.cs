using UnityEngine;

namespace HomeProject.Interaction
{
    public class InteractiveDoor : MonoBehaviour
    {
        [SerializeField] private float openAngleDegrees = 88f;
        [SerializeField] private float slideHeightMeters = 2.15f;
        [SerializeField] private float transitionSpeed = 4.5f;
        [SerializeField] private string smartDeviceId = "";

        private Quaternion closedRotation;
        private Quaternion openRotation;
        private Vector3 closedLocalPosition;
        private Vector3 openLocalPosition;
        private Collider doorCollider;
        private bool isGaragePanel;
        private bool isFrontSecurityGate;
        private bool initialized;
        private float currentProgress;

        public bool IsOpen { get; private set; }
        public bool IsTransitioning => !Mathf.Approximately(currentProgress, IsOpen ? 1f : 0f);
        public bool IsFrontSecurityGate => isFrontSecurityGate;
        public string SmartDeviceId => smartDeviceId;
        public bool LastCloseBlockedByPlayer { get; private set; }

        private void Awake()
        {
            EnsureInitialized();
        }

        public void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            closedRotation = transform.localRotation;
            closedLocalPosition = transform.localPosition;
            doorCollider = GetComponent<Collider>();
            isGaragePanel = gameObject.name.Contains("Garaje_Porton");
            isFrontSecurityGate = gameObject.name.Contains("Fach_Porton_Peatonal");
            if (isFrontSecurityGate && string.IsNullOrEmpty(smartDeviceId))
            {
                smartDeviceId = "GATE_P1_FRONT_SECURITY";
            }

            if (isGaragePanel)
            {
                Vector3 parentUp = transform.parent != null ? transform.parent.InverseTransformDirection(Vector3.up) : Vector3.up;
                openLocalPosition = closedLocalPosition + parentUp * slideHeightMeters;
                openRotation = closedRotation;
            }
            else if (gameObject.name.Contains("Escotilla_Techo"))
            {
                openLocalPosition = closedLocalPosition;
                Vector3 localHingeAxis = transform.InverseTransformDirection(Vector3.left);
                openRotation = closedRotation * Quaternion.AngleAxis(88f, localHingeAxis);
            }
            else
            {
                openLocalPosition = closedLocalPosition;
                float dir = (gameObject.name.Contains("Bano_Este") ||
                             gameObject.name.Contains("Bano_Comp_Este") ||
                             gameObject.name.Contains("Banda_Norte") ||
                             gameObject.name.Contains("Banda_Sur") ||
                             gameObject.name.Contains("Huesped_Norte_Cocina") ||
                             gameObject.name.Contains("Fach_Porton_Peatonal")) ? -1f : 1f;
                Vector3 localVerticalAxis = transform.InverseTransformDirection(Vector3.up);
                openRotation = closedRotation * Quaternion.AngleAxis(openAngleDegrees * dir, localVerticalAxis);
            }

            initialized = true;
        }

        private void Update()
        {
            float target = IsOpen ? 1f : 0f;
            if (!Mathf.Approximately(currentProgress, target))
            {
                currentProgress = Mathf.MoveTowards(currentProgress, target, transitionSpeed * Time.deltaTime);
                if (doorCollider != null)
                {
                    doorCollider.isTrigger = !Mathf.Approximately(currentProgress, target);
                }
                ApplyProgress();
            }
            else if (doorCollider != null && doorCollider.isTrigger)
            {
                doorCollider.isTrigger = false;
            }
        }

        public bool IsPlayerBlockingDoorway()
        {
            ResidentialFirstPersonController player = Object.FindAnyObjectByType<ResidentialFirstPersonController>();
            if (player == null)
            {
                return false;
            }

            Vector3 pPos = player.transform.position;
            if (isFrontSecurityGate)
            {
                bool inGateX = pPos.x >= -1.75f && pPos.x <= -0.45f;
                bool inGateZ = pPos.z >= -0.48f && pPos.z <= 0.42f;
                bool inGateY = Mathf.Abs(pPos.y) <= 1.2f;
                if (inGateX && inGateZ && inGateY)
                {
                    return true;
                }
            }

            if (doorCollider != null)
            {
                Bounds b = doorCollider.bounds;
                b.Expand(0.32f);
                if (b.Contains(pPos + Vector3.up * 0.9f))
                {
                    return true;
                }
            }

            return false;
        }

        public void Toggle()
        {
            EnsureInitialized();
            if (IsOpen && IsPlayerBlockingDoorway())
            {
                LastCloseBlockedByPlayer = true;
                return;
            }
            LastCloseBlockedByPlayer = false;

            if (isGaragePanel && transform.parent != null)
            {
                bool nextState = !IsOpen;
                InteractiveDoor[] siblings = transform.parent.GetComponentsInChildren<InteractiveDoor>(true);
                for (int i = 0; i < siblings.Length; i++)
                {
                    if (siblings[i].gameObject.name.Contains("Garaje_Porton"))
                    {
                        siblings[i].SetOpen(nextState, false);
                    }
                }
                return;
            }
            SetOpen(!IsOpen, false);
        }

        public void SetOpen(bool open, bool immediate = false)
        {
            EnsureInitialized();
            if (!open && IsOpen && IsPlayerBlockingDoorway())
            {
                LastCloseBlockedByPlayer = true;
                return;
            }
            LastCloseBlockedByPlayer = false;
            IsOpen = open;
            if (immediate)
            {
                currentProgress = open ? 1f : 0f;
                if (doorCollider != null)
                {
                    doorCollider.isTrigger = false;
                }
                ApplyProgress();
                Physics.SyncTransforms();
            }
        }

        private void ApplyProgress()
        {
            transform.localPosition = Vector3.Lerp(closedLocalPosition, openLocalPosition, currentProgress);
            transform.localRotation = Quaternion.Slerp(closedRotation, openRotation, currentProgress);
        }
    }
}
