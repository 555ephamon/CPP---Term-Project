using UnityEngine;

public class WalkerEnemy : BaseEnemy
{
    [SerializeField] private float xVel = 2.0f;
    [SerializeField] private float chaseSpeed = 3.0f;
    [SerializeField] private float detectionRange = 5.0f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackCooldown = 1.0f;
    [SerializeField] private int attackDamage = 10;
    private bool touchingBarrier = false;
    private Transform attackHitbox;
    private Vector3 attackHitboxStartPos;
    private float attackTimer = 0.0f;
    private Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();

        attackHitbox = transform.Find("AttackHitbox");
        attackHitboxStartPos = attackHitbox.localPosition;


        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogWarning("WalkerEnemy: Player not found!");
    }

    // Update is called once per frame
    void Update()
    {
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("EnemyHurt"))
        {
            attackHitbox.gameObject.SetActive(false);
        }

        if (player == null)
        {
            FindPlayer();
            return;
        }

        if (isDead)
        {
            rb.linearVelocityX = 0;
            UpdateAnimation();
            return;
        }

        if (isKnockedBack)
        {
            UpdateAnimation();
            return;
        }

        //enemy stops when attacking
        if (stateInfo.IsName("EnemyAttack"))
        {
            rb.linearVelocityX = 0;
            UpdateAnimation();
            return;
        }

        attackTimer += Time.deltaTime;

        //Attack Logic
        if (player != null)
        {
            float distanceX = player.position.x - transform.position.x;
            float distanceY = player.position.y - transform.position.y;

            if (Mathf.Abs(distanceX) <= detectionRange && Mathf.Abs(distanceY) <= detectionRange)
            {
                // Face the player
                sr.flipX = distanceX > 0;

                UpdateAttackHitboxPosition();

                // Check if the player is within attack range
                if (Mathf.Abs(distanceX) <= attackRange)
                {
                    rb.linearVelocityX = 0;

                    if (attackTimer >= attackCooldown)
                    {
                        Debug.Log("Enemy is triggering attack!");
                        anim.SetTrigger("attack");
                        attackTimer = 0.0f;
                    }
                }
                else
                {
                    // Chase the player
                    rb.linearVelocityX = sr.flipX ? chaseSpeed : -chaseSpeed;
                }

                UpdateAnimation();
                return;
            }
        }

        // Player is outside detection range: continue patrolling.
        rb.linearVelocityX = sr.flipX ? xVel : -xVel;

        UpdateAnimation();

        //AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        //if (stateInfo.IsName("EnemyWalk"))
        //{
        //if(sr.flipX)
        //{
        //    rb.linearVelocityX =-xVel;
        //}
        //else
        //{
        //    rb.linearVelocityX = xVel;
        //}

        //Ternary operator allows for above if else statement in one line:
        //essentially, if true we go in one direction, if not, we got he other direction

        //rb.linearVelocityX = sr.flipX ? -xVel : xVel;

        //}
    }

    //public override void TakeDamage(int damage, DamageType damageType = DamageType.Default)
    //{
    //    AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

    //    if (stateInfo.IsName("EnemyDeath"))
    //    {
    //        //if the enemy is already in death animation then ignore further damage
    //        return;
    //    }
    //    else
    //    {
    //        anim.SetTrigger("death");
    //    }

    //    base.TakeDamage(damage, damageType);
    //}

    private void UpdateAnimation()
    {
        anim.SetBool("isMoving", Mathf.Abs(rb.linearVelocityX) > 0.01f);

        if (Mathf.Abs(rb.linearVelocityX) > 0.01f)
        {
            anim.SetFloat("animationSpeed", Mathf.Abs(rb.linearVelocityX) / xVel);
        }
    }

    private void UpdateAttackHitboxPosition()
    {
        Vector3 hitboxPosition = attackHitboxStartPos;

        hitboxPosition.x = Mathf.Abs(attackHitboxStartPos.x) * (sr.flipX ? 1f : -1f);

        attackHitbox.localPosition = hitboxPosition;
    }

    public void EnableAttackHitbox()
    {
        transform.Find("AttackHitbox").gameObject.SetActive(true);
    }

    public void DisableAttackHitbox()
    {
        transform.Find("AttackHitbox").gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Barrier"))
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName("EnemyAttack"))
                return;

            sr.flipX = !sr.flipX;
            UpdateAttackHitboxPosition();
        }
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }
}
