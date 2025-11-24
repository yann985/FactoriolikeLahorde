using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Le transporteur déplace automatiquement des ressources
/// depuis la sortie d'une machine vers l'entrée d'une autre.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class S_Transporter : MonoBehaviour
{
    [Header("Références")]
    public S_MachineBase SourceMachine;
    public S_MachineBase DestinationMachine;

    [Header("Paramètres")]
    public float PickupRange = 1.0f;
    public float DropRange = 1.0f;
    public float WaitAfterTransfer = 0.5f;

    private NavMeshAgent agent;
    private bool isCarrying = false;
    private ItemSO carriedItem = null;
    private float carriedAmount = 0f;
    private bool isWaiting = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (SourceMachine == null || DestinationMachine == null)
        {
            Debug.LogWarning($"🚧 [{name}] Transporter non configuré : source ou destination manquante.");
            enabled = false;
            return;
        }

        MoveToSource();
    }

    void Update()
    {
        if (isWaiting || agent.pathPending) return;

        // Si on atteint la source
        if (!isCarrying && agent.remainingDistance <= PickupRange)
        {
            TryPickupFromSource();
        }
        // Si on atteint la destination
        else if (isCarrying && agent.remainingDistance <= DropRange)
        {
            TryDropToDestination();
        }
    }

    // ============================================================
    // 🧭 Déplacement
    // ============================================================
    void MoveToSource()
    {
        if (SourceMachine == null) return;
        agent.SetDestination(SourceMachine.transform.position);
    }

    void MoveToDestination()
    {
        if (DestinationMachine == null) return;
        agent.SetDestination(DestinationMachine.transform.position);
    }

    // ============================================================
    // 📦 Prendre une ressource de la machine source
    // ============================================================
    void TryPickupFromSource()
    {
        var output = SourceMachine.GetOutputInventory();

        // Cherche un slot non vide
        foreach (var slot in output.Slots)
        {
            if (slot != null && slot.Count > 0)
            {
                carriedItem = slot.Item;
                carriedAmount = 1; // tu peux augmenter si tu veux transporter plus d’un à la fois

                bool removed = output.Remove(carriedItem, (int)carriedAmount);
                if (removed)
                {
                    isCarrying = true;
                    Debug.Log($"🚚 [{name}] a pris {carriedAmount}x {carriedItem.name} de {SourceMachine.name}");
                    MoveToDestination();
                    return;
                }
            }
        }

        // Si aucune ressource dispo → attend avant de réessayer
        StartCoroutine(CWaitAndRetry(WaitAfterTransfer, true));
    }

    // ============================================================
    // 📬 Déposer la ressource dans la machine destination
    // ============================================================
    void TryDropToDestination()
    {
        if (carriedItem == null) return;

        var input = DestinationMachine.GetInputInventory();
        bool added = input.Add(carriedItem, (int)carriedAmount);

        if (added)
        {
            Debug.Log($"📦 [{name}] a déposé {carriedAmount}x {carriedItem.name} dans {DestinationMachine.name}");
            carriedItem = null;
            carriedAmount = 0;
            isCarrying = false;
            StartCoroutine(CWaitAndRetry(WaitAfterTransfer, false));
        }
        else
        {
            // destination pleine → réessayer plus tard
            Debug.Log($"⚠️ [{name}] ne peut pas déposer {carriedItem.name}, inventaire plein !");
            StartCoroutine(CWaitAndRetry(WaitAfterTransfer, false));
        }
    }

    // ============================================================
    // ⏳ Coroutine d’attente avant nouvelle action
    // ============================================================
    private System.Collections.IEnumerator CWaitAndRetry(float _delay, bool _returnToSource)
    {
        isWaiting = true;
        yield return new WaitForSeconds(_delay);
        isWaiting = false;

        if (_returnToSource)
            MoveToSource();
        else
            MoveToSource(); // après dépôt, retourne quand même à la source
    }

    // ============================================================
    // 🎨 Debug visuel (éditeur)
    // ============================================================
    void OnDrawGizmosSelected()
    {
        Gizmos.color = isCarrying ? Color.yellow : Color.cyan;
        Gizmos.DrawWireSphere(transform.position, isCarrying ? DropRange : PickupRange);

        if (SourceMachine != null && DestinationMachine != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(SourceMachine.transform.position, DestinationMachine.transform.position);
        }
    }
}
