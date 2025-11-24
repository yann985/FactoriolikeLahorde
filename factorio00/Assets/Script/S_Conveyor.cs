using UnityEngine;

public class S_Conveyor : MonoBehaviour
{
    public int Slots = 8;
    private ItemStack[] buffer;

    void Awake() => buffer = new ItemStack[Slots];

    public void OnTick()
    {
        for (int i = Slots - 1; i >= 0; i--)
        {
            var item = buffer[i];
            if (item == null) continue;

            if (i == Slots - 1)
            {
                TryOutput(item);
                buffer[i] = null;
            }
            else
            {
                if (buffer[i + 1] == null)
                {
                    buffer[i + 1] = item;
                    buffer[i] = null;
                }
            }
        }
    }

    bool TryOutput(ItemStack item)
    {
        // TODO: push vers la machine ou conveyor suivant
        return true;
    }
}
