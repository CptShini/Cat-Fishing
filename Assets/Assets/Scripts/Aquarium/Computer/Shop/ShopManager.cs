using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;

public class ShopManager : DataPersistenceObject
{
    [SerializeField] private ItemDatabase itemDatabase;
    
    [Header("Shop Settings")]
    [SerializeField] private ShopSlot shopSlotPrefab;
    [SerializeField] private Transform shopContent;

    [Header("Inventory")]
    [SerializeField] private DecorInventoryManager inventoryManager;

    private HashSet<ItemSO> purchasedItems = new();

    private readonly List<ShopSlot> spawnedSlots = new();

    public bool IsPurchased(ItemSO itemSO) => 
        itemSO != null && purchasedItems.Contains(itemSO);

    public void PopulateShopItems(List<ShopItems> shopItems)
    {
        // remove any existing slots before populating new ones
        foreach (ShopSlot slot in spawnedSlots.Where(slot => slot))
        {
            Destroy(slot.gameObject);
        }
        spawnedSlots.Clear();

        // generate slots based on the number of ShopItems
        foreach (ShopItems shopItem in shopItems)
        {
            if (shopItem == null || shopItem.itemSO == null)
                continue;

            ShopSlot newSlot = Instantiate(shopSlotPrefab, shopContent);

            newSlot.Initialize(shopItem.itemSO, shopItem.price, this);

            spawnedSlots.Add(newSlot);
        }
    }

    public void TryBuyItem(ItemSO itemSO, int price)
    {
        /*if (itemSO.itemType == ItemType.Furniture && IsPurchased(itemSO))
        {
            Debug.Log("Already purchased: " + itemSO.itemName);
            SFXManager.Instance.Play(SFXId.AlreadyPurchased);
            return;
        }*/

        if (!GoldManager.Instance.SpendGold(price))
            return;

        inventoryManager.AddItem(itemSO, Guid.Empty);
        
        /*if (itemSO.itemType == ItemType.Furniture)
            purchasedItems.Add(itemSO);*/
        
        RefreshShopSlots();
    }

    private void RefreshShopSlots()
    {
        foreach (ShopSlot slot in spawnedSlots.Where(slot => slot.gameObject.activeSelf))
        {
            slot.UpdatePurchasedState();
        }
    }

    protected override void Load(GameData data)
    {
        purchasedItems = data.Decoration.purchasedItemIDs
            .Select(itemID => itemDatabase[itemID])
            .Where(item => item && item.itemType != ItemType.FloorTile)
            .ToHashSet();

        foreach (ShopSlot slot in spawnedSlots.Where(slot => slot))
        {
            slot.UpdatePurchasedState();
        }
    }

    protected override void Save(ref GameData data)
    {
        data.Decoration.purchasedItemIDs = purchasedItems
            .Where(item => item && item.itemType != ItemType.FloorTile)
            .Select(item => item.itemID)
            .ToList();
    }
}

[System.Serializable]
public class ShopItems
{
    public ItemSO itemSO;
    public int price;
}