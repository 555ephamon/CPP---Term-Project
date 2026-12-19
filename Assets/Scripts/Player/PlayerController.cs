using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

//ALWAYS REQUIRE THESE COMPONENTS
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(BoxCollider2D))]
[RequireComponent(typeof(Animator), typeof(GroundCheck), typeof(Shoot))]

public class PlayerController : MonoBehaviour
{
    #region Tunable Parameters

    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public int maxJumps = 2;
    public float initialPowerupDuration = 5;


    #endregion

    #region Getters and Setters
    
    //[SerializeField] private int maxLives = 5;
    //private int _lives = 3; //internal lives value
    //public int lives
    //{
    //    get { return _lives; }
    //    set
    //    {

    //        if (value >= maxLives)
    //        {
    //            _lives = maxLives;
    //        }
    //        else if (value < 0)
    //        {
    //            _lives = 0;
    //            //game over
    //            Debug.Log("Game Over");
    //        }
    //        else if (_lives > value)
    //        {
    //            _lives = value;
    //            //respawn
    //            Debug.Log("Respawn");
    //        }
    //        else
    //        {
    //            _lives = value;
    //        }
    //        Debug.Log($"Lives were changed to {_lives}");
    //    }
    //} //finalized life gating

    //private int _score;

    //public int score
    //{
    //    get { return _score; }
    //    set
    //    {
    //        _score = value;
    //        Debug.Log($"Score was changed to {_score}");
    //    }
    //}

    #endregion


    #region Component References

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D bc;
    private Animator anim;
    private GroundCheck gndChk;
    private Transform swordHitbox;
    private Vector3 swordHitboxStartPos;
    private Shoot shoot;
    private PlayerAudio playerAudio;

    #endregion

    #region Properties

    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private bool isKnockedBack = false;
    private int currentJumps = 0;
    private float currentPowerupDuration = 0;
    private float initialJumpForce;
    private float powerupJumpForce = 15;
    private Coroutine jumpForceCoroutine = null;
    private bool isDead = false;
    private bool canRangedAttack;
    [SerializeField] private float rangedAttackCooldown = 0.5f;
    private float rangedShotTimer = 0f;
  
    private Coroutine rangedAttackCoroutine;


    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //DECLARE
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        shoot = GetComponent<Shoot>();
        playerAudio = GetComponent<PlayerAudio>();
        gndChk = GetComponent<GroundCheck>();

        gndChk.Init(bc, rb);

        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        initialJumpForce = jumpForce;

        swordHitbox = transform.Find("attackHitbox");
        swordHitboxStartPos = swordHitbox.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        //if (rb.linearVelocityY <= 0f)
        //{
        //    bool isGroundedthisFrame = gndChk.CheckGround();
        //}

        //FILL REFERENCE

        if (isDead || Time.timeScale == 0f)
        {
            playerAudio.StopRunSound();
            return;
        }

        gndChk.CheckGround();

        float moveX = Input.GetAxisRaw("Horizontal");
        bool jumpPressed = Input.GetButtonDown("Jump");
        bool attackPressed = Input.GetButtonDown("Fire1");

        if (isKnockedBack)
        {
            playerAudio.StopRunSound();
            anim.SetFloat("moveX", 0f);
            anim.SetFloat("moveY", rb.linearVelocityY);
            return;
        }

        if (!isKnockedBack)
        {
            rb.linearVelocityX = moveX * moveSpeed;
        }

        if (jumpPressed && currentJumps < maxJumps && !isKnockedBack)
        {
            currentJumps++;
            gndChk.SetGroundAfterJump();
            rb.linearVelocityY = 0f;
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);
            playerAudio.PlayJumpSound();
        }

        if (moveX != 0f) SpriteFlip(moveX);
        if (gndChk.isGrounded) currentJumps = 0;

        if (gndChk.isGrounded && moveX != 0f)
        {
            playerAudio.PlayRunSound();
        }
        else
        {
            playerAudio.StopRunSound();
        }

        anim.SetBool("isGrounded", gndChk.isGrounded);
        anim.SetFloat("moveX", Mathf.Abs(moveX));
        anim.SetFloat("moveY", rb.linearVelocityY);

        if (rangedShotTimer > 0)
            rangedShotTimer -= Time.deltaTime;

        if (attackPressed)
        {
            if (canRangedAttack)
            {
                if (rangedShotTimer <= 0)
                {
                    anim.SetTrigger("rangedAttackPressed");

                    playerAudio.PlayShootSound();
                    rangedShotTimer = rangedAttackCooldown;
                }
            }
            else
            {
                anim.SetTrigger("attackPressed");
            }
        }

    }

    //FUNCTION THAT DETECTS LEFT OR RIGHT MOVEMENT, IF RIGHT, STATEMENT IS FALSE AND SPRITE DOES NOT FLIP, OTHERWISE CHANGE TO FALSE
    void SpriteFlip(float moveX)
    {
        sr.flipX = (moveX < 0f);

        Vector3 hitboxPosition = swordHitboxStartPos;

        hitboxPosition.x = Mathf.Abs(swordHitboxStartPos.x) * (sr.flipX ? -1f : 1f);

        swordHitbox.localPosition = hitboxPosition;
    }
    //{
    //    if (sr.flipX && moveX > 0f || !sr.flipX && moveX <0f)
    //    {
    //        sr.flipX = !sr.flipX;
    //   }
    //}

    public void TakeDamage(int damage, Transform attacker)
    {
        if (isDead) return;

        if (GameManager.Instance == null) return;

        GameManager.Instance.health -= damage;

        playerAudio.PlayHurtSound();
        playerAudio.StopRunSound();

        if (attacker != null)
        {
            sr.flipX = attacker.position.x < transform.position.x;
        }

        ApplyKnockback(attacker);

        if (GameManager.Instance.health <= 0)
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("isDead", true);
            anim.SetTrigger("hurt");
            return;
        }

        anim.SetTrigger("hurt");
    }

    private void ApplyKnockback(Transform attacker)
    {
        if (attacker == null) return;

        float direction;

        if (attacker.position.x < transform.position.x)
            direction = 1f; // Attacker on left: knock player right
        else
            direction = -1f; // Attacker on right: knock player left

        Debug.Log($"Attacker: {attacker.position.x}, Player: {transform.position.x}, Knockback: {direction}");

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

    public void EnableSwordHitbox()
    {
        transform.Find("attackHitbox").gameObject.SetActive(true);
    }

    public void DisableSwordHitbox()
    {
        transform.Find("attackHitbox").gameObject.SetActive(false);
    }

    public void DeathAnimationFinished()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayerDeath();
        }
    }
    public void ResetAfterRespawn()
    {
        isDead = false;

        rb.linearVelocity = Vector2.zero;

        anim.SetBool("isDead", false);
        anim.ResetTrigger("hurt");
        anim.ResetTrigger("death");
    }

    public void RangedAttack()
    {
        if (rangedAttackCoroutine != null)
        {
            StopCoroutine(rangedAttackCoroutine);
            rangedAttackCoroutine = null;

        }
        rangedAttackCoroutine = StartCoroutine(RangedAttackCoroutine());

        IEnumerator RangedAttackCoroutine()
        {
            currentPowerupDuration = initialPowerupDuration;
            canRangedAttack = true;
            Debug.Log($"canRangedAttack = true");

            while (currentPowerupDuration > 0)
            {
                currentPowerupDuration -= Time.deltaTime;
                Debug.Log($"Ranged Power Up time remaining {currentPowerupDuration}");
                yield return null;
            }
            canRangedAttack = false;
            rangedAttackCoroutine = null;
            currentPowerupDuration = 0f;

            Debug.Log("Ranged Attack Over");
        }
    }
    public void JumpForceChange()
    {
        if (jumpForceCoroutine != null)
        {
            StopCoroutine(jumpForceCoroutine);
            jumpForceCoroutine = null;
            jumpForce = initialJumpForce;
        }
        jumpForceCoroutine = StartCoroutine(JumpForceChangeCoroutine());

        IEnumerator JumpForceChangeCoroutine()
        {
            currentPowerupDuration = initialPowerupDuration + currentPowerupDuration;
            jumpForce = powerupJumpForce;

            while (currentPowerupDuration > 0)
            {
                currentPowerupDuration -= Time.deltaTime;
                Debug.Log($"Jump Power Up time remaining {currentPowerupDuration}");
                yield return null;
            }
            jumpForce = initialJumpForce;
            jumpForceCoroutine = null;
            currentPowerupDuration = 0f;
        }
    }
}



