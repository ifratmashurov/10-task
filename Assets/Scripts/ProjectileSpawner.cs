using UnityEngine;
using UnityEngine.Pool;

public class ProjectileSpawner : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private PooledProjectile projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Настройки пула")]
    [Tooltip("Снимите галочку для замера GC Alloc 'ДО', поставьте для замера 'ПОСЛЕ'")]
    [SerializeField] private bool useObjectPool = true;
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;

    private ObjectPool<PooledProjectile> pool;

    private void Awake()
    {
        pool = new ObjectPool<PooledProjectile>(
            createFunc: CreateProjectile,
            actionOnGet: p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => Destroy(p.gameObject),
            collectionCheck: true,
            defaultCapacity: defaultCapacity,
            maxSize: maxSize
        );
    }

    private PooledProjectile CreateProjectile()
    {
        PooledProjectile p = Instantiate(projectilePrefab);
        p.Pool = pool;
        return p;
    }

    public void Fire()
    {
        Transform spawn = firePoint != null ? firePoint : transform;
        Fire(spawn.rotation);
    }

    public PooledProjectile Fire(Quaternion customRotation)
    {
        Transform spawn = firePoint != null ? firePoint : transform;

        if (useObjectPool)
        {
            PooledProjectile p = pool.Get();
            p.transform.SetPositionAndRotation(spawn.position, customRotation);
            return p;
        }
        else
        {
            PooledProjectile p = Instantiate(projectilePrefab, spawn.position, customRotation);
            p.Pool = null;
            return p;
        }
    }
}