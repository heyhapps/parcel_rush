using UnityEngine;
using UnityEngine.InputSystem;

namespace ParcelRush.Vehicle
{
    [RequireComponent(typeof(DeliveryVan))]
    public sealed class DriveInput : MonoBehaviour
    {
        [SerializeField, Range(0.1f, 0.5f)] private float brakeZoneHeight = 0.28f;
        [SerializeField, Range(0.05f, 0.5f)] private float fullSteerDragWidth = 0.18f;

        private DeliveryVan van;
        private bool mouseSteering;
        private float mouseStartX;
        private int steeringTouchId = -1;
        private float touchStartX;

        private void Awake()
        {
            van = GetComponent<DeliveryVan>();
        }

        private void Update()
        {
            var steering = ReadKeyboardSteering();
            var braking = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;

            ReadMouse(ref steering, ref braking);
            ReadTouches(ref steering, ref braking);

            van.SetSteering(steering);
            van.SetBraking(braking);
        }

        private static float ReadKeyboardSteering()
        {
            if (Keyboard.current == null)
            {
                return 0f;
            }

            var right = Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed;
            var left = Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed;
            return (right ? 1f : 0f) - (left ? 1f : 0f);
        }

        private void ReadMouse(ref float steering, ref bool braking)
        {
            if (Mouse.current == null)
            {
                return;
            }

            var mouse = Mouse.current;
            if (mouse.leftButton.wasPressedThisFrame)
            {
                mouseSteering = mouse.position.ReadValue().y > Screen.height * brakeZoneHeight;
                mouseStartX = mouse.position.ReadValue().x;
            }

            if (!mouse.leftButton.isPressed)
            {
                mouseSteering = false;
                return;
            }

            if (mouseSteering)
            {
                steering = DragSteering(mouse.position.ReadValue().x - mouseStartX);
            }
            else
            {
                braking = true;
            }
        }

        private void ReadTouches(ref float steering, ref bool braking)
        {
            if (Touchscreen.current == null)
            {
                return;
            }

            var steeringTouchFound = false;
            foreach (var touch in Touchscreen.current.touches)
            {
                if (!touch.press.isPressed)
                {
                    continue;
                }

                var position = touch.position.ReadValue();
                var touchId = touch.touchId.ReadValue();

                if (touchId == steeringTouchId)
                {
                    steering = DragSteering(position.x - touchStartX);
                    steeringTouchFound = true;
                }
                else if (position.y <= Screen.height * brakeZoneHeight)
                {
                    braking = true;
                }
                else if (steeringTouchId < 0)
                {
                    steeringTouchId = touchId;
                    touchStartX = position.x;
                    steeringTouchFound = true;
                }
            }

            if (!steeringTouchFound)
            {
                steeringTouchId = -1;
            }
        }

        private float DragSteering(float distance)
        {
            return Mathf.Clamp(distance / (Screen.width * fullSteerDragWidth), -1f, 1f);
        }
    }
}
