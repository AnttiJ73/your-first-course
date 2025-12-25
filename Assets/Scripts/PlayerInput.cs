using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private static PlayerInput _instance;

    [Header("Assign Input Actions Here!")]
    [SerializeField] private InputActionAsset _inputActions;

    private InputAction _moveAction;
    private InputAction _aimAction;
    private InputAction _attackAction;
    private InputAction _abilityAction;
    private InputAction _weaponSwitchAction;
    private InputAction _interactAction;

    [Space(50)]
    [Header("Input Values (Preview)")]
    [SerializeField] private Vector2 _moveInput;
    [SerializeField] private Vector2 _mousePosition;
    [SerializeField] private bool _isShooting;
    [SerializeField] private bool _isAbilityActive;
    [SerializeField] private bool _weaponSwitchPressed;
    [SerializeField] private bool _interactPressed;

    private void OnEnable()
    {
        _inputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        _inputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;

        if (_inputActions == null)
        {
            Debug.LogError("InputActionAsset is not assigned in the PlayerInput Component. Make sure you have dragged the 'InputActions' - Asset into the PlayerInput Component in the Inspector");
            return;
        }

        _moveAction = _inputActions.FindAction("Move");
        _aimAction = _inputActions.FindAction("Aim");
        _attackAction = _inputActions.FindAction("Attack");
        _abilityAction = _inputActions.FindAction("Use");
        _weaponSwitchAction = _inputActions.FindAction("Switch");
        _interactAction = _inputActions.FindAction("Interact");
    }

    private void Update()
    {
        if (_moveAction != null)
            _moveInput = _moveAction.ReadValue<Vector2>();

        if (_aimAction != null)
            _mousePosition = _aimAction.ReadValue<Vector2>();

        if (_attackAction != null)
            _isShooting = _attackAction.ReadValue<float>() > 0.5f;

        if (_abilityAction != null)
            _isAbilityActive = _abilityAction.ReadValue<float>() > 0.5f;

        if (_weaponSwitchAction != null)
            _weaponSwitchPressed = _weaponSwitchAction.ReadValue<float>() > 0.5f;

        if (_interactAction != null)
            _interactPressed = _interactAction.ReadValue<float>() > 0.5f;
    }

    public static Vector2 MoveInput
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("PlayerInput does not exist. Make sure there is a PlayerInput component in the scene.");
                return Vector2.zero;
            }
            return _instance._moveInput;
        }
    }

    public static Vector2 MousePosition
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("PlayerInput does not exist. Make sure there is a PlayerInput component in the scene.");
                return Vector2.zero;
            }
            return _instance._mousePosition;
        }
    }

    public static bool IsShooting
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("PlayerInput does not exist. Make sure there is a PlayerInput component in the scene.");
                return false;
            }
            return _instance._isShooting;
        }
    }

    public static bool IsAbilityActive
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("PlayerInput does not exist. Make sure there is a PlayerInput component in the scene.");
                return false;
            }
            return _instance._isAbilityActive;
        }
    }

    public static bool WeaponSwitchPressed
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("PlayerInput does not exist. Make sure there is a PlayerInput component in the scene.");
                return false;
            }
            return _instance._weaponSwitchPressed;
        }
    }

    public static bool InteractPressed
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("PlayerInput does not exist. Make sure there is a PlayerInput component in the scene.");
                return false;
            }
            return _instance._interactPressed;
        }
    }
}
