using UnityEngine;

public class ToadFactory : MonoBehaviour
{
    [SerializeField] Transform spawn1;
    [SerializeField] Transform spawn2;
    [SerializeField] Transform spawn3;
    public GameObject[] toads;
    float timer = 10f;
    float spawnInterval = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(timer >= spawnInterval)
        {
            spawn();
            timer = 0f;
        }
        else
        {
            timer += Time.deltaTime;
        }
    }

    void spawn()
    {
        if(spawn1 != null && spawn2 != null && spawn3 != null && toads.Length > 0)
        {
            Instantiate(toads[Random.Range(0, toads.Length)], spawn1.position, Quaternion.identity);
            Instantiate(toads[Random.Range(0, toads.Length)], spawn2.position, Quaternion.identity);
            Instantiate(toads[Random.Range(0, toads.Length)], spawn3.position, Quaternion.identity);
        }
    }
}
