using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float _speed = 1.5f;
    [SerializeField] private Rigidbody2D _rigidbody;

    [SerializeField] private float _projectileSpeed = 17;
    [SerializeField] private float _firerate = 5.0f;
    private float _nextShoot;
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private Camera _mainCamera;


    private void Update()
    {
        if (PlayerInput.IsShooting && Time.time >= _nextShoot)
        {
            _nextShoot = Time.time + 1f / _firerate;

            Vector2 aimScreenPosition = PlayerInput.MousePosition;
            Vector2 targetPosition = _mainCamera.ScreenToWorldPoint(aimScreenPosition);

            Vector2 sourcePosition = (Vector2)transform.position + Vector2.up * 0.5f;

            Vector2 direction = targetPosition - sourcePosition;

            Projectile projectileInstance = Instantiate(_projectilePrefab, sourcePosition, Quaternion.identity);
            projectileInstance.Launch(direction.normalized * _projectileSpeed);


            Destroy(projectileInstance, 15f / 20f);
        }
    }


    private void FixedUpdate()
    {
        Vector2 movement = PlayerInput.MoveInput;
        _rigidbody.linearVelocity = movement * _speed;
    }
}
