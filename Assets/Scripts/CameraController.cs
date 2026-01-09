using UnityEngine;

public class CameraController : MonoBehaviour
{

    private Transform _player;
    [SerializeField] private float _cameraMoveSpeed = 10f;


    void Start()
    {
        _player = FindFirstObjectByType<PlayerController>().transform;
    }

    void Update()
    {
        Vector3 targetPosition = new Vector3(_player.position.x, _player.position.y, -10);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, _cameraMoveSpeed * Time.deltaTime);
    }
}
