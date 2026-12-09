using Assets.Scripts.Aquarium.Domain;
using Assets.Scripts.Aquarium.FishTanks.FishInventory;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.Aquarium.FishTanks
{
    public class FishTankUIDropZone : MonoBehaviour, IDropHandler
    {
        public void OnDrop(PointerEventData eventData)
        {
            TankFish fish = FishInventorySlot.DraggedFish;
            if (fish == null) return;

            if (!FishTankUIController.Instance.AddFish(fish, eventData.position))
                return;
            
            FishCollectionManager.Instance.Remove(fish);
        }
    }
}