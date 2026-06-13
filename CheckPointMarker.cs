using UnityEngine;

public class CheckPointMarker : MonoBehaviour
{
    public AudioClip audio;
    public ParticleSystem particleEffect;
    bool checkPoint = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            DryBones controller = other.GetComponent<DryBones>();
            if (controller != null)
            {
                if(checkPoint == false)
                {
                    AudioSource.PlayClipAtPoint(audio, transform.position);
                    controller.markCheckPoint();
                    GameObject gameObject = GameObject.Find("CheckPointBall");
                    SpriteRenderer ballColor = gameObject.GetComponent<SpriteRenderer>();
                    ballColor.material.color = Color.green;
                    particleEffect.Play();
                    checkPoint = true;
                }
            }
        }
    }
}
