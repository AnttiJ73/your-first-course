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
    [SerializeField] private Animator _animator;

    [SerializeField] private Transform _visuals;

    [SerializeField] private Transform _weaponNode;
    [SerializeField] private Transform _weaponAimTransform;

    private bool _staffEquipped = false;


    private void Update()
    {
        Vector2 aimScreenPosition = PlayerInput.MousePosition;
        Vector2 targetPosition = _mainCamera.ScreenToWorldPoint(aimScreenPosition);
        Vector2 sourcePosition = (Vector2)transform.position + Vector2.up * 0.5f;
        Vector2 direction = targetPosition - sourcePosition;

        _weaponAimTransform.up = direction.normalized;

        if (PlayerInput.WeaponSwitchPressed)
        {
            _staffEquipped = !_staffEquipped;
            _weaponNode.gameObject.SetActive(_staffEquipped);
            _animator.SetInteger("EquippedWeapon", _staffEquipped ? 1 : 0);
            _animator.Play("Empty", 1);
        }

        float rotation = (direction.x >= 0) ? 0 : 180;
        _visuals.rotation = Quaternion.Euler(0, rotation, 0);

        if (PlayerInput.IsShooting && Time.time >= _nextShoot)
        {
            _nextShoot = Time.time + 1f / _firerate;

            Projectile projectileInstance = Instantiate(_projectilePrefab, sourcePosition, Quaternion.identity);
            projectileInstance.Launch(direction.normalized * _projectileSpeed);

            _animator.SetTrigger("Attack");

            Destroy(projectileInstance, 15f / 20f);
        }
    }

    private void FixedUpdate()
    {
        Vector2 movement = PlayerInput.MoveInput;
        _rigidbody.linearVelocity = movement * _speed;
        _animator.SetFloat("Speed", _rigidbody.linearVelocity.magnitude);
    }
}
