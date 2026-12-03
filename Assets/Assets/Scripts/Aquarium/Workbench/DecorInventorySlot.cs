using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts.Aquarium.Domain;

public class DecorInventorySlot : MonoBehaviour
{
    public ItemSO ItemSO;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text countText;

    [SerializeField] private PlacementController placementController;

    public int count = 1;

    public Guid InstanceID { get; private set; }
    public TankDTO SavedTankData { get; private set; }

    public void Setup(ItemSO itemSO, PlacementController controller, Guid savedInstanceID)
    {
        ItemSO = itemSO;
        placementController = controller;
        count = 1;
        InstanceID = savedInstanceID == Guid.Empty
            ? Guid.NewGuid()
            : savedInstanceID;

        UpdateUI();
    }

    public void SetupTank(ItemSO itemSO, PlacementController controller, Tank tank)
    {
        ItemSO = itemSO;
        placementController = controller;
        count = 1;

        InstanceID = tank.Id;
        SavedTankData = new(tank);

        UpdateUI();
    }

    public void LoadTankData(Guid instanceID, TankDTO tankData)
    {
        InstanceID = instanceID;
        SavedTankData = tankData;
    }

    public void OnSlotClicked()
    {
        if (ItemSO == null)
            return;

        placementController.SelectItem(this);
    }
    
    public void UpdateUI()
    {
        if (ItemSO != null)
        {
            icon.sprite = ItemSO.itemIcon;
            icon.gameObject.SetActive(true);
            nameText.text = ItemSO.itemName;
            nameText.gameObject.SetActive(true);

            // count counter for floor tiles, hidden for other items
            bool showCount = ItemSO.itemType == ItemType.FloorTile;

            countText.gameObject.SetActive(showCount);

            if (showCount)
                countText.text = "x" + count;
        }
        else
        {
            icon.gameObject.SetActive(false);
            nameText.gameObject.SetActive(false);
            countText.gameObject.SetActive(false);
        }
    }
}