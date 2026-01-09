using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int _health = 10;
    [SerializeField] private Animator _animator;

    [SerializeField] private Item _droppedItem;

    public void TakeDamage()
    {
        _health = _health - 1;

        if (_health <= 0)
        {
            gameObject.SetActive(false);
            Inventory playerInventory = FindFirstObjectByType<Inventory>();
            if (_droppedItem)
            {
                playerInventory.AddItem(_droppedItem);
            }
        }

        if (_animator != null)
        {
            _animator.SetTrigger("Hurt");
        }
    }
}
