using UnityEngine;
using TMPro;


public class GameManager : MonoBehaviour
{
    [SerializeField] public GameObject[] enemyTypes;
    public DodgerAttributes dodger1;
   public GameObject enemyPrefab;
   [SerializeField] float spawnRate;
   bool gameStarted = false;
   int score = 0;
   Vector2 screenPosition;
   [SerializeField] TextMeshProUGUI scoreText;

    void Start()
    {
        UpdateText(score);
    }

    void spawnEnemy()
    {
        int randomEnemy = Random.Range(0, enemyTypes.Length);
        float randomX = Random.Range(0f, 1f);
       Vector3 viewportPosition = new Vector3(randomX, 1f);
       Vector2 worldPosition = Camera.main.ViewportToWorldPoint(viewportPosition);
       Instantiate(enemyTypes[randomEnemy], worldPosition, Quaternion.identity);
       score++;
       if (dodger1 != null)
       {
           dodger1.score = score;
       }
       UpdateText(score);


    }

 
    void startSpawning()
    {
        InvokeRepeating("spawnEnemy", 0.5f, spawnRate);
    }
   
   private void Update()
    {
        if (transform.GetComponent<inputSystem>().isPressing(out screenPosition) && !gameStarted)
        {
            startSpawning();
            gameStarted = true;
        }

    }

    void UpdateText(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

   
}
