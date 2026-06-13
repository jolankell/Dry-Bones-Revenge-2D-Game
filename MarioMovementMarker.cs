using UnityEngine;

public class MarioMovementMarker : MonoBehaviour
{
    bool move = false;
    MarioController marioController;
    GameObject mario;
    public GameUIHandler gameUIHandler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mario = GameObject.Find("Mario");
        marioController = mario.GetComponent<MarioController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            if(move == false)
            {
                gameUIHandler.turnOnHealthBar();
                marioController.startMoving();
                move = true;
            }
        }
    }
}
