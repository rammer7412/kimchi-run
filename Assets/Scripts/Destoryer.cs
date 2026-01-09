using UnityEngine;

public class Destoryer : MonoBehaviour
{

    void Start()
    {
        
    }


    void Update()
    {
        if (transform.position.x < -15)
        {
            Destroy(gameObject);
        }
    }
}
