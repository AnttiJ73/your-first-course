using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    private enum EnemyState
    {
        None,
        Idle,
        Moving,
        Attacking,
    }

    [Header("State Machine")]
    [SerializeField] private EnemyState _currentState = EnemyState.Idle;
    private EnemyState _previousState;
    [SerializeField] private float _stateDuration;
    private float _nextStateChangeTime = 0f;
    private bool _stateChanged;
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _visuals;


    [HeaderAttribute("Shooting")]
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _shootingInterval = 2f;
    [SerializeField] private float _projectileSpeed = 5f;
    private float _nextShootTime = 0f;
    Transform target;


    [Header("Movement")]
    private Rigidbody2D _rigidbody;
    [SerializeField] private float _movementSpeed = 2f;
    [SerializeField] private float _moveRange = 5f;
    private Vector2 _targetPosition;


    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        _stateChanged = _currentState != _previousState;

        switch (_currentState)
        {
            case EnemyState.Idle:
                IdleStateUpdate();
                break;

            case EnemyState.Attacking:
                AttackStateUpdate();
                break;

            case EnemyState.Moving:
                MoveStateUpdate();
                break;

            default:
                _currentState = EnemyState.Idle;
                break;

        }

        if (_stateChanged)
        {
            _previousState = _currentState;
        }
    }


    private void IdleStateUpdate()
    {
        // Enter State
        if (_stateChanged)
        {
            _nextStateChangeTime = Time.time + _stateDuration;
        }

        // State Transition
        if (Time.time > _nextStateChangeTime)
        {
            if (Random.Range(0, 1f) < 0.5f)
            {
                _currentState = EnemyState.Attacking;
            }
            else
            {
                _currentState = EnemyState.Moving;
            }
        }

        // State Update (none)
    }


    private void MoveStateUpdate()
    {
        // Enter State
        if (_stateChanged)
        {
            _targetPosition = (Vector2)transform.position + Random.insideUnitCircle * _moveRange;
            _animator.SetFloat("Speed", _movementSpeed);

            Vector2 direction = _targetPosition - (Vector2)transform.position;

            float rotation = (direction.x >= 0) ? 0 : 180;
            _visuals.rotation = Quaternion.Euler(0, rotation, 0);
        }

        // State Transition
        if (Vector2.Distance(transform.position, _targetPosition) <= 0.3f)
        {
            _currentState = EnemyState.Idle;
            _animator.SetFloat("Speed", 0);
        }

        // State Update
        Vector2 moveDirection = _targetPosition - (Vector2)transform.position;
        
        _rigidbody.linearVelocity = moveDirection.normalized * _movementSpeed;
    }


    private void AttackStateUpdate()
    {
        // Enter State
        if (_stateChanged)
        {
            target = FindFirstObjectByType<PlayerController>().transform;
            _nextStateChangeTime = Time.time + _stateDuration;
        }

        // State Transition
        if (Time.time > _nextStateChangeTime)
        {
            _currentState = EnemyState.Idle;
        }

        // State Update
        if (Time.time >= _nextShootTime && target != null)
        {           
            Vector2 aimDirection = target.position - _firePoint.position;

            _nextShootTime = Time.time + _shootingInterval;
            Projectile projectile = Instantiate(_projectilePrefab, _firePoint.position, Quaternion.identity);
            projectile.Launch(aimDirection.normalized * _projectileSpeed);

            float rotation = (aimDirection.x >= 0) ? 0 : 180;
            _visuals.rotation = Quaternion.Euler(0, rotation, 0);

            _animator.SetTrigger("Attack");
        }
    }
}