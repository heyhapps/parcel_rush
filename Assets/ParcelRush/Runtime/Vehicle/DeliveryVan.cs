using UnityEngine;

namespace ParcelRush.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DeliveryVan : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float cruiseSpeed = 7f;
        [SerializeField, Min(0f)] private float acceleration = 3f;
        [SerializeField, Min(0f)] private float brakeDeceleration = 14f;
        [SerializeField, Min(0f)] private float lateralSpeed = 8f;
        [SerializeField, Min(0f)] private float lateralAcceleration = 80f;
        [SerializeField, Min(0f)] private float turnSpeed = 160f;
        [SerializeField, Range(0f, 45f)] private float maxYaw = 0f;
        [SerializeField] private float leftRoadLimit = -2.8f;
        [SerializeField] private float rightRoadLimit = 2.8f;

        private Rigidbody body;
        private bool braking;
        private float steering;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void SetBraking(bool pressed)
        {
            braking = pressed;
        }

        public void SetSteering(float amount)
        {
            steering = Mathf.Clamp(amount, -1f, 1f);
        }

        private void FixedUpdate()
        {
            var currentSpeed = body.linearVelocity.z;
            var targetSpeed = braking ? 0f : cruiseSpeed;
            var changeRate = braking ? brakeDeceleration : acceleration;
            var nextSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, changeRate * Time.fixedDeltaTime);
            var targetLateralSpeed = steering * lateralSpeed;
            var nextLateralSpeed = Mathf.MoveTowards(body.linearVelocity.x, targetLateralSpeed, lateralAcceleration * Time.fixedDeltaTime);

            if ((body.position.x <= leftRoadLimit && nextLateralSpeed < 0f)
                || (body.position.x >= rightRoadLimit && nextLateralSpeed > 0f))
            {
                nextLateralSpeed = 0f;
            }

            body.linearVelocity = new Vector3(nextLateralSpeed, 0f, nextSpeed);

            var yaw = Mathf.Clamp(Mathf.Atan2(nextLateralSpeed, Mathf.Max(nextSpeed, 0.01f)) * Mathf.Rad2Deg, -maxYaw, maxYaw);
            var targetRotation = Quaternion.Euler(0f, yaw, 0f);
            body.MoveRotation(Quaternion.RotateTowards(body.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        }
    }
}
