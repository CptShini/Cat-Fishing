using System;
using Assets.Scripts.Aquarium.Room_Decoration_System;
using Assets.Scripts.Helpers;
using UnityEngine;

[DisallowMultipleComponent]
public class PlacedFurniture : Furniture
{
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