using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 viewpPosition = Camera.main.WorldToViewportPoint(transform.position);
        if (viewpPosition.y < 0f)
        {
            Destroy(gameObject);
        }
    }
}
