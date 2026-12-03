using NavMeshPlus.Components;
using UnityEngine;

public class NavigationManager : MonoBehaviour
{
    public static NavigationManager Instance { get; private set; }
    [SerializeField] public NavMeshSurface surface;

    private bool buildReady = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }

    private void Start()
    {
        PlacementController.Instance.OnPlaced.AddListener(_ => ReadyBuild());
        PlacementController.Instance.OnPickedUp.AddListener(_ => ReadyBuild());
        Invoke(nameof(RebuildNavigation), 0.1f);
        Invoke(nameof(RebuildNavigation), 0.5f);
        Invoke(nameof(RebuildNavigation), 1f);
        Invoke(nameof(RebuildNavigation), 2f);
    }

    private void ReadyBuild()
    {
        buildReady = true;
    }

    private void RebuildNavigation()
    {
        surface.BuildNavMesh();
        buildReady = false;
    }

    private void LateUpdate()
    {
        if (!buildReady)
            return;
        
        RebuildNavigation();
    }
}
