using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int _maxHealth = 10;
    [SerializeField] private int _health = 10;

    [SerializeField] private HealthbarUI _healthBarUI;

    private void OnEnable()
    {
        _healthBarUI.SetHealth(_health, _maxHealth);
    }

    public void TakeDamage()
    {
        _health--;

        _healthBarUI.SetHealth(_health, _maxHealth);

        if (_health <= 0)
        {
            Death();
        }
    }

    public void Death()
    {
        SceneManager.LoadScene(0);
    }
}