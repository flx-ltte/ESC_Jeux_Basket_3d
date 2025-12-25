using UnityEngine;

public class RecuperBallons : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public bool recuperationActive = false;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            recuperationActive = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            recuperationActive = false;
        }
    }
}
