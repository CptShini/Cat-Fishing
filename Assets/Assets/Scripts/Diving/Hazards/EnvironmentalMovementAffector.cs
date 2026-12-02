using UnityEngine;

namespace Assets.Scripts.Diving.Hazards
{
    public abstract class EnvironmentalMovementAffector : MonoBehaviour
    {
        protected Vector2 _direction;
        [SerializeField] private int power;

        public Vector2 Velocity => _direction.normalized * power;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var movements = other.attachedRigidbody.GetComponents<IEnvironmentAffectedMovement>();
            if (movements.Length == 0) return;
            
            foreach (IEnvironmentAffectedMovement movement in movements)
            {
                movement.AddAffector(this);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var movements = other.attachedRigidbody.GetComponents<IEnvironmentAffectedMovement>();
            if (movements.Length == 0) return;
            
            foreach (IEnvironmentAffectedMovement movement in movements)
            {
                movement.RemoveAffector(this);
            }
        }

    }
}
