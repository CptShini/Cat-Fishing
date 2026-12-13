using System.IO;
using Assets.Scripts.Aquarium.Domain;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Domain.TankDecor;
using Assets.Scripts.Data.Persistence;
using Assets.Scripts.Fishies.Domain;
using UnityEngine;

namespace Assets.Scripts.Aquarium.FishTanks
{
    [RequireComponent(typeof(PlacedFurniture))]
    public class FishTank : DataPersistenceObject, IInteractable, IDayAware
    {
        public Tank Tank { get; private set; }
        [field: SerializeField] public FishTankDefinitionSO Definition { get; private set; }
        
        [SerializeField] private FishSpeciesDatabase fishSpeciesDatabase;
        [SerializeField] private TankDecorationTypeDatabase tankDecorationTypeDatabase;
        
        [SerializeField] private GameObject exclamationImage;
        [SerializeField, Min(0f)] private float dirtinessWarningThreshold = 3f;
        
        private PlacedFurniture _placedFurniture;
        private string _tankId;
        
        private void Awake() => _placedFurniture = GetComponent<PlacedFurniture>();
        
        private void Start()
        {
            EnsureTank();
            UpdateDirtinessWarning();
        }

        // Tank stays null when Load found no saved data for this tank; callers may run
        // before Start (e.g. DayManager.DayStarted), so initialize on demand instead.
        private void EnsureTank()
        {
            _tankId = _placedFurniture.InstanceID.ToString();
            Tank ??= new(_placedFurniture.InstanceID, Definition.tankName, Definition.GetCapacity(1), Definition.decorCapacity);
        }

        public void RestoreTank(TankDTO tankDTO)
        {
            Tank = new(tankDTO, fishSpeciesDatabase, tankDecorationTypeDatabase);
            UpdateDirtinessWarning();
        }
        
        public bool CanInteract() => true;

        public void Interact() => FishTankUIController.Instance.Open(this);

        public void DayStarted()
        {
            EnsureTank();
            Tank.DayStarted();
            UpdateDirtinessWarning();
        }

        public void UpdateDirtinessWarning() => 
            exclamationImage.SetActive(Tank.Dirtiness >= dirtinessWarningThreshold);

        protected override void Load(GameData data)
        {
            _tankId = _placedFurniture.InstanceID.ToString();
            if (!data.Tanks.TryGetValue(_tankId, out TankDTO savedTank)) return;

            Tank = new(savedTank, fishSpeciesDatabase, tankDecorationTypeDatabase);
        }

        protected override void Save(ref GameData data)
        {
            data.Tanks[_tankId] = new(Tank);
        }
    }
}
