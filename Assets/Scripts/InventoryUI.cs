using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory _inventory;
    [SerializeField] private UnityEngine.UI.Image _iconPrefab;
    [SerializeField] private Transform _content;

    private void OnEnable()
    {
        _inventory.OnChanged.AddListener(Refresh);
        Refresh();
    }

    private void OnDisable()
    {
        _inventory.OnChanged.RemoveListener(Refresh);
    }

    private void Refresh()
    {
        List<Item> items = _inventory.GetItems();

        foreach(Transform child in _content)
        { 
            Destroy(child.gameObject);
        }

        foreach (Item item in items)
        {
            UnityEngine.UI.Image image = Instantiate(_iconPrefab, _content);
            image.sprite = item.Icon;
        }
    }
}
