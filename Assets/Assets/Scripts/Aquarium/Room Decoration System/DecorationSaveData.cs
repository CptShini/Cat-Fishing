using System;
using System.Collections.Generic;
using Assets.Scripts.Aquarium.Domain;

[Serializable]
public class DecorationSaveData
{
    public List<PlacedFurnitureDTO> placedFurniture = new();
    public List<FixedFurnitureDTO> fixedFurniture = new();
    public List<InventoryItemDTO> inventory = new()
    {
        new()
        {
            instanceID = Guid.Empty.ToString(),
            itemID = "small_fish_tank",
            count = 1
        },
        new()
        {
            instanceID = Guid.Empty.ToString(),
            itemID = "small_fish_tank",
            count = 1
        }
    };

    public BaseFloorSaveData baseFloor = new();
    public AdditionalFloorSaveData additionalFloor = new();

    public List<string> purchasedItemIDs = new();

}   
[Serializable]
public class BaseFloorSaveData
{
    public string itemID = "floor_tile";
    public int x = 3 * -2;
    public int y = 3 * 0;
    public int width = 3 * 4;
    public int height = 3 * 3;
}

[Serializable]
public class AdditionalFloorSaveData
{
    public int x;
    public int y;
    public int width;
    public int height;

    public List<int> tiles = new();
}

[Serializable]
public class PlacedFurnitureDTO
{
    public string itemID;
    public string instanceID;

    public int x;
    public int y;

    public PlacedFurnitureDTO(PlacedFurniture placedFurniture)
    {
        itemID = placedFurniture.ItemSO.itemID;
        instanceID = placedFurniture.InstanceID.ToString();
        x = placedFurniture.Origin.x;
        y = placedFurniture.Origin.y;
    }
}

[Serializable]
public class FixedFurnitureDTO
{
    public string furnitureID;

    public float x;
    public float y;
}

[Serializable]
public class InventoryItemDTO
{
    public string itemID;
    public int count;
    public string instanceID;
    public TankDTO tankData;
}