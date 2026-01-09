using UnityEngine;
using UnityEngine.Events;

public class PlayerResources : MonoBehaviour
{
    public UnityEvent OnChanged;

    [SerializeField] private int _coins;

    public int GetCoins()
    {
        return _coins;
    }

    public void AddCoins(int amount)
    {
        _coins += amount;
        OnChanged.Invoke();
    }

    public void RemoveCoins(int amount)
    {
        _coins -= amount;
        OnChanged.Invoke();
    }

}