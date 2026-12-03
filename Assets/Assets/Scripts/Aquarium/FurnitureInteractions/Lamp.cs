using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using UnityEngine;

namespace Assets.Scripts.Aquarium.FurnitureInteractions
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(PlacedFurniture))]
    public class Lamp : DataPersistenceObject, IInteractable
    {
        [SerializeField] private Sprite lampOn, lampOff;
        
        private bool _enabled = true;
        
        private SpriteRenderer _renderer;
        private PlacedFurniture _placedFurniture;
        private string _lampId;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _placedFurniture = GetComponent<PlacedFurniture>();
        }
        
        private void Start() => _lampId = _placedFurniture.InstanceID.ToString();

        public bool CanInteract() => true;
        
        public void Interact()
        {
            _enabled = !_enabled;
            UpdateSprite();
        }
        
        private void UpdateSprite() => _renderer.sprite = _enabled ? lampOn : lampOff;
        
        protected override void Load(GameData data)
        {
            _lampId = _placedFurniture.InstanceID.ToString();
            if (!data.LampStates.TryGetValue(_lampId, out bool isLampOn)) return;
            
            _enabled = isLampOn;
            UpdateSprite();
        }

        protected override void Save(ref GameData data) => data.LampStates[_lampId] = _enabled;
    }
}