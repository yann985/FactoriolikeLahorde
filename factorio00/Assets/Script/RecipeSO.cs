using UnityEngine;

[CreateAssetMenu(menuName = "FactorioLike/Recipe")]
public class RecipeSO : ScriptableObject
{
    public ItemSO[] Inputs;
    public int[] InputCounts;
    public ItemSO[] Outputs;
    public int[] OutputCounts;
    public float CraftTime = 2f; // en secondes ou ticks
}
