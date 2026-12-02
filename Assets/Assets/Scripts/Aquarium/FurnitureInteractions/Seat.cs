using UnityEngine;

namespace Assets.Scripts.Aquarium.FurnitureInteractions
{
    public class Seat : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject cat;

        private bool _sitting;
        private Vector2 _playerPos;
        
        public bool CanInteract() => true;
        
        public void Interact()
        {
            PlayerMovementAquarium.Instance.ToggleMovement();

            _sitting = !_sitting;
            if (_sitting)
                Sit();
            else
                StandUp();
        }

        private void Sit()
        {
            _playerPos = PlayerMovementAquarium.Instance.transform.position;
            cat.SetActive(true);
            
            PlayerMovementAquarium.Instance.MoveTo(transform.position);
        }

        private void StandUp()
        {
            cat.SetActive(false);
            
            PlayerMovementAquarium.Instance.MoveTo(_playerPos);
        }
    }
}