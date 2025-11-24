[System.Serializable]
public class ItemStack
{
    public ItemSO Item;
    public int Count;

    public ItemStack(ItemSO _item, int _count)
    {
        Item = _item;
        Count = _count;
    }
}
