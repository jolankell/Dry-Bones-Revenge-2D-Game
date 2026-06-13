using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class MarioController : MonoBehaviour
{
    public AudioSource mainMusic;
    public AudioSource bossMusic;
    public AudioClip shootSound;
    public AudioClip damageSound;
    public AudioClip deathSound;
    int shoot = 0;
    Vector3 spellPos;
    bool move = false;
    bool isPaused = false;
    float pause = 0f;
    float pauseInterval = 2f;
    float speed;
    Rigidbody2D body;
    public GameObject[] spells;
    GameObject spell;
    SpellController spellController;
    public float health;
    public float maxHealth = 12f;
    Animator animator;
    Transform target;
    public Transform[] points;
    public int startingPoint;
    private int i;
    private bool isPatrolling;
    private float moveX = -1f;
    private bool isDefeated = false;
    SpriteRenderer spriteRenderer;
    private bool isGameWonTriggered = false;
    public UIDocument UIDoc;
    public GameManager manager;
    public GameObject managerObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        speed = 5.5f;
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        transform.position = points[startingPoint].position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        managerObject = GameObject.Find("GameManager");
        manager = managerObject.GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if(move) 
        {
            if (isPaused)
            {
                pause += Time.deltaTime;
                if (pause >= pauseInterval)
                {
                    pause = 0f;
                    isPaused = false; // Time to move again!
                    animator.SetBool("castSpell", false);
                }
            }
            else    // if we are not paused from shooting a spell
            {
                isPatrolling = true;
                animator.SetBool("Patrolling", isPatrolling);
                // Checking the distance between the platform and the target point
                if (Vector2.Distance(transform.position, points[i].position) < 0.5f)
                {
                    i++; // Increase the index to move to the next point
                    if (i == points.Length) // Check if the platform reached the last point
                    {
                        i = 0; // Reset the index
                        moveX = -1f;
                    }
                    else
                    {
                        moveX = 1f;
                    }
                    if(shoot > 0)
                    {
                        AudioSource.PlayClipAtPoint(shootSound, transform.position);
                        isPaused = true;
                        animator.SetBool("castSpell", true);
                        isPatrolling = false;
                        animator.SetBool("Patrolling", isPatrolling);
                    }
                    else
                    {
                        shoot++;
                    }
                }
                animator.SetFloat("MoveX", moveX);
                // Moving the platform to the point position with index "i"
                transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
            }
        }
    }

    void FixedUpdate()
    {

    }
    public void spawnSpell()
    {
        //AudioSource.PlayClipAtPoint(shootSound, transform.position);
        spellPos = transform.position;
        spellPos[0] += moveX;
        spell = Instantiate(spells[Random.Range(0, 3)], spellPos, Quaternion.identity);
        spellController = spell.GetComponent<SpellController>();
        spellController.setDirection(moveX);
        animator.SetBool("castSpell", false);
    }

    public void startMoving()
    {
        mainMusic.Stop();
        bossMusic.Play();
        move = true;
    }

    public void OnCollisionEnter2D(Collision2D collision )
    {
        
        if (isDefeated)
        {
            return;
        }

        DryBones player = collision.gameObject.GetComponent<DryBones>();
        if (player != null)
        {
            player.takeDamage(-1);
        }
        
        
    }

    public void takeDamage(int dmgTaken)
    {
        health = Mathf.Clamp(health + dmgTaken, 0, maxHealth);
        //Debug.Log("Mario now has " + health + " Health");
        if(health <= 0)
        {
            die();
        }
        else
        {
            AudioSource.PlayClipAtPoint(damageSound, transform.position);
        }
    }

    void die()
    {
        if (move == false)
        {
            return;
        }

        move = false;
        animator.SetBool("castSpell", false);
        isPatrolling = false;
        animator.SetBool("Patrolling", isPatrolling);

        Collider2D[] colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }
        animator.SetBool("dead", true);
        body.gravityScale = 6f;
        AudioSource.PlayClipAtPoint(deathSound, transform.position);
        //triggerGameWon();
    }

    void triggerGameWon()
    {
        if (isGameWonTriggered)
        {
            return;
        }
        manager.MarioDead();
        isGameWonTriggered = true;
       
    }
}
