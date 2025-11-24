using UnityEngine;
using System.Collections.Generic;

public class S_LinkManager : MonoBehaviour
{
    [Header("Références")]
    public Camera MainCamera;
    public GameObject PorterPrefab; // ton prefab du porteur

    [Header("Paramètres")]
    public float DistancePerPorter = 5f; // 1 porteur tous les 5m
    public string BuildingTag = "Machine";

    private S_Building sourceBuilding;
    private S_Building targetBuilding;
    private bool isLinkModeActive = false;

    private List<S_Porter> activePorters = new();

    public void StartLinkMode()
    {
        isLinkModeActive = true;
        sourceBuilding = null;
        targetBuilding = null;
        Debug.Log("🟢 Mode liaison activé : clique sur le bâtiment source puis la destination.");
    }

    void Update()
    {
        if (!isLinkModeActive) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = MainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (!hit.collider.CompareTag(BuildingTag))
                    return;

                var building = hit.collider.GetComponent<S_Building>();
                if (building == null) return;

                if (sourceBuilding == null)
                {
                    sourceBuilding = building;
                    Debug.Log($"🏭 Source sélectionnée : {building.name}");
                }
                else if (targetBuilding == null)
                {
                    targetBuilding = building;
                    Debug.Log($"🏠 Cible sélectionnée : {building.name}");
                    CreateLink();
                    isLinkModeActive = false;
                }
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            CancelLinkMode();
        }
    }

    private void CreateLink()
    {
        if (sourceBuilding == null || targetBuilding == null) return;

        float distance = Vector3.Distance(sourceBuilding.transform.position, targetBuilding.transform.position);
        int porterCount = Mathf.Max(1, Mathf.CeilToInt(distance / DistancePerPorter));

        Debug.Log($"🔗 Création d'une liaison ({porterCount} porteurs)");

        for (int i = 0; i < porterCount; i++)
        {
            GameObject porterObj = Instantiate(PorterPrefab, sourceBuilding.transform.position, Quaternion.identity);
            S_Porter porter = porterObj.GetComponent<S_Porter>();
            porter.Initialize(sourceBuilding, targetBuilding);
            activePorters.Add(porter);
        }
    }

    private void CancelLinkMode()
    {
        isLinkModeActive = false;
        sourceBuilding = null;
        targetBuilding = null;
        Debug.Log("❌ Mode liaison annulé.");
    }
}
