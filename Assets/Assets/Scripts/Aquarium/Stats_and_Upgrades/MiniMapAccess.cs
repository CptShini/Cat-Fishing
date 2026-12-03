using UnityEngine;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Domain.Upgrades;
using Assets.Scripts.Data.Persistence;

public class MiniMapAccess : DataPersistenceObject
{
    [SerializeField] private GameObject canvasMiniMap;

    protected override void Load(GameData data)
    {
        bool isPurchased = false;
        if (data.OneTimeUpgrades.TryGetValue(OneTimeUpgrade.Minimap, out bool hasMinimap))
        {
            isPurchased = hasMinimap;
        }
        
        canvasMiniMap.SetActive(isPurchased);
    }
}