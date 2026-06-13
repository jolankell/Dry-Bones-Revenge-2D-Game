using UnityEngine;

public class SpellController : MonoBehaviour
{
    float move;
    float rotation;
    [SerializeField] float maxTravelDistance = 25f;
    Vector3 spawnPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPosition = transform.position;
        if(gameObject.CompareTag("BlueSpell"))
        {
            rotation = 50f;
        }
        else if(gameObject.CompareTag("PurpleSpell"))
        {
            rotation = 90f;
        }
        else if(gameObject.CompareTag("RedSpell"))
        {
            rotation = 70f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * move * Time.deltaTime;
        if(move < 0)    // moving left
        {
            transform.Rotate(Vector3.forward * rotation * Time.deltaTime);
        }
        else    // move > 0 - moving right
        {
            transform.Rotate(Vector3.forward * rotation * -1 * Time.deltaTime);    
        }
        
        if (Vector3.Distance(spawnPosition, transform.position) >= maxTravelDistance)
        {
            Destroy(gameObject);
        }
    }

    public void setDirection(float direction)
    {
        if(direction > 0)
        {
            if(gameObject.CompareTag("BlueSpell"))
            {
                move = 5f;
            }
            else if(gameObject.CompareTag("PurpleSpell"))
            {
                move = 9f;
            }
            else if(gameObject.CompareTag("RedSpell"))
            {
                move = 7f;
            }
        }
        else
        {
            if(gameObject.CompareTag("BlueSpell"))
            {
                move = -5f;
            }
            else if(gameObject.CompareTag("PurpleSpell"))
            {
                move = -9f;
            }
            else if(gameObject.CompareTag("RedSpell"))
            {
                move = -7f;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            DryBones script = other.GetComponent<DryBones>();
            if(script != null)
            {
                if(gameObject.CompareTag("BlueSpell"))
                {
                    script.stopJump();
                }
                else if(gameObject.CompareTag("PurpleSpell"))
                {
                    script.reduceSpeed();
                }
                else if(gameObject.CompareTag("RedSpell"))
                {
                    script.takeDamage(-1f);
                }
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("other is null");
            }
        }
    }
}
