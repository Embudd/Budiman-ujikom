using UnityEngine;

public class DeathVFX : MonoBehaviour
{
    [SerializeField] private int _destoryAfterSpawnTime = 2;

    private void Awake()
    {
        Destroy(gameObject, _destoryAfterSpawnTime);
    }
}
