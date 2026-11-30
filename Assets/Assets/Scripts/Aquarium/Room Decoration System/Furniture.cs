using UnityEngine;

namespace Assets.Scripts.Aquarium.Room_Decoration_System
{
    [DisallowMultipleComponent]
    public abstract class Furniture : MonoBehaviour
    {
        [field: SerializeField, Min(1)] public Vector2Int Size { get; private set; } = Vector2Int.one;

        [field: SerializeField] public bool BlocksPlacement { get; private set; } = true;

        protected SpriteRenderer Renderer { get; private set; }
        
        public int Layer { get; private set; }

        private void Awake()
        {
            Renderer = GetComponent<SpriteRenderer>();
            Layer = SortingLayer.GetLayerValueFromID(Renderer.sortingLayerID);
        }
    }
}