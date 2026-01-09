using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    public UnityEvent OnChanged;

    [SerializeField] private List<Item> _items = new List<Item>();

    public List<Item> GetItems()
    {
        return _items;
    }

    public void AddItem(Item item)
    {
        _items.Add(item);
        OnChanged.Invoke();
    }

    public void RemoveItem(Item item)
    {
        _items.Remove(item);
        OnChanged.Invoke();
    }


}
