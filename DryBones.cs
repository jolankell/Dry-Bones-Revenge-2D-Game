using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class DryBones : MonoBehaviour
{
    public AudioClip windSound;
    public AudioClip damageSound;
    public AudioClip throwSound;
    AudioSource audio;
    float boneCoolDown = 0f;
    float noBoneInterval = 3f;
    bool inBoneCoolDown = false;
    int fallCounter = 0;
    float speedCounter = 0f;
    float speedSlowInterval = 5f;
    float jumpCounter = 0f;
    float noJumpInterval = 5f;
    bool jump = true;
    Rigidbody2D body;
    SpriteRenderer spriteRenderer;
    Animator animator;
    [SerializeField] Transform spawnPoint;
    [SerializeField] Transform CheckPointPos;
    [SerializeField] Transform cameraTransform;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundRadius = 0.1f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask fallZoneLayer;
    [SerializeField] float jumpVelocity = 6f;
    private float speed = 4f;
    private float horizontal;
    static readonly int MoveXHash = Animator.StringToHash("MoveX");
    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    static readonly int JumpHash = Animator.StringToHash("Jump");
    static readonly int FallOffHash = Animator.StringToHash("FallOff");
    static readonly int ThrowHash = Animator.StringToHash("Throw");
    static readonly int TookDamageHash = Animator.StringToHash("TookDamage");
    bool isFallingOff;
    bool isThrowing;
    bool cameraDetached;
    Vector3 startPosition;
    bool checkPoint = false;
    Vector3 cameraLocalPosition;
    Quaternion cameraLocalRotation;
    Transform cameraOriginalParent;
    public GameObject bonePrefab;
    private float facingDirection = 1f;
    public float airSpeedMultiplier = 1.3f;
    public float respawnTime = 3f;
    public float maxHealth = 2f;  // 2 hits and dead
    public float health;
    private float damageCooldown = 3f;
    private bool isInvincible;
    private int timeInvincible = 3;
    [SerializeField] private string gameOverSceneName = "GameOver";
    private bool isGameOverTriggered;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
        startPosition = transform.position;
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        if (cameraTransform != null)
        {
            cameraOriginalParent = cameraTransform.parent;
            cameraLocalPosition = cameraTransform.localPosition;
            cameraLocalRotation = cameraTransform.localRotation;
            
        }
        else
        {
            Debug.LogWarning("Camera not set on DryBones. Falloff will not detach the camera.", this);
        }
        if (spawnPoint == null)
        {
            GameObject spawnObject = GameObject.Find("SpawnPoint");
            if (spawnObject != null)
            {
                spawnPoint = spawnObject.transform;
            }
        }
        if (spawnPoint == null)
        {
            Debug.LogWarning("SpawnPoint not set on DryBones. Respawn will use the initial position.", this);
        }
        if (groundCheck == null)
        {
            groundCheck = transform.Find("GroundCheck");
        }
        if (groundCheck == null)
        {
            Debug.LogWarning("GroundCheck not set on DryBones. Grounded checks will always be false.", this);
        }
        if (CheckPointPos == null)
        {
            GameObject spawnObject2 = GameObject.Find("CheckPoint");
            if (spawnObject2 != null)
            {
                CheckPointPos = spawnObject2.transform;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {  
        if (isGameOverTriggered)
        {
            return;
        }

        if (cameraTransform != null)
        {
            cameraTransform.position = new Vector3(transform.position.x, transform.position.y, -10f);
        }
        
        if (health <= 0)
        {
            return;
        }
        if (isFallingOff)
        {
            if (respawnTime <= 0f)
            {
                Respawn();
                respawnTime = 3f;
            }
            else
            {
                respawnTime -= Time.deltaTime;
                return;
            }
        }
        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;
            if(damageCooldown < 0)
            {
                isInvincible = false;
            }
        }
        // handle jump if space was pressed last frame
        bool isGrounded = groundCheck != null &&
            Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer) != null;
        float moveX = 0f;
        
        float currentSpeed = isGrounded ? speed : speed * airSpeedMultiplier;

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            // move right
            body.linearVelocity = new Vector2(currentSpeed, body.linearVelocity.y);
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = true;
            }
            moveX = 1f;
            facingDirection = 1f;

        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        {
            // move left
            body.linearVelocity = new Vector2(-currentSpeed, body.linearVelocity.y);
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = false;
            }
            moveX = -1f;
            facingDirection = -1f;
        }
        else
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }
        if (animator != null)
        {
            animator.SetFloat(MoveXHash, moveX);
            animator.SetBool(IsMovingHash, moveX != 0f);
            animator.SetBool(IsGroundedHash, isGrounded);
        }
        if (jump)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
            {
                //Debug.Log("In jump conditional, space pressed");
                audio.Play();
                // jump
                body.linearVelocity = new Vector2(body.linearVelocity.x, jumpVelocity);
                if (animator != null && !isInvincible)
                {
                    animator.SetTrigger(JumpHash);
                }
                if ((body.constraints & RigidbodyConstraints2D.FreezePositionY) != 0)
                {
                    Debug.LogWarning("Rigidbody2D has Freeze Position Y enabled. Jump won't move.", this);
                }
                if (body.bodyType != RigidbodyType2D.Dynamic)
                {
                    Debug.LogWarning("Rigidbody2D is not Dynamic. Jump won't move.", this);
                }
            }
            if(Keyboard.current.spaceKey.wasReleasedThisFrame && body.linearVelocity.y > 0f)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * 0.5f);
            }    
        }
        else    // jump == false
        {
            jumpCounter += Time.deltaTime;
        }
        if(inBoneCoolDown == false)
        {
            if(Mouse.current.leftButton.wasPressedThisFrame)
            {
                StartThrow();
                inBoneCoolDown = true;
                AudioSource.PlayClipAtPoint(throwSound, transform.position);
            }
        }
        else    // inBoneCoolDown == true
        {
            boneCoolDown += Time.deltaTime;
            if(boneCoolDown >= noBoneInterval)
            {
                boneCoolDown = 0f;
                inBoneCoolDown = false;
            }
        }
        if(jumpCounter >= noJumpInterval)
        {
            jump = true;
            jumpCounter = 0f;
        }
        if(speed == 2f)
        {
            speedCounter += Time.deltaTime;
        }
        if(speedCounter >= speedSlowInterval)
        {
            speed *= 2;
            speedCounter = 0f;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isFallingOff)
        {
            return;
        }
        if ((fallZoneLayer.value & (1 << other.gameObject.layer)) == 0)
        {
            return;
        }
        StartFallOff();
    }

    void OnBecameInvisible()
    {
        if (!isFallingOff)
        {
            return;
        }
    }

    void StartFallOff()
    {
        fallCounter++;
        if(fallCounter == 3)
        {
            takeDamage(-10);
        }
        isFallingOff = true;
        transform.SetParent(null);
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        if (cameraTransform != null && !cameraDetached && cameraTransform.parent == transform)
        {
            cameraOriginalParent = cameraTransform.parent;
            cameraLocalPosition = cameraTransform.localPosition;
            cameraLocalRotation = cameraTransform.localRotation;
            cameraTransform.SetParent(null, true);
            cameraDetached = true;
        }
        if (animator != null)
        {
            animator.SetTrigger(FallOffHash);
        }
        AudioSource.PlayClipAtPoint(windSound, transform.position);
    }


    public void markCheckPoint()
    {
        checkPoint = true;
        fallCounter = 0;
    }

    void Respawn()
    {
        if(fallCounter == 3)
        {
            return;
        }
        else if(health > 0)
        {
            if(checkPoint == false)
            {
                Vector3 targetPosition = spawnPoint != null ? spawnPoint.position : startPosition;
                transform.position = targetPosition;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
                if (animator != null)
                {
                    animator.ResetTrigger(FallOffHash);
                    animator.SetFloat(MoveXHash, 0f);
                    animator.SetBool(IsMovingHash, false);
                    animator.Play("Idle", 0, 0f);
                    //transform.localScale = new Vector3(1f, 1f, 1f);
                }
                if (cameraDetached && cameraTransform != null)
                {
                    Transform parent = cameraOriginalParent != null ? cameraOriginalParent : transform;
                    cameraTransform.SetParent(parent, true);
                    cameraTransform.localPosition = cameraLocalPosition;
                    cameraTransform.localRotation = cameraLocalRotation;
                    cameraDetached = false;
                }    
            }
            else    // checkPoint == true
            {
                Vector3 targetPosition = CheckPointPos != null ? CheckPointPos.position : startPosition;
                transform.position = targetPosition;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
                if (animator != null)
                {
                    animator.ResetTrigger(FallOffHash);
                    animator.SetFloat(MoveXHash, 0f);
                    animator.SetBool(IsMovingHash, false);
                    animator.Play("Idle", 0, 0f);
                    //transform.localScale = new Vector3(1f, 1f, 1f);
                }
                if (cameraDetached && cameraTransform != null)
                {
                    Transform parent = cameraOriginalParent != null ? cameraOriginalParent : transform;
                    cameraTransform.SetParent(parent, true);
                    cameraTransform.localPosition = cameraLocalPosition;
                    cameraTransform.localRotation = cameraLocalRotation;
                    cameraDetached = false;
                }  
            }
            isFallingOff = false;
            body.WakeUp();
        }
    }


    void StartThrow()
    {
        if (isFallingOff)
        {
            return;
        }
        if (isThrowing)
        {
            return;
        }
        isThrowing = true;
        if (animator != null)
        {
            animator.SetTrigger(ThrowHash);
            return;
        }
        SpawnBone();
    }

    public void SpawnBone()
    {
        if (bonePrefab == null)
        {
            Debug.LogWarning("Bone prefab not set on DryBones. Cannot throw.", this);
            return;
        }
        BoneObject obj = Instantiate(bonePrefab, transform.position, Quaternion.identity).GetComponent<BoneObject>();
        obj.Launch(facingDirection, Vector2.zero);
    }

    public void EndThrow()
    {
        isThrowing = false;
    }

    public void stopJump()
    {
        jump = false;
    }

    public void reduceSpeed()
    {
        speed /= 2;
    }
  
    public void takeDamage(float dmgTaken)
    {
        AudioSource.PlayClipAtPoint(damageSound, transform.position);
        if (dmgTaken < 0)
        {
            if(isInvincible)
            {
                return;
            }
            if (health == 2){
                animator.SetTrigger(TookDamageHash);
            }
            isInvincible = true;
            damageCooldown = timeInvincible;
            
            animator.ResetTrigger("Jump");
        }
        health = Mathf.Clamp(health + dmgTaken, 0, maxHealth);
        if (health <= 0f)
        {
            Respawn();
            return;
        }
        if (health == 1)
        {
           StartCoroutine(ShrinkAfterAnimation());
        }
    }
/*
    void TriggerGameOver()
    {
        if (isGameOverTriggered)
        {
            return;
        }

        isGameOverTriggered = true;
        SceneManager.LoadScene(gameOverSceneName);
    }
*/
    // this waits until damage animation is complete to shrink DryBones
    private IEnumerator ShrinkAfterAnimation()
    {
        // Wait for the damage animation to start
        while (!animator.GetCurrentAnimatorStateInfo(0).IsTag("Damage"))
        {
            yield return null;
        }

        // Wait for it to finish
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length + 0.1f);
        Transform parent = transform.parent;
        transform.SetParent(null);
        transform.localScale = new Vector3(0.7f, 0.7f, 0.7f); // scale factor can change to whatever is wanted
        transform.SetParent(parent);
    }
}
