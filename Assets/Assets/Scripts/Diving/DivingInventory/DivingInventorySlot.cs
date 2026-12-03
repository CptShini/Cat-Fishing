using Assets.Scripts.Helpers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Diving.DivingInventory
{
    [RequireComponent(typeof(Button))]
    public class DivingInventorySlot : MonoBehaviour
    {
        private Collectible _collectible;

        [SerializeField] private Image image;
        [SerializeField] private TextMeshProUGUI text;
        
        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(() => { DivingInventory.Instance.Drag(this); });
            if (_collectible == null) return;
            
            text.text = $"{_collectible.Weight.ToEVString()} KG";
        }

        public void Setup(Collectible collectible)
        {
            _collectible = collectible;
            image.sprite = collectible.Sprite;
        }
    }
}