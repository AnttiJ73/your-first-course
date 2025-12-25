using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int _health = 10;
    [SerializeField] private Animator _animator;

    public void TakeDamage()
    {
        _health = _health - 1;

        if (_health <= 0)
        {
            _health = 10;
            transform.position = Random.insideUnitCircle * 8f;
        }

        _animator.SetTrigger("Hurt");
    }
}
