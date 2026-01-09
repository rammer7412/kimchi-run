using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    [Header("Setting")]
    [Tooltip("How fast should the texture scroll?")]
    public float scrollSpeed = 0.8f;

    [Header("References")]
    public MeshRenderer meshRenderer;
    void Start()
    {
        
    }

    void Update()
    {
        meshRenderer.material.mainTextureOffset += new Vector2(scrollSpeed * Time.deltaTime * GameManager.Instance.CaculateGameSpeed() / 20, 0);
    }
}
