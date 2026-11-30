using Assets.Scripts.Data.Domain.TankDecor;
using Assets.Scripts.Diving.DivingInventory;
using UnityEngine;


namespace Assets.Scripts.Diving.TankDecor
{
    public class TankDecorPickUp : MonoBehaviour, IInteractable
    {
        private TankDecoration _tankDecoration;
        
        public void Init(TankDecoration tankDecoration)
        {
            _tankDecoration = tankDecoration;
            name = tankDecoration.Type.Name;
            GetComponent<SpriteRenderer>().sprite = tankDecoration.Type.Icon;
        }

        public bool CanInteract() => true;

        public void Interact()
        {
            TankDecorCollecible col = new(_tankDecoration);
            if (!DivingInventory.DivingInventory.Instance.CanAdd(col)) // Checks if putting in inventory is successful
            {
                return;
            }
            DivingInventory.DivingInventory.Instance.Add(col);
            Destroy(gameObject);
        }

    }
}