using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class S_TileClickUI : MonoBehaviour
{
    public GameObject UIPanel; // prefab panel avec boutons
    public Button[] Buttons; // tous les boutons possibles

    private Camera cam;

    void Start() => cam = Camera.main;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Vector3 hitPos = hit.point;
                string tag = hit.collider.gameObject.tag;
                ShowUI(hitPos, tag);
            }
        }
    }

    void ShowUI(Vector3 position, string tag)
    {
        UIPanel.transform.position = position + Vector3.up * 2f;
        UIPanel.SetActive(true);

        foreach (var btn in Buttons)
        {
            if(!EventSystem.current.IsPointerOverGameObject())
            {
                btn.gameObject.SetActive(btn.tag == tag);
            }
            
        }
    }
}
