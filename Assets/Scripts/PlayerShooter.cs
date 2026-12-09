using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public ProjectileSpawner spawner; // Сюда перетащите ProjectileSpawner игрока
    public GameObject bulletPrefab;   // Оставлено для совместимости
    public Transform firePoint;
    public float cooldown = 0.5f;
    public AudioClip shootClip;

    private float nextShotTime = 0f;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        if (spawner == null) spawner = GetComponent<ProjectileSpawner>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X) && Time.time >= nextShotTime)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (Time.time >= nextShotTime && firePoint != null)
        {
            nextShotTime = Time.time + cooldown;

            if (JuiceFx.I != null) JuiceFx.I.Shoot(firePoint.position);

            bool facingLeft = spriteRenderer != null && spriteRenderer.flipX;
            Quaternion shotRotation = facingLeft ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;

            if (spawner != null)
            {
                spawner.Fire(shotRotation);
            }
            else if (bulletPrefab != null)
            {
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
                Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
                if (bulletRb != null)
                {
                    float direction = facingLeft ? -1f : 1f;
                    bulletRb.linearVelocity = new Vector2(direction * 10f, 0f);
                }
            }

            if (audioSource != null && shootClip != null)
            {
                audioSource.PlayOneShot(shootClip);
            }
        }
    }
}