using UnityEngine;

public class Chest : MonoBehaviour, IDamageable
{
    [SerializeField] bool _opened = false;
    [SerializeField] Sprite _openedSprite;

    public void TakeDamage()
    {
        if (!_opened)
        {
            GetComponent<SpriteRenderer>().sprite = _openedSprite;
            GetComponent<Collider2D>().enabled = false;
            _opened = true;
            Debug.Log("Chest Opened, Found 10 Coins!");
        }
    }
}
