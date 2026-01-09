using UnityEngine;
using UnityEngine.UI;

public class Projectile : MonoBehaviour
{

    public void Launch(Vector2 velocity)
    {
        GetComponent<Rigidbody2D>().linearVelocity = velocity;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.gameObject.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage();
        }

        Destroy(gameObject);
    }
}
