using UnityEngine;

public class MiddlePipe : MonoBehaviour
{
    public LogicManager logicManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logicManager = GameObject.FindGameObjectWithTag("LogicManager").GetComponent<LogicManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3){
            logicManager.AddScore(1);
        }
    }
}
