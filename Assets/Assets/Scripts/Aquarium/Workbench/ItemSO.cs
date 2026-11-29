using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "ScriptableObjects/Items/ItemSO")]
public class ItemSO : ScriptableObject
{
    [Header("Identity")]
    public string itemID;
    public string itemName;

    [Header("Inventory")]
    public Sprite itemIcon;

    [Header("World Prefab")]
    public GameObject prefab;

    [Header("Category")]
    public ItemType itemType = ItemType.Furniture;
}

public enum ItemType
{
    Furniture,
    FloorTile,
    FishTank
}