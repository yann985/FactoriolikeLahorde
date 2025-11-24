using UnityEngine;
using Unity.AI.Navigation;

public class S_NavMeshUpdater : MonoBehaviour
{
    public static S_NavMeshUpdater Instance;

    [Header("Référence au NavMeshSurface")]
    public NavMeshSurface Surface;

    private void Awake()
    {
        Instance = this;

        if (Surface == null)
            Surface = GetComponent<NavMeshSurface>();

        // Génération initiale
        UpdateNavMesh();
    }

    public void UpdateNavMesh()
    {
        if (Surface != null)
        {
            Debug.Log("🧭 Recalcul du NavMesh...");
            Surface.BuildNavMesh();
        }
        else
        {
            Debug.LogError("❌ Aucun NavMeshSurface assigné !");
        }
    }
}
