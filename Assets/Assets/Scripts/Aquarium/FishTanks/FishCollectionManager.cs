using System;
using System.Collections.Generic;
using Assets.Scripts.Aquarium.Domain;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using Assets.Scripts.Fishies.Domain;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Aquarium.FishTanks
{
    public class FishCollectionManager : DataPersistenceObject
    {
        public static FishCollectionManager Instance { get; private set; }
    
        public readonly UnityEvent CollectionChanged = new();

        public IReadOnlyDictionary<Guid, TankFish> CollectedFish => _collectedFish;
        private Dictionary<Guid, TankFish> _collectedFish = new();

        private bool _shouldClear;
    
        [SerializeField] private FishSpeciesDatabase fishSpeciesDatabase;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Add(TankFish fish)
        {
            _collectedFish.Add(fish.Fish.Id, fish);
            CollectionChanged.Invoke();
        }

        public void AddRange(IReadOnlyList<TankFish> fishes)
        {
            if (fishes.Count == 0)
                return;
            
            foreach (TankFish fish in fishes)
            {
                _collectedFish.Add(fish.Fish.Id, fish);
            }
            
            CollectionChanged.Invoke();
        }

        public bool Remove(TankFish fish)
        {
            bool collectedFish = _collectedFish.ContainsKey(fish.Fish.Id);
            if (!collectedFish) return false;
        
            _collectedFish.Remove(fish.Fish.Id);
            CollectionChanged.Invoke();

            return true;
        }
        
        public void ShouldClear() => _shouldClear = true;
        
        protected override void Load(GameData data)
        {
            _collectedFish = data.Collection.ToDictionary(dto => new TankFish(dto, fishSpeciesDatabase));
            CollectionChanged.Invoke();
        }

        protected override void Save(ref GameData data)
        {
            if (_shouldClear)
                data.Collection.Clear();
            else
                data.Collection = _collectedFish.ToSerializableDictionary(tf => new TankFishDTO(tf));
        }
    }
}