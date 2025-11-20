using UnityEngine;

public class MovePipes : MonoBehaviour
{
    public float moveSpeed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + Vector3.left * moveSpeed * Time.deltaTime;

        if(transform.position.x < -25)
        {
            Destroy(gameObject);
        }
    }
}
