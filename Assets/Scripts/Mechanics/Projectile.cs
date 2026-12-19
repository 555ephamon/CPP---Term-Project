using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 5.0f;
    [SerializeField] private ProjectileFaction faction = ProjectileFaction.Player;
    [SerializeField] private int damage = 5;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void SetVelocity(Vector2 velocity)
    {
        if (faction == ProjectileFaction.Enemy)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                Collider2D playerCollider = playerObject.GetComponent<Collider2D>();

                Vector2 targetPosition = playerCollider != null ? playerCollider.bounds.center : (Vector2)playerObject.transform.position;

                Vector2 direction = (targetPosition - rb.position).normalized;

                rb.linearVelocity = direction * velocity.magnitude;

                // Rotate projectile to face its travel direction.
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);

                return;
            }
        }

        // Player projectiles retain their supplied velocity.
        rb.linearVelocity = velocity;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (faction == ProjectileFaction.Player)
        {
            BaseEnemy enemy = other.GetComponentInParent<BaseEnemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage, DamageType.Default, transform);
                Destroy(gameObject);
            }
        }
        else if (faction == ProjectileFaction.Enemy)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();

            if (player != null)
            {
                player.TakeDamage(damage, transform);
                Destroy(gameObject);
            }
        }
    }


    private void OnCollisionStay2D(Collision2D collision)
    {
        
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        
    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
        
    //}

    private void OnTriggerStay2D(Collider2D collision)
    {
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }
}

public enum ProjectileFaction
{
    Player,
    Enemy
}