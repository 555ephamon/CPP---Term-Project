using UnityEngine;

[RequireComponent (typeof(SpriteRenderer), typeof(Animator), (typeof(Rigidbody2D)))]
public class BaseEnemy : MonoBehaviour
{
    //private - private to the class only
    //public - public to all classes
    //protected - protected to the class and ANY derived (children) classes

    protected SpriteRenderer sr;
    protected Animator anim;
    protected Rigidbody2D rb;
    protected EnemyAudio enemyAudio;
    protected int health;
    protected bool isDead = false;
    protected bool isHit = false;
    protected bool isKnockedBack = false;
    [SerializeField] protected int maxHealth = 3;
    [SerializeField] protected float knockbackForce = 5f;
    [SerializeField] protected float knockbackDuration = 0.2f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    { 

        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        enemyAudio = GetComponent<EnemyAudio>();

        if (maxHealth <= 0)
        {
            maxHealth = 3;

            Debug.LogWarning("BaseEnemy: maxHealth not defined - setting to default of 3");        
        }
        health = maxHealth;
    }

    public virtual void TakeDamage(int damage, DamageType damageType = DamageType.Default, Transform attacker = null)
    {
        if (isDead) return;

        isHit = true;
        health -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage! Health: {health}");

        if (enemyAudio != null)
            enemyAudio.PlayHurtSound();

        ApplyKnockback(attacker);

        if (health <= 0)
        {
            isDead = true;
            if (enemyAudio != null)
                enemyAudio.PlayDeathSound();

            anim.SetBool("isDead", true);
        }

        anim.SetTrigger("hurt");
    }
    public void DestroyEnemy()
    {
        Debug.Log("DestroyEnemy animation event fired!");
        Destroy(gameObject);
    }
    protected void ApplyKnockback(Transform attacker)
    {
        if (attacker == null) return;

        float direction = Mathf.Sign(transform.position.x - attacker.position.x);

        // Fallback if both objects are at almost exactly the same X position.
        if (direction == 0)
            direction = sr.flipX ? 1f : -1f;

        CancelInvoke(nameof(EndKnockback));

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.right * direction * knockbackForce, ForceMode2D.Impulse);

        isKnockedBack = true;
        Invoke(nameof(EndKnockback), knockbackDuration);
    }

    private void EndKnockback()
    {
        isKnockedBack = false;
    }
}
 public enum DamageType
    {
        Default,
        JumpedOn,
    }