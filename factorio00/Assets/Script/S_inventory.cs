using UnityEngine;

/// <summary>
/// Petit inventaire basique (compte simple d'items).
/// </summary>
public class S_Inventory : MonoBehaviour
{
    public int Capacity = 50;
    public int Current = 0;

    /// <summary>Retire 1 ressource si possible, retourne true si réussi.</summary>
    public bool TryExtractResource()
    {
        if (Current <= 0) return false;
        Current--;
        return true;
    }

    /// <summary>Ajoute 1 ressource si possible.</summary>
    public bool AddResource()
    {
        if (Current >= Capacity) return false;
        Current++;
        return true;
    }
}
