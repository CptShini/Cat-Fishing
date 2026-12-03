using System;
using UnityEngine;
using Assets.Scripts.Aquarium.Domain;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using Assets.Scripts.Helpers;

public class DecorInventoryManager : DataPersistenceObject
{
    [SerializeField] private ItemDatabase itemDatabase;
    
    [Header("Inventory")]
    [SerializeField] private DecorInventorySlot slotPrefab;
    [SerializeField] private Transform inventoryContent;

    [Header("Placement")]
    [SerializeField] private PlacementController placementController;
    
    public bool AddItem(ItemSO itemSO, Guid instanceID)
    {
        // if the item is a floor tile, check if it already exists in the inventory and increment the count
        if (itemSO.itemType == ItemType.FloorTile)
        {
            foreach (Transform child in inventoryContent)
            {
                DecorInventorySlot slot = child.GetComponent<DecorInventorySlot>();

                if (slot.ItemSO != itemSO) continue;
                
                slot.count++;
                slot.UpdateUI();
                return true;
            }
        }

        DecorInventorySlot newSlot = Instantiate(slotPrefab, inventoryContent);

        newSlot.Setup(itemSO, placementController, instanceID);

        return true;
    }

    public bool AddTank(ItemSO itemSO, Tank tank)
    {
        DecorInventorySlot newSlot = Instantiate(slotPrefab, inventoryContent);

        newSlot.SetupTank(itemSO, placementController, tank);

        return true;
    }

    public void RemoveItem(ItemSO itemSO)
    {
        foreach (Transform child in inventoryContent)
        {
            DecorInventorySlot slot = child.GetComponent<DecorInventorySlot>();

            if (!slot || slot.ItemSO != itemSO)
                continue;

            if (itemSO.itemType == ItemType.FloorTile)
            {
                slot.count--;

                if (slot.count > 0)
                {
                    slot.UpdateUI();
                    return;
                }
            }

            Destroy(slot.gameObject);

            return;
        }
    }
    
    public bool RemoveItem(DecorInventorySlot slot)
    {
        if (!slot || !slot.ItemSO)
            return false;

        if (slot.ItemSO.itemType == ItemType.FloorTile && slot.count > 1)
        {
            slot.count--;
            slot.UpdateUI();
            return true;
        }
        
        slot.count = 0;
        slot.UpdateUI();
        Destroy(slot.gameObject);
        return true;
    }

    public void OnSlotClicked(DecorInventorySlot slot)
    {
        placementController.SelectItem(slot);
    }
    
    // check if the inventory has a specific item
    public bool HasItem(ItemSO itemSO)
    {
        foreach (Transform child in inventoryContent)
        {
            DecorInventorySlot slot =child.GetComponent<DecorInventorySlot>();
            if (slot.ItemSO == itemSO && slot.count > 0)
                return true;
        }

        return false;
    }

    protected override void Load(GameData data)
    {
        foreach (Transform child in inventoryContent)
            Destroy(child.gameObject);

        foreach (InventoryItemDTO savedItem in data.Decoration.inventory)
        {
            ItemSO item = itemDatabase[savedItem.itemID];
            if (!item) continue;

            DecorInventorySlot newSlot = Instantiate(slotPrefab, inventoryContent);

            Guid savedInstanceID = savedItem.instanceID.TryParseGuid();
            newSlot.Setup(item, placementController, savedInstanceID);
            newSlot.count = savedItem.count;

            if (savedItem.tankData != null) 
                newSlot.LoadTankData(savedInstanceID, savedItem.tankData);

            newSlot.UpdateUI();
        }
    }

    protected override void Save(ref GameData data)
    {
        data.Decoration.inventory.Clear();
        foreach (Transform child in inventoryContent)
        {
            DecorInventorySlot slot = child.GetComponent<DecorInventorySlot>();
            if (!slot || !slot.ItemSO) continue;

            data.Decoration.inventory.Add(new()
            {
                itemID = slot.ItemSO.itemID,
                count = slot.count,
                instanceID = slot.InstanceID.ToString(),
                tankData = slot.SavedTankData
            });
        }
    }
}