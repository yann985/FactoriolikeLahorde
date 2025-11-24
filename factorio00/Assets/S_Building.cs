using UnityEngine;

public class S_Building : MonoBehaviour, ITileOccupant
{
    [Header("Paramètres de base")]
    public Vector2Int GridPosition { get; private set; }
    public Vector2Int Size = Vector2Int.one;
    public S_Inventory Inventory;

    [Header("Santé du bâtiment")]
    public float MaxHealth = 100f;
    public float CurrentHealth;

    [Header("Apparence / Références")]
    public Renderer BuildingRenderer;
    public Color HealthyColor = Color.green;
    public Color DamagedColor = Color.red;

    private void Awake()
    {
        if (Inventory == null)
            Inventory = GetComponent<S_Inventory>();

        CurrentHealth = MaxHealth;
        UpdateBuildingColor();
    }

    public void Initialize(Vector2Int _cell, Vector2Int _gridPos)
    {
        GridPosition = _gridPos;
    }

    public void Initialize(Vector2Int _cell)
    {
        GridPosition = _cell;
    }

    public Vector2Int GetGridPosition() => GridPosition;
    public Vector2Int GetSize() => Size;

    // ----------------- NEW -----------------
    public bool IsAlive() => CurrentHealth > 0;

    // ----------------- Gestion Santé -----------------
    public void TakeDamage(float _amount)
    {
        CurrentHealth -= _amount;

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            OnDestroyed();
        }

        UpdateBuildingColor();
    }

    public void Repair(float _amount)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + _amount, MaxHealth);
        UpdateBuildingColor();
    }

    private void UpdateBuildingColor()
    {
        if (BuildingRenderer != null)
        {
            float healthRatio = CurrentHealth / MaxHealth;
            BuildingRenderer.material.color = Color.Lerp(DamagedColor, HealthyColor, healthRatio);
        }
    }

    private void OnDestroyed()
    {
        Debug.Log($"💥 {gameObject.name} détruit !");
        Destroy(gameObject);
    }

    // ----------------- Gestion Ressources -----------------
    public bool AddResource()
    {
        if (Inventory == null) return false;

        bool success = Inventory.AddResource();
        if (success)
            Debug.Log($"📦 +1 ressource ajoutée à {name} ({Inventory.Current}/{Inventory.Capacity})");
        else
            Debug.Log($"⚠️ Inventaire de {name} plein !");

        return success;
    }

    public bool ExtractResource()
    {
        if (Inventory == null) return false;

        bool success = Inventory.TryExtractResource();
        if (success)
            Debug.Log($"📤 -1 ressource retirée de {name} ({Inventory.Current}/{Inventory.Capacity})");
        else
            Debug.Log($"⚠️ Aucune ressource disponible dans {name} !");

        return success;
    }
}
