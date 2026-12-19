using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class RangedEnemy : BaseEnemy
{
    [SerializeField] private float fireRate = 1.0f; // Time in seconds between shots
    [SerializeField] private float detectionRange = 5;
    [SerializeField] private float xVel = 2.0f;
    private bool isAttacking = false;
    private Transform player;
    private float timeSinceLastShot = 0.0f;
    private Shoot shoot;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();

        shoot = GetComponent<Shoot>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogWarning("TurretEnemy: Player not found!");


        if (fireRate <= 0)
        {
            fireRate = 1.0f; // Default fire rate if not set
            Debug.LogWarning("TurretEnemy: Fire rate not defined - setting to a default of 1 second");
        }

        shoot.OnShotFired += (velocity) => timeSinceLastShot = 0.0f; // Subscribe to the OnShotFired event
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            rb.linearVelocityX = 0;
            return;
        }

        if (isKnockedBack)
            return;

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject == null) return;

            player = playerObject.transform;
        }

        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        // Stay still for the entire firing animation.
        if (isAttacking)
        {
            rb.linearVelocityX = 0;
            anim.SetBool("isMoving", false);

            if (stateInfo.IsName("EnemyAttack") && stateInfo.normalizedTime >= 1f)
            {
                isAttacking = false;
                timeSinceLastShot = 0f;
            }
            else if (stateInfo.IsName("EnemyHurt"))
            {
                isAttacking = false;
                timeSinceLastShot = 0f;
            }

            if (isAttacking) return;
        }

        // Cooldown counts while the enemy is patrolling.
        timeSinceLastShot += Time.deltaTime;

        float distance = Vector2.Distance(player.position, transform.position);

        // Fire when the player is nearby and the cooldown is ready.
        if (distance <= detectionRange && timeSinceLastShot >= fireRate)
        {
            rb.linearVelocityX = 0;
            sr.flipX = player.position.x < transform.position.x;

            isAttacking=true;
            anim.SetTrigger("fire");
        }
        else
        {
            // Otherwise, keep patrolling.
            rb.linearVelocityX = sr.flipX ? -xVel : xVel;
        }

        anim.SetBool("isMoving", Mathf.Abs(rb.linearVelocityX) > 0.01f);

        //if (stateInfo.IsName("Idle"))
        //{
        //    timeSinceLastShot += Time.deltaTime;

        //    if(distanceX <= detectionRange && player.transform.position.x > currentPos.x)
        //    {
        //        if (timeSinceLastShot >= fireRate)
        //        {
        //            anim.SetTrigger("fire");
        //            timeSinceLastShot = 0.0f;
        //            sr.flipX = false;
        //        }
        //    }

        //    else if (distanceX <= detectionRange && player.transform
        //    .position.x < currentPos.x)
        //    {
        //        if (timeSinceLastShot >= fireRate)
        //        {
        //            anim.SetTrigger("fire");
        //            timeSinceLastShot = 0.0f;
        //            sr.flipX = true;
        //        }
        //    }
        //}
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Barrier"))
        {
            anim.SetTrigger("turn");
            sr.flipX = !sr.flipX;
        }
    }
}
