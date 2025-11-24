using UnityEngine;

public class S_TransporterManager : MonoBehaviour
{
    public Camera MainCamera;
    public GameObject TransporterPrefab;

    private S_MachineBase firstMachine;
    private bool isSelectingRoute = false;

    public void StartRouteSelection()
    {
        isSelectingRoute = true;
        Debug.Log("🚚 Sélection du trajet : cliquez sur deux machines");
    }

    void Update()
    {
        if (!isSelectingRoute)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = MainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // Cherche la machine cliquée
                S_MachineBase machine = hit.collider.GetComponent<S_MachineBase>();
                if (machine == null) return;

                if (firstMachine == null)
                {
                    firstMachine = machine;
                    Debug.Log($"🏭 Source sélectionnée : {machine.name}");
                }
                else
                {
                    // Crée le transporteur et assigne source/destination
                    GameObject transporter = Instantiate(TransporterPrefab, firstMachine.transform.position, Quaternion.identity);
                    S_Transporter t = transporter.GetComponent<S_Transporter>();
                    t.SourceMachine = firstMachine;
                    t.DestinationMachine = machine;

                    Debug.Log($"✅ Route créée entre {firstMachine.name} → {machine.name}");

                    firstMachine = null;
                    isSelectingRoute = false;
                }
            }
        }
    }
}
