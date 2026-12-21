using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 350;
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private GameObject _foodPrefab;
    [SerializeField] private Transform _foodPositionWhenSpawn;

    private Vector2 _moveInput;

    private void Awake()
    {
        if (_characterController == null)
        {
            _characterController = GetComponent<CharacterController>();
        }        
    }

    private void Start()
    {
        InputManager.Instance.OnThrow += Throw;
    }

    private void Update()
    {
        if (InputManager.Instance != null)
        {
            _moveInput = InputManager.Instance.MoveInput;
        }

        _characterController.Move(Vector3.right * _moveInput * _moveSpeed * Time.deltaTime);
    }

    private void Throw()
    {                
        Instantiate(_foodPrefab, _foodPositionWhenSpawn.position, Quaternion.identity);
    }
}

