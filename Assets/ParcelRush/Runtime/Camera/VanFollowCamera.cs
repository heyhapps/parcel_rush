using UnityEngine;

namespace ParcelRush.Camera
{
    public sealed class VanFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 10f, -9f);
        [SerializeField, Min(0f)] private float lookAhead = 4f;
        [SerializeField, Min(0f)] private float followSpeed = 5f;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            var desiredPosition = target.position + offset;
            var blend = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, blend);
            transform.LookAt(target.position + Vector3.forward * lookAhead);
        }
    }
}
