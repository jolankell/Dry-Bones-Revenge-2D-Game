using UnityEngine;
public class BoneObject : MonoBehaviour
{
    public float initialForce;
    public float ttl = 5; // time to live
    [SerializeField] float maxTravelDistance = 25f;
    private Rigidbody2D body;
    public float facingDirection = 1f;
    private bool launched;
    Vector3 spawnPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        spawnPosition = transform.position;
        if (!launched)
        {
            body.linearVelocity = Vector2.right * (initialForce * facingDirection);
            launched = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        ttl -= Time.deltaTime;
        if(ttl <= 0)
        {
            Destroy(this.gameObject);
            return;
        }

        if (Vector3.Distance(spawnPosition, transform.position) >= maxTravelDistance)
        {
            Destroy(gameObject);
        }

        
    }

    public void Launch(float direction, Vector2 inheritedVelocity)
    {
        if (body == null)
        {
            body = GetComponent<Rigidbody2D>();
        }
        facingDirection = direction;
        spawnPosition = transform.position;
        body.linearVelocity = inheritedVelocity + Vector2.right * (initialForce * facingDirection);
        launched = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryHitToad(other.gameObject);
        TryHitMario(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryHitToad(collision.gameObject);
        
    }

    void TryHitToad(GameObject target)
    {
        ToadController toad = target.GetComponentInParent<ToadController>();
        if (toad == null)
        {
            return;
        }

        toad.HitByBone();
        Destroy(gameObject);
    }
    void TryHitMario(GameObject target)
    {
        MarioController mario = target.GetComponent<MarioController>();
        Debug.Log("Enemy component found: " + (mario != null)); // Is enemy being found?
        if (mario == null)
        {
           return;
        }
        mario.takeDamage(-1);
        Debug.Log("Projectile collision with " + target.gameObject);
        Destroy(gameObject);
    }

}
