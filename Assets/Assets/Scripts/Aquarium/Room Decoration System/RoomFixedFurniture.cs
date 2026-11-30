using Assets.Scripts.Aquarium.Room_Decoration_System;
using UnityEngine;

[DisallowMultipleComponent]
public class RoomFixedFurniture : Furniture
{
    [field: SerializeField] public string FurnitureID { get; private set; }
    [field: SerializeField] public bool IsDoor { get; private set; }

    public Vector3Int GetOrigin(Grid grid) => 
        grid.WorldToCell(
            !Renderer
                ? transform.position 
                : Renderer.bounds.min
        );
}
