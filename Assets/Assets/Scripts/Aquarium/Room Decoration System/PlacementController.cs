using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Audio.SFX;
using UnityEngine.Events;
using Assets.Scripts.Aquarium.FishTanks;
using Assets.Scripts.Aquarium.Domain;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;

public class PlacementController : DataPersistenceObject
{
    public static PlacementController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private RoomGrid roomGrid;
    [SerializeField] private DecorInventoryManager inventory;
    [SerializeField] private Transform placedFurnitureRoot;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private DecorationGridVisuals gridVisuals;
    [SerializeField] private RoomCameraZoom roomCameraZoom;
    [SerializeField] private ItemDatabase itemDatabase;

    [Header("Fixed Furniture")]
    private RoomFixedFurniture selectedFixedFurniture;
    private Vector3 fixedFurnitureOriginalPosition;
    private Vector3Int fixedFurnitureOriginalOrigin;

    private Collider2D[] fixedFurnitureColliders;
    private bool[] fixedFurnitureColliderStates;

    [Header("Preview Colors")]
    [SerializeField] private Color validColor = new(0.3f, 1f, 0.3f, 0.5f);
    [SerializeField] private Color invalidColor = new(1f, 0.3f, 0.3f, 0.5f);

    [Header("Audio Timer CD")]
    [SerializeField] private float wrongPlacementCooldown = 0.5f;
    private float nextWrongPlacementSoundTime;

    private ItemSO selectedItem;
    private DecorInventorySlot selectedSlot;
    private GameObject ghostObject;

    private Vector3Int currentCell;
    private Vector2Int currentSize;

    private bool canPlace;

    public readonly UnityEvent<ItemSO> OnPlaced = new();
    public readonly UnityEvent<ItemSO> OnPickedUp = new();
    public bool IsPlacingItem => selectedItem != null || selectedFixedFurniture != null;

    private bool isDecorationMode;

    private Dictionary<RoomFixedFurniture, Vector3> initialFixedFurniturePositions = new();

    private Guid _selectedInstanceID;
    private TankDTO selectedTankData;
    private bool _iscurrentNotNull;

    private void Start()
    {
        _iscurrentNotNull = EventSystem.current != null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
            
        Instance = this;
        
        var fixedFurniture = FindObjectsByType<RoomFixedFurniture>(FindObjectsSortMode.None);
        foreach (RoomFixedFurniture furniture in fixedFurniture)
        {
            initialFixedFurniturePositions[furniture] = furniture.transform.position;
        }
    }

    public void EnterDecorationMode()
    {
        isDecorationMode = true;
    }

    public void ExitDecorationMode()
    {
        isDecorationMode = false;
        CancelPlacement();
    }

    private void Update()
    {
        if (!isDecorationMode)
            return;

        if (Mouse.current == null)
            return;

        // MOVING FIXED FURNITURE
        if (selectedFixedFurniture)
        {
            UpdateFixedFurniturePosition();

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (EventSystem.current &&
                    EventSystem.current.IsPointerOverGameObject())
                    return;

                TryPlaceFixedFurniture();
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                CancelPlacement();
            }

            return;
        }

        // NO ITEM SELECTED
        if (!selectedItem)
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            
            if (_iscurrentNotNull && EventSystem.current.IsPointerOverGameObject())
                return;

            TryPickUpFurniture();
            return;
        }

        // NORMAL ITEM PLACEMENT
        UpdateGhostPosition();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            TryPlaceItem();
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelPlacement();
        }
    }

    public void SelectItem(DecorInventorySlot slot)
    {
        CancelPlacement();

        if (!slot || !slot.ItemSO)
            return;

        selectedSlot = slot;
        _selectedInstanceID = slot.InstanceID;
        selectedTankData = slot.SavedTankData;

        BeginSelectItem(slot.ItemSO);
    }

    private void BeginSelectItem(ItemSO itemSO)
    {
        if (!itemSO)
            return;

        selectedItem = itemSO;

        if (WorkbenchUIController.Instance)
            WorkbenchUIController.Instance.HideInventory();

        if (itemSO.itemType == ItemType.FloorTile)
        {
            currentSize = Vector2Int.one * 3;
            return;
        }

        PlacedFurniture prefabFurniture = itemSO.prefab.GetComponent<PlacedFurniture>();
        PlacementPreview prefabPreview = itemSO.prefab.GetComponent<PlacementPreview>();
        if (prefabFurniture == null || prefabPreview == null)
        {
            Debug.LogWarning("Furniture prefab is missing!");
            CancelPlacement();
            return;
        }

        currentSize = prefabFurniture.Size;

        // The ghost uses the exact same fully configured prefab as the final object.
        ghostObject = Instantiate(itemSO.prefab, itemSO.prefab.transform.position,
            itemSO.prefab.transform.rotation);
        ghostObject.name = itemSO.prefab.name + "_PlacementPreview";

        PlacementPreview preview = ghostObject.GetComponent<PlacementPreview>();
        preview.BeginPreview(validColor);

        SFXManager.Instance.Play(SFXId.PickUpItem);
    }

    private void TryPickUpFurniture()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        float distanceToCamera = -mainCamera.transform.position.z;
        Vector3 screenPosition = new(mousePosition.x, mousePosition.y, distanceToCamera);
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        var hits = Physics2D.OverlapPointAll(worldPosition);
        foreach (Collider2D hit in hits)
        {
            PlacedFurniture furniture = hit.GetComponentInParent<PlacedFurniture>();

            if (furniture)
            {
                PickUpPlacedFurniture(furniture);
                return;
            }

            RoomFixedFurniture fixedFurniture = hit.GetComponentInParent<RoomFixedFurniture>();
            if (!fixedFurniture) continue;
            
            StartMovingFixedFurniture(fixedFurniture);
            return;
        }
 
        // picking up by checking bounds and not only sprite
        var allFurniture = FindObjectsByType<PlacedFurniture>(FindObjectsSortMode.None);
        foreach (PlacedFurniture furniture in allFurniture)
        {
            Vector3Int origin = furniture.Origin;

            Bounds bounds = new(roomGrid.GetPlacementPosition(origin, furniture.Size),
                new(furniture.Size.x * roomGrid.Grid.cellSize.x, furniture.Size.y * roomGrid.Grid.cellSize.y, 0.1f));

            if (!bounds.Contains(worldPosition)) continue;
            
            PickUpPlacedFurniture(furniture);
            return;
        }
    }

    private void PickUpPlacedFurniture(PlacedFurniture furniture)
    {
        // check if picked up furniture is fish tank
        if (!furniture || !furniture.ItemSO)
            return;

        FishTank fishTank = furniture.GetComponentInChildren<FishTank>(true);

        // Preserve the tank's unique runtime data when transferring it to inventory.
        if (fishTank)
        {
            if (fishTank.Tank == null)
            {
                Debug.LogError($"Placed fish tank '{furniture.ItemSO.itemID}' has no Tank data; pickup was cancelled.", furniture);
                return;
            }

            if (!inventory.AddTank(furniture.ItemSO, fishTank.Tank))
                return;
        }
        else if (!inventory.AddItem(furniture.ItemSO))
        {
            return;
        }

        // The prefab-authored PlacedFurniture component is authoritative.
        if (furniture.BlocksPlacement)
            roomGrid.UnregisterObject(furniture.Origin, furniture.Size);

        gridVisuals.UnregisterPlacedFurniture(furniture);
        OnPickedUp.Invoke(furniture.ItemSO);
        
        Destroy(furniture.gameObject);
    }

    private void UpdateFixedFurniturePosition()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        float distanceToCamera = -mainCamera.transform.position.z;
        Vector3 screenPosition = new(mousePosition.x, mousePosition.y, distanceToCamera);
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);

        currentCell = roomGrid.WorldToCell(worldPosition);

        Vector3 placementPosition = roomGrid.GetPlacementPosition(currentCell, currentSize);

        selectedFixedFurniture.transform.position = placementPosition;

        bool blocksGrid = selectedFixedFurniture.blocksPlacement || selectedFixedFurniture.isDoor;
        canPlace = selectedFixedFurniture.isDoor 
            ? roomGrid.CanPlaceDoor(currentCell, currentSize, blocksGrid) 
            : roomGrid.CanPlace(currentCell, currentSize, blocksGrid);

        gridVisuals.ShowFootprint(currentCell, currentSize, canPlace);
    }

    private void UpdateGhostPosition()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        float distanceToCamera = -mainCamera.transform.position.z;
        Vector3 screenPosition = new(mousePosition.x, mousePosition.y, distanceToCamera);
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
        currentCell = roomGrid.WorldToCell(worldPosition);

        // FLOOR TILE
        if (selectedItem.itemType == ItemType.FloorTile)
        {
            currentCell = roomGrid.SnapFloorOrigin(currentCell);
            canPlace = roomGrid.CanExpandRoom(currentCell, currentSize);
            gridVisuals.ShowFootprint(currentCell, currentSize, canPlace);
            return;
        }

        // FURNITURE
        ghostObject.transform.position = roomGrid.GetPlacementPosition(currentCell, currentSize);
        PlacedFurniture ghostFurniture = ghostObject.GetComponent<PlacedFurniture>();
        canPlace = roomGrid.CanPlace(currentCell, currentSize, ghostFurniture.BlocksPlacement);
        SetGhostColor(canPlace ? validColor : invalidColor);
        gridVisuals.ShowFootprint(currentCell, currentSize, canPlace);
    }

    private void TryPlaceItem()
    {
        if (!canPlace)
        {
            if (Time.time < nextWrongPlacementSoundTime) return;
            
            SFXManager.Instance.Play(SFXId.PlacementWrong);
            nextWrongPlacementSoundTime = Time.time + wrongPlacementCooldown;

            return;
        }

        if (selectedItem.itemType == ItemType.FloorTile)
        {
            bool placed = roomGrid.ExpandRoom(currentCell, currentSize);
            if (!placed) return;

            roomCameraZoom.UpdateZoom();
            ConsumeSelectedInventoryItem();
            OnPlaced.Invoke(selectedItem);

            // Floor items can be placed repeatedly while their stack has quantity.
            if (selectedSlot != null
                ? selectedSlot.count <= 0
                : !inventory.HasItem(selectedItem))
            {
                CancelPlacement();
            }

            return;
        }

        if (!ghostObject)
            return;

        Vector3 placementPosition = roomGrid.GetPlacementPosition(currentCell, currentSize);
        GameObject placedObject = Instantiate(
            selectedItem.prefab,
            placementPosition,
            selectedItem.prefab.transform.rotation,
            placedFurnitureRoot);

        PlacedFurniture furniture = placedObject.GetComponent<PlacedFurniture>();
        if (!furniture)
        {
            Debug.LogError($"Prefab for '{selectedItem.itemID}' is missing PlacedFurniture. Object was not placed.", selectedItem);
            Destroy(placedObject);
            return;
        }

        furniture.Initialize(selectedItem, currentCell, _selectedInstanceID);

        // Restore per-instance tank state after prefab components have initialized.
        if (selectedTankData != null)
        {
            FishTank fishTank = placedObject.GetComponentInChildren<FishTank>(true);
            if (!fishTank)
            {
                Debug.LogError($"Inventory entry '{selectedItem.itemID}' contains tank data, but its prefab has no FishTank component.", placedObject);
                Destroy(placedObject);
                return;
            }

            if (_selectedInstanceID != Guid.Empty)
                fishTank.RestoreTank(selectedTankData);
        }

        gridVisuals.RegisterPlacedFurniture(furniture);

        if (furniture.BlocksPlacement)
            roomGrid.RegisterObject(currentCell, furniture.Size);

        ConsumeSelectedInventoryItem();
        OnPlaced.Invoke(selectedItem);
        SFXManager.Instance.Play(SFXId.PlacementSuccess);

        CancelPlacement();
    }

    private void ConsumeSelectedInventoryItem()
    {
        if (selectedSlot != null)
            inventory.RemoveItem(selectedSlot);
        else if (selectedItem != null)
            inventory.RemoveItem(selectedItem);
    }

    private void TryPlaceFixedFurniture()
    {
        if (!canPlace)
            return;

        RoomFixedFurniture furniture = selectedFixedFurniture;

        if (furniture.blocksPlacement || furniture.isDoor)
        {
            roomGrid.RegisterObject(currentCell, currentSize);
        }

        RestoreFixedFurnitureColliders();

        gridVisuals.RegisterFixedFurniture(furniture, currentCell);

        selectedFixedFurniture = null;

        gridVisuals.HideFootprint();
    }

    private void RestoreFixedFurnitureColliders()
    {
        if (fixedFurnitureColliders == null)
            return;

        for (int i = 0; i < fixedFurnitureColliders.Length; i++)
        {
            if (fixedFurnitureColliders[i] != null)
            {
                fixedFurnitureColliders[i].enabled = fixedFurnitureColliderStates[i];
            }
        }

        fixedFurnitureColliders = null;
        fixedFurnitureColliderStates = null;
    }

    private void SetGhostColor(Color color)
    {
        if (ghostObject == null)
            return;

        PlacementPreview preview = ghostObject.GetComponent<PlacementPreview>();
        if (preview)
            preview.SetTint(color);
    }

    public void CancelPlacement()
    {
        if (selectedFixedFurniture != null)
        {
            selectedFixedFurniture.transform.position = fixedFurnitureOriginalPosition;

            if (selectedFixedFurniture.blocksPlacement || selectedFixedFurniture.isDoor)
            {
                roomGrid.RegisterObject(fixedFurnitureOriginalOrigin, selectedFixedFurniture.size);
            }

            RestoreFixedFurnitureColliders();
            gridVisuals.RegisterFixedFurniture(selectedFixedFurniture, fixedFurnitureOriginalOrigin);
            selectedFixedFurniture = null;
        }

        if (ghostObject != null)
        {
            Destroy(ghostObject);
        }

        ghostObject = null;
        selectedItem = null;
        gridVisuals.HideFootprint();

        if (isDecorationMode && WorkbenchUIController.Instance != null)
        {
            WorkbenchUIController.Instance.ShowInventory();
        }

        _selectedInstanceID = Guid.Empty;
        selectedTankData = null;
        selectedSlot = null;
    }

    // FIXED FURNITURE
    private void StartMovingFixedFurniture(RoomFixedFurniture furniture)
    {
        selectedFixedFurniture = furniture;

        fixedFurnitureOriginalPosition = furniture.transform.position;

        fixedFurnitureOriginalOrigin = furniture.GetOrigin(roomGrid.Grid);

        currentCell = fixedFurnitureOriginalOrigin;
        currentSize = furniture.size;

        // unregister the furniture from the grid
        if (furniture.blocksPlacement || furniture.isDoor)
        {
            roomGrid.UnregisterObject(fixedFurnitureOriginalOrigin, currentSize);
        }

        // disable colliders
        fixedFurnitureColliders = furniture.GetComponentsInChildren<Collider2D>();
        fixedFurnitureColliderStates = new bool[fixedFurnitureColliders.Length];

        for (int i = 0; i < fixedFurnitureColliders.Length; i++)
        {
            fixedFurnitureColliderStates[i] = fixedFurnitureColliders[i].enabled;
            fixedFurnitureColliders[i].enabled = false;
        }

        // delete the furniture from the grid visuals
        gridVisuals.UnregisterFixedFurniture(furniture);
    }
    
    protected override void Load(GameData data)
    {
        LoadPlacedFurniture(data.Decoration.placedFurniture, itemDatabase);
        LoadFixedFurniture(data.Decoration.fixedFurniture);
    }

    protected override void Save(ref GameData data)
    {
        GetPlacedFurnitureSaveData(data.Decoration.placedFurniture);
        GetFixedFurnitureSaveData(data.Decoration.fixedFurniture);
    }

    private void GetPlacedFurnitureSaveData(List<PlacedFurnitureDTO> saveData)
    {
        saveData.Clear();
        saveData.AddRange(
            placedFurnitureRoot
                .GetComponentsInChildren<PlacedFurniture>()
                .Select(furniture => new PlacedFurnitureDTO(furniture))
        );
    }

    private void LoadPlacedFurniture(List<PlacedFurnitureDTO> saveData, ItemDatabase database)
    {
        // Remove the previous runtime instances and their occupancy/visual registrations.
        foreach (Transform child in placedFurnitureRoot)
        {
            PlacedFurniture oldFurniture = child.GetComponent<PlacedFurniture>();

            if (oldFurniture != null)
            {
                if (oldFurniture.BlocksPlacement)
                    roomGrid.UnregisterObject(oldFurniture.Origin, oldFurniture.Size);

                gridVisuals.UnregisterPlacedFurniture(oldFurniture);
            }

            Destroy(child.gameObject);
        }

        if (saveData == null)
            return;

        foreach (PlacedFurnitureDTO saved in saveData)
        {
            ItemSO item = database[saved.itemID];
            if (item == null || item.prefab == null)
                continue;

            PlacedFurniture prefabFurniture = item.prefab.GetComponent<PlacedFurniture>();
            if (prefabFurniture == null)
            {
                Debug.LogError($"Cannot load '{saved.itemID}': its prefab has no root PlacedFurniture component.", item);
                continue;
            }

            Vector3Int origin = new(saved.x, saved.y, 0);
            Vector3 position = roomGrid.GetPlacementPosition(origin, prefabFurniture.Size);

            GameObject placedObject = Instantiate(
                item.prefab,
                position,
                item.prefab.transform.rotation,
                placedFurnitureRoot);

            PlacedFurniture furniture = placedObject.GetComponent<PlacedFurniture>();
            furniture.Initialize(saved, database);

            if (furniture.BlocksPlacement)
                roomGrid.RegisterObject(origin, furniture.Size);

            gridVisuals.RegisterPlacedFurniture(furniture);
        }
    }

    private void GetFixedFurnitureSaveData(List<FixedFurnitureDTO> saveData)
    {
        saveData.Clear();

        var furnitureObjects =FindObjectsByType<RoomFixedFurniture>(FindObjectsSortMode.None);
        foreach (RoomFixedFurniture furniture in furnitureObjects)
        {
            if (string.IsNullOrEmpty(furniture.furnitureID))
            {
                Debug.LogWarning("Fixed furniture has no ID: " + furniture.name);
                continue;
            }

            Vector3 position = furniture.transform.position;

            saveData.Add(new()
            {
                furnitureID = furniture.furnitureID,
                x = position.x,
                y = position.y,
            });
        }
    }

    private void LoadFixedFurniture(List<FixedFurnitureDTO> saveData)
    {
        var furnitureObjects = FindObjectsByType<RoomFixedFurniture>(FindObjectsSortMode.None);
        foreach (FixedFurnitureDTO saved in saveData)
        {
            foreach (RoomFixedFurniture furniture in furnitureObjects)
            {
                if (furniture.furnitureID != saved.furnitureID)
                    continue;

                Vector3Int oldOrigin = furniture.GetOrigin(roomGrid.Grid);

                if (furniture.blocksPlacement || furniture.isDoor)
                    roomGrid.UnregisterObject(oldOrigin, furniture.size);

                gridVisuals.UnregisterFixedFurniture(furniture);
                furniture.transform.position = new(saved.x, saved.y);

                Vector3Int newOrigin = furniture.GetOrigin(roomGrid.Grid);
                furniture.currentOrigin = newOrigin;

                if (furniture.blocksPlacement || furniture.isDoor)
                    roomGrid.RegisterObject(newOrigin, furniture.size);

                gridVisuals.RegisterFixedFurniture(furniture, newOrigin);

                break;
            }
        }
    }
}