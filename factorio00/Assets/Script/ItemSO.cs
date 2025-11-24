using UnityEngine;

[CreateAssetMenu(menuName = "FactorioLike/Item")]
public class ItemSO : ScriptableObject
{
    public string ItemId;
    public string DisplayName;
    public Sprite Icon;
    public int MaxStack = 100;
}
