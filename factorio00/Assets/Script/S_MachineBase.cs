using UnityEngine;

public enum EMachineState { Idle, Working, Blocked }

[RequireComponent(typeof(Collider))]
public class S_MachineBase : MonoBehaviour
{
    [Header("Paramètres")]
    public RecipeSO Recipe;
    public int InputCapacity = 20;
    public int OutputCapacity = 20;

    [SerializeField] private Inventory inputInventory;
    [SerializeField] private Inventory outputInventory;

    public float Progress = 0f;
    public EMachineState State = EMachineState.Idle;

    protected virtual void Awake()
    {
        inputInventory = new Inventory(InputCapacity);
        outputInventory = new Inventory(OutputCapacity);

        if (SimulationManager.Instance != null)
            SimulationManager.Instance.Subscribe(ProduceTick);
    }

    protected virtual void OnDestroy()
    {
        if (SimulationManager.Instance != null)
            SimulationManager.Instance.Unsubscribe(ProduceTick);
    }

    public Inventory GetInputInventory() => inputInventory;
    public Inventory GetOutputInventory() => outputInventory;

    public bool CanProduce()
    {
        if (Recipe == null) return false;
        for (int i = 0; i < Recipe.Inputs.Length; i++)
        {
            if (!inputInventory.Has(Recipe.Inputs[i], Recipe.InputCounts[i]))
                return false;
        }
        return true;
    }

    public void ProduceTick()
    {
        if (!CanProduce())
        {
            State = EMachineState.Idle;
            Progress = 0f;
            return;
        }

        State = EMachineState.Working;
        Progress += SimulationManager.Instance.TickDelta;

        if (Progress >= Recipe.CraftTime)
        {
            for (int i = 0; i < Recipe.Inputs.Length; i++)
                inputInventory.Remove(Recipe.Inputs[i], Recipe.InputCounts[i]);

            for (int i = 0; i < Recipe.Outputs.Length; i++)
                outputInventory.Add(Recipe.Outputs[i], Recipe.OutputCounts[i]);

            Progress = 0f;
        }
    }
}
