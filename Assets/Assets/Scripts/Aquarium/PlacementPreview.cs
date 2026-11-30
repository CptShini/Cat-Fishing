using UnityEngine;

/// <summary>
/// Runtime-only behaviour for the temporary placement ghost.
/// All appearance, renderers, colliders and sorting must already be authored
/// on the item prefab. This component only disables interaction/gameplay on
/// the temporary clone and applies the valid/invalid preview tint.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(PlacedFurniture))]
public class PlacementPreview : MonoBehaviour
{
    private SpriteRenderer[] renderers;
    private Collider2D[] colliders;
    private Behaviour[] behaviours;
    private Rigidbody2D[] rigidbodies;
    private bool initialized;

    public void BeginPreview(Color tint)
    {
        CacheComponents();

        foreach (Collider2D itemCollider in colliders)
        {
            if (itemCollider != null)
                itemCollider.enabled = false;
        }

        // Prevent gameplay/animation/audio scripts from running on the ghost.
        // Their Awake callbacks may already have run during Instantiate; keep
        // prefab Awake methods side-effect-safe and put setup in initializers.
        foreach (Behaviour behaviour in behaviours)
        {
            if (behaviour == null || behaviour == this || behaviour is PlacedFurniture)
                continue;

            behaviour.enabled = false;
        }

        foreach (Rigidbody2D body in rigidbodies)
        {
            if (body != null)
                body.simulated = false;
        }

        SetTint(tint);
    }

    public void SetTint(Color tint)
    {
        CacheComponents();

        foreach (SpriteRenderer spriteRenderer in renderers)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = tint;
        }
    }

    private void CacheComponents()
    {
        if (initialized)
            return;

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        colliders = GetComponentsInChildren<Collider2D>(true);
        behaviours = GetComponentsInChildren<Behaviour>(true);
        rigidbodies = GetComponentsInChildren<Rigidbody2D>(true);
        initialized = true;
    }
}
