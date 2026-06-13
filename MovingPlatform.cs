using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed;         // Speed of the platform
    public int startingPoint;    // Starting index (e.g., 0 or 1)
    public Transform[] points;  // Array of transform points to move between
    private Transform originalParent;
    private int i; // Index of the array

    void Start()
    {
        // Setting the position of the platform to the position of one of the points
        transform.position = points[startingPoint].position;
    }

    void Update()
    {
        // Checking the distance between the platform and the target point
        if (Vector2.Distance(transform.position, points[i].position) < 0.02f)
        {
            i++; // Increase the index to move to the next point
            if (i == points.Length) // Check if the platform reached the last point
            {
                i = 0; // Reset the index
            }
        }
    
        // Moving the platform to the point position with index "i"
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

    // Moving the Player with Platforms
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.position.y > transform.position.y)
        {
            originalParent = collision.transform.parent; // cache before reparenting
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.SetParent(originalParent); // restore original parent
    }
}
