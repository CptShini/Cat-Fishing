using System.Linq;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using UnityEngine;

namespace Assets.Scripts.Aquarium
{
    public class EntertainmentManager : DataPersistenceObject
    {
        protected override void Load(GameData data) => 
            CrowdPopulator.Instance.InitializeCrowd(data.CrowdHistory[0]);

        protected override void Save(ref GameData data) =>
            data.DecorationEntertainmentPercentBonus = 
                FindObjectsByType<PlacedFurniture>(FindObjectsSortMode.None)
                    .Sum(pf => pf.EntertainmentPercentBonus);
    }
}