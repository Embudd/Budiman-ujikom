using UnityEngine;

public class Food : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _timeToDespawn = 3f;

    void Awake()
    {
        Destroy(gameObject, _timeToDespawn);
    }

    void Update()
    {
        transform.position += Vector3.forward * _moveSpeed * Time.deltaTime;
    }    
}
