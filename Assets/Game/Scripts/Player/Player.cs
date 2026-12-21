using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Timer _timer;
    [SerializeField] private float _moveSpeed = 350;
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private GameObject _foodPrefab;
    [SerializeField] private Transform _foodPositionWhenSpawn;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _throwClip;

    private Vector2 _moveInput;

    private void Awake()
    {
        if (_characterController == null)
        {
            _characterController = GetComponent<CharacterController>();
        }      

        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
    }

    private void Start()
    {
        InputManager.Instance.OnThrow += TriggerThrowAnim;
        _timer.OnTimerFinsihed += TriggerGameOverAnim;
    }

    private void Update()
    {
        if (InputManager.Instance != null)
        {
            _moveInput = InputManager.Instance.MoveInput;
        }

        _characterController.Move(Vector3.right * _moveInput * _moveSpeed * Time.deltaTime);
        SetMovementVelocityAnim();
    }

    private void OnDestroy()
    {
        InputManager.Instance.OnThrow -= TriggerThrowAnim;
        _timer.OnTimerFinsihed -= TriggerGameOverAnim;
    }

    private void SetMovementVelocityAnim()
    {
        bool isMoving = _moveInput == Vector2.zero ? false : true;
        _animator.SetBool("IsMoving", isMoving);
        _animator.SetFloat("Velocity", _moveInput.magnitude);        
    }

    private void TriggerGameOverAnim()
    {
        _animator.SetTrigger("GameOver");
    }

    private void TriggerThrowAnim()
    {
        _animator.SetTrigger("Throw");
    }

    private void Throw()
    {                
        Instantiate(_foodPrefab, _foodPositionWhenSpawn.position, Quaternion.identity);        
    }

    private void SFXThrow()
    {
        _audioSource.PlayOneShot(_throwClip);
    }
}

