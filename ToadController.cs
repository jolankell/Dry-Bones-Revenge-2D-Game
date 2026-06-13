using UnityEngine;

public class ToadController : MonoBehaviour
{
    public float speed;
    Rigidbody2D body;
    Animator animator;
    bool isDefeated;
    public AudioClip audio1;
    public AudioClip audio2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioSource.PlayClipAtPoint(audio2, transform.position);
        speed = 1f;
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("jump", false);
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < -20)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (!isDefeated)
        {
            body.linearVelocity = new Vector2(-speed, body.linearVelocity.y);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("JumpPoint"))
        {
            animator.SetBool("jump", true);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        
    
        DryBones player = collision.gameObject.GetComponent<DryBones>();

        if (player != null)
        {
            player.takeDamage(-1);
        }

        if (isDefeated)
        {
            return;
        }

        if(collision.gameObject.CompareTag("Ground"))
        {
            animator.SetBool("jump", false);
        }
        else if(collision.gameObject.CompareTag("Mario"))
        {
            HitByBone();
        }
    }

    public void HitByBone()
    {
        AudioSource.PlayClipAtPoint(audio1, transform.position);
        if (isDefeated)
        {
            return;
        }

        isDefeated = true;
        animator.SetBool("jump", false);

        Collider2D[] colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }
        body.linearVelocity = new Vector2(0f, -4f);
    }
}
