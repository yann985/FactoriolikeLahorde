using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Inventory
{
    public List<ItemStack> Slots;
    public int Capacity;

    public Inventory(int _capacity)
    {
        Capacity = _capacity;
        Slots = new List<ItemStack>(Capacity);
        for (int i = 0; i < Capacity; i++)
            Slots.Add(null); // Slots vides au départ
    }

    // Ajouter un item
    public bool Add(ItemSO _item, int _count)
    {
        // Cherche un stack existant compatible
        for (int i = 0; i < Slots.Count; i++)
        {
            var stack = Slots[i];
            if (stack != null && stack.Item == _item && stack.Count + _count <= _item.MaxStack)
            {
                stack.Count += _count;
                return true;
            }
        }

        // Cherche un slot vide ou avec count = 0
        for (int i = 0; i < Slots.Count; i++)
        {
            if (Slots[i] == null || Slots[i].Count == 0)
            {
                Slots[i] = new ItemStack(_item, _count);
                return true;
            }
        }

        // Pas de place
        return false;
    }

    // Retirer un item
    public bool Remove(ItemSO _item, int _count)
    {
        for (int i = 0; i < Slots.Count; i++)
        {
            var stack = Slots[i];
            if (stack != null && stack.Item == _item)
            {
                if (stack.Count >= _count)
                {
                    stack.Count -= _count;
                    if (stack.Count <= 0) Slots[i] = null; // libère le slot
                    return true;
                }
            }
        }
        return false;
    }

    // Vérifie si l’inventaire a au moins _count de cet item
    public bool Has(ItemSO _item, int _count)
    {
        int total = 0;
        foreach (var stack in Slots)
        {
            if (stack != null && stack.Item == _item)
                total += stack.Count;
        }
        return total >= _count;
    }

    // Nombre total d’items dans l’inventaire
    public int GetTotalCount()
    {
        int total = 0;
        foreach (var stack in Slots)
        {
            if (stack != null) total += stack.Count;
        }
        return total;
    }
}

