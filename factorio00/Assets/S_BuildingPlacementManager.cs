using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class S_BuildingPlacementManager : MonoBehaviour
{
    [Header("Références")]
    public Camera MainCamera;
    public S_GridManager GridManager;
    public NavMeshSurface NavMeshSurface;
    public GameObject CurrentBuildingPrefab;
    public GameObject constructbouton;

    [Header("Tags")]
    public string GroundTag = "Ground";
    public string ResourceTag = "Resource";
    public string BuildingTag = "Machine";

    [Header("Placement")]
    [Tooltip("Décalage vertical lors du placement")]
    public float PlacementOffsetY = 0.1f;

    private bool isPlacing = false;
    private float currentRotation = 0f;
    private Coroutine navMeshUpdateCoroutine;

    // 🔹 Prévisualisation
    private GameObject previewInstance;

    void Update()
    {
        

        if (constructbouton.activeSelf == false)
        {
            Destroy(previewInstance);
            previewInstance = null;
            isPlacing = false;
        }

        if (isPlacing && CurrentBuildingPrefab != null )
        {
            
            HandlePlacementMode();
            return;
        }
        
        // Clic droit → suppression
        if (Input.GetMouseButtonDown(1) && constructbouton.activeSelf )
            HandleBuildingInteraction();
        
    }

    private void HandlePlacementMode()
    {
       

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (MainCamera == null || GridManager == null)
            return;

        Ray ray = MainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            bool isResource = hit.collider.CompareTag(ResourceTag);
            bool isGround = hit.collider.CompareTag(GroundTag);

            if (!isGround && !isResource)
                return;

            Vector3 worldPos = hit.point;
            Vector2Int cell = GridManager.WorldToCell(worldPos);

            Vector3 cellCenter = GridManager.CellToWorld(cell.x, cell.y);
            cellCenter.x += GridManager.CellSize / 2f;
            cellCenter.z += GridManager.CellSize / 2f;
            cellCenter.y += PlacementOffsetY;

            bool canPlace = GridManager.CanPlaceAt(cell.x, cell.y, Vector2Int.one);
            if (isResource) canPlace = true;

            HandleRotationInput();

            // 🔹 Prévisualisation
            UpdatePreview(cellCenter, canPlace);

            // Placement définitif
            if (Input.GetMouseButtonDown(0))
            {
                if (canPlace)
                {
                    GameObject newBuilding = Instantiate(CurrentBuildingPrefab, cellCenter, Quaternion.Euler(0, currentRotation, 0));
                    newBuilding.tag = BuildingTag;

                    S_Building building = newBuilding.GetComponent<S_Building>();
                    if (building != null)
                        building.Initialize(cell);

                    GridManager.Place(building, cell.x, cell.y, Vector2Int.one);

                    if (isResource)
                    {
                        Destroy(hit.collider.gameObject);
                        Debug.Log("🌿 Ressource supprimée après placement de la machine !");
                    }

                    ScheduleNavMeshUpdate();

                    Debug.Log($"✅ Bâtiment placé au centre de la cellule {cell.x}, {cell.y}");
                }
                else
                {
                    Debug.Log("❌ Case déjà occupée !");
                }
            }
        }

        // ❌ Clic droit → quitter mode placement
        if (Input.GetMouseButtonDown(1))
            ExitPlacementMode();
    }

    private void HandleRotationInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            currentRotation += 90f;
            if (currentRotation >= 360f)
                currentRotation = 0f;

            Debug.Log($"↩️ Rotation du bâtiment : {currentRotation}°");
        }
    }

    private void HandleBuildingInteraction()
    {
        if (MainCamera == null || GridManager == null)
            return;

        Ray ray = MainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag(BuildingTag))
            {
                var building = hit.collider.GetComponent<S_Building>();
                if (building != null)
                {
                    GridManager.Remove(building, building.GridPosition.x, building.GridPosition.y, Vector2Int.one);
                    Destroy(building.gameObject);

                    ScheduleNavMeshUpdate();

                    Debug.Log($"🧱 Bâtiment {building.name} supprimé !");
                }
            }
        }
    }

    public void StartPlacement(GameObject _prefab)
    {
       
         if (_prefab == null)
        {
            Debug.LogWarning("⚠️ Aucun prefab assigné pour le placement !");
            return;
        }
        if (constructbouton.activeSelf)
        {
            CurrentBuildingPrefab = _prefab;
            isPlacing = true;
            currentRotation = 0f;
        }
            

        Debug.Log($"🧱 Mode placement activé : {_prefab.name}");
    }

    private void ExitPlacementMode()
    {
        isPlacing = false;
        CurrentBuildingPrefab = null;
        currentRotation = 0f;

        // 🔹 Supprime la prévisualisation
        if (previewInstance != null)
        {
            Destroy(previewInstance);
            previewInstance = null;
        }

        Debug.Log("❎ Mode placement désactivé");
    }

    private void ScheduleNavMeshUpdate()
    {
        if (NavMeshSurface == null)
            return;

        if (navMeshUpdateCoroutine == null)
            navMeshUpdateCoroutine = StartCoroutine(CUpdateNavMesh());
    }

    private IEnumerator CUpdateNavMesh()
    {
        yield return new WaitForSeconds(0.5f);
        NavMeshSurface.BuildNavMesh();
        Debug.Log("🧭 NavMesh reconstruit (mise à jour différée).");
        navMeshUpdateCoroutine = null;
    }

    // 🔹 Méthodes de prévisualisation
    private void UpdatePreview(Vector3 position, bool canPlace)
    {
        if (previewInstance == null)
        {
            previewInstance = Instantiate(CurrentBuildingPrefab, position, Quaternion.Euler(0, currentRotation, 0));
            foreach (var col in previewInstance.GetComponentsInChildren<Collider>())
                col.enabled = false; // ignore collisions
            SetPreviewMaterial(previewInstance, canPlace);
        }
        else
        {
            previewInstance.transform.position = position;
            previewInstance.transform.rotation = Quaternion.Euler(0, currentRotation, 0);
            SetPreviewMaterial(previewInstance, canPlace);
        }
    }

    private void SetPreviewMaterial(GameObject obj, bool canPlace)
    {
        Color previewColor = canPlace ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
        foreach (var renderer in obj.GetComponentsInChildren<Renderer>())
        {
            if (renderer.material.HasProperty("_Color"))
                renderer.material.color = previewColor;
        }
    }
}
