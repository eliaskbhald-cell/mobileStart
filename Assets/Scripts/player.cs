using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class player : MonoBehaviour
{
    public DodgerAttributes dodger1;
    [SerializeField] float speed = 5f;
    Rigidbody2D rb;
    [SerializeField] inputSystem inputSystem;
    [SerializeField] TextMeshProUGUI healthText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        dodger1 = new DodgerAttributes(100, 100, 0);
        UpdateHealthText();
    }

    // Update is called once per frame
    void Update()
    {
        float moveDirection = 0;
        Vector2 screenPos;

        if (inputSystem.isPressing(out screenPos))
        {
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            if (touchPosition.x < transform.position.x)
            {
                moveDirection = -1; // Move left
            }
            else if (touchPosition.x > transform.position.x)
            {
                moveDirection = 1; // Move right
            }
        }
         Vector3 viewpPosition = Camera.main.WorldToViewportPoint(rb.position);
            if ((viewpPosition.x <= 0f && moveDirection == -1) || (viewpPosition.x >= 1f && moveDirection == 1))
            {
                moveDirection = 0; // Prevent moving out of bounds
            }

            rb.linearVelocityX = moveDirection * speed;
        
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            dodger1.health -= 25;
            UpdateHealthText();
    
            if (dodger1.health <= 0)
            {
                SceneManager.LoadScene(0);
            }
            Debug.Log("Collided with Enemy! Health: " + dodger1.health);
            Destroy(collision.gameObject);
        }
    }

    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {dodger1.health}";
        }
    }

    
}
