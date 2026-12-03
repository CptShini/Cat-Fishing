using System.Collections.Generic;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using UnityEngine;

namespace Assets.Scripts.Aquarium
{
    public class EntertainmentManager : DataPersistenceObject
    {
        protected override void Load(GameData data) => 
            CrowdPopulator.Instance.InitializeCrowd(data.CrowdHistory[0]);

        protected override void Save(ref GameData data)
        {
            const float duplicateFalloff = 0.6f;
            
            float totalBonus = 0f;
            Dictionary<string, int> furnitureCount = new();
            
            var furniture = FindObjectsByType<PlacedFurniture>(FindObjectsSortMode.None);
            foreach (PlacedFurniture pf in furniture)
            {
                string id = pf.ItemSO.itemID;
                int bonus = pf.EntertainmentPercentBonus;

                furnitureCount.TryGetValue(id, out int previousCount);
                
                float effectiveness = Mathf.Pow(duplicateFalloff, previousCount);
                totalBonus += bonus * effectiveness;
                
                furnitureCount[id] = previousCount + 1;
            }
            
            data.DecorationEntertainmentPercentBonus = totalBonus;
        }
    }
}