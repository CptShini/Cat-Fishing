using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item Database", menuName = "ScriptableObjects/Items/Item Database")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private ItemSO[] items;
    
    public ItemSO this[string id] =>
        items
            .ToDictionary(i => i.itemID)
            .TryGetValue(id, out ItemSO item)
            ? item 
            : throw new KeyNotFoundException($"Unknown item ID: {id}");
}