using System;
using System.Collections.Generic;
using Assets.Scripts.Aquarium.Domain;
using Assets.Scripts.Fishies;
using UnityEngine;
using Range = Assets.Scripts.Helpers.Range;

namespace Assets.Scripts.Aquarium.FishTanks
{
    public class FishTankSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject fishPrefab;
        [SerializeField] private Range spawnPosRangeX;
        [SerializeField] private Range spawnPosRangeY;
        
        private readonly Dictionary<Guid, GameObject> _fishes = new();

        public bool SpawnFish(TankFish fish)
        {
            float x = transform.position.x + spawnPosRangeX.Random();
            float y = transform.position.y + spawnPosRangeY.Random();
            Vector2 spawnPos = new(x, y);
            return SpawnFish(fish, spawnPos);
        }
        
        public bool SpawnFish(TankFish fish, Vector2 spawnPos)
        {
            if (_fishes.ContainsKey(fish.Fish.Id))
                return false;
            
            GameObject fishObject = Instantiate(fishPrefab, spawnPos, Quaternion.identity, transform);
            
            AquariumFish aquariumFish = fishObject.GetComponent<AquariumFish>();
            aquariumFish.Init(fish);
            
            _fishes.Add(fish.Fish.Id, fishObject);
            return true;
        }

        public bool RemoveFish(TankFish fish)
        {
            if (!_fishes.Remove(fish.Fish.Id, out GameObject fishObject))
                return false;

            Destroy(fishObject);
            
            return true;
        }
        
        public void Clear()
        {
            foreach (GameObject fishObject in _fishes.Values)
            {
                Destroy(fishObject);
            }
            
            _fishes.Clear();
        }

        public bool OutsideBounds(Vector2 pos) => OutsideBoundsLocal(pos - (Vector2)transform.position);
        private bool OutsideBoundsLocal(Vector2 pos) =>
            pos.x < spawnPosRangeX.Min ||
            pos.x > spawnPosRangeX.Max ||
            pos.y < spawnPosRangeY.Min ||
            pos.y > spawnPosRangeY.Max;
    }
}