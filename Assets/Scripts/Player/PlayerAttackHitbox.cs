using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Sword hitbox detected: " + collision.name);

        BaseEnemy enemy = collision.GetComponentInParent<BaseEnemy>();

        if (enemy != null)
        {
            Debug.Log("Enemy detected!");
            enemy.TakeDamage(damage, DamageType.Default, transform.root);
        }
    }
}
