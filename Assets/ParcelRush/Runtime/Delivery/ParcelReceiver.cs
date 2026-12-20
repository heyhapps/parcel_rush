using UnityEngine;

namespace ParcelRush.Delivery
{
    [RequireComponent(typeof(Collider))]
    public sealed class ParcelReceiver : MonoBehaviour
    {
        [SerializeField] private Rigidbody cargo;
        [SerializeField] private Collider landingSurface;
        [SerializeField] private Color deliveredColor = new Color(0.25f, 0.9f, 0.45f);

        private Renderer targetRenderer;
        private bool delivered;

        private void Awake()
        {
            targetRenderer = landingSurface.GetComponent<Renderer>();
        }

        private void OnTriggerStay(Collider other)
        {
            if (delivered || other.attachedRigidbody != cargo)
            {
                return;
            }

            var surface = landingSurface.bounds;
            var parcel = other.bounds;
            var velocity = cargo.linearVelocity;
            var horizontalSpeedSquared = new Vector2(velocity.x, velocity.z).sqrMagnitude;

            if (parcel.min.y > surface.max.y + 0.08f
                || parcel.center.x > surface.max.x - 0.15f
                || parcel.center.x < surface.min.x + 0.15f
                || parcel.center.z > surface.max.z - 0.15f
                || parcel.center.z < surface.min.z + 0.15f
                || horizontalSpeedSquared > 2.25f
                || Mathf.Abs(velocity.y) > 0.5f
                || cargo.angularVelocity.sqrMagnitude > 4f)
            {
                return;
            }

            delivered = true;
            targetRenderer.material.color = deliveredColor;
            Debug.Log("Parcel delivered");
        }
    }
}
