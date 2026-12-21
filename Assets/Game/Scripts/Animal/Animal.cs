using UnityEngine;

public abstract class Animal : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] protected float _moveSpeed = 250;
    [SerializeField] protected int _deathScore = 1;

    private void Awake()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>();
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        _rigidbody.linearVelocity = Vector3.back * _moveSpeed * Time.fixedDeltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Food"))
        {
            Score.Instance.AddScore();
            Debug.Log("Collide with food");
        }

        if (other.CompareTag("ReduceScoreWall"))
        {
            Score.Instance.ReduceScore();
        }
    }
}
