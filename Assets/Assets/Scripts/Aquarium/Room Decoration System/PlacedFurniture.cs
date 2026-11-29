using System;
using Assets.Scripts.Helpers;
using UnityEngine;

[DisallowMultipleComponent]
public class PlacedFurniture : MonoBehaviour
{
    [field: SerializeField, Min(1)]
    public Vector2Int Size { get; private set; } = Vector2Int.one;
    
    [field: SerializeField]
    public bool BlocksPlacement { get; private set; } = true;
    
    [field: SerializeField, Min(0)]
    public int EntertainmentPercentBonus { get; private set; }
    
    public ItemSO ItemSO { get; private set; }
    public Guid InstanceID { get; private set; }
    public Vector3Int Origin { get; private set; }

    public void Initialize(ItemSO item, Vector3Int cell, Guid savedInstanceID)
    {
        ItemSO = item;
        Origin = cell;
        InstanceID = savedInstanceID == Guid.Empty
            ? Guid.NewGuid()
            : savedInstanceID;
    }

    public void Initialize(PlacedFurnitureDTO dto, ItemDatabase database)
    {
        ItemSO = database[dto.itemID];
        Origin = new(dto.x, dto.y, 0);
        InstanceID = dto.instanceID.TryParseGuid();
    }
}