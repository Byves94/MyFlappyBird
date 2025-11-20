using UnityEngine;

public class BirdManager : MonoBehaviour
{
    [SerializeField] Rigidbody2D rigidBody;
    public float jumpForce = 10;
    public LogicManager logicManager;
    private bool isGameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicManager = GameObject.FindGameObjectWithTag("LogicManager").GetComponent<LogicManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isGameOver)
        {
            rigidBody.linearVelocity = Vector2.up * jumpForce;
        }       


        if (transform.position.y < -10 || transform.position.y > 14)
        {
            isGameOver = true;
            logicManager.GameOver();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logicManager.GameOver();
        isGameOver = true;
    }
}
