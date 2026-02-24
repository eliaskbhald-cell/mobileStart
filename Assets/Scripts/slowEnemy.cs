using UnityEngine;


public class slowEnemy : BaseEnemy
{
    void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 2f;
        }
    }
void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
   
