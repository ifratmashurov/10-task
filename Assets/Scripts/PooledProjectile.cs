using UnityEngine;
using UnityEngine.Pool;

public class PooledProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float maxLifetime = 2.5f;
    [SerializeField] private string ignoreTag = "Player"; // Для пули игрока оставьте "Player", для пули босса укажите "Boss"

    public ObjectPool<PooledProjectile> Pool { get; set; }

    private float lifeTimer;
    private bool isReleased;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        lifeTimer = maxLifetime;
        isReleased = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        transform.Translate(Vector3.right * (speed * Time.deltaTime));

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Despawn();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!string.IsNullOrEmpty(ignoreTag) && other.CompareTag(ignoreTag)) return;

        Despawn();
    }

    public void Despawn()
    {
        if (isReleased) return;
        isReleased = true;

        if (Pool != null)
        {
            if (gameObject.activeSelf)
            {
                Pool.Release(this);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}