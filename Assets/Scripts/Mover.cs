using UnityEngine;

public class Mover : MonoBehaviour
{
    [Header("Setting")]
    public float moveSpeed = 4f;

    void Start()
    {
        
    }

    void Update()
    {
        transform.position += Vector3.left * GameManager.Instance.CaculateGameSpeed() * Time.deltaTime;
    }
}
