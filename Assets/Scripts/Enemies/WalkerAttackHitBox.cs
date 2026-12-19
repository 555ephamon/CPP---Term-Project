using UnityEngine;

public class WalkerAttackHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Walker hitbox detected: " + collision.name);

        PlayerController player = collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            Debug.Log("Player detected!");
            player.TakeDamage(damage, transform);
        }
    }
}