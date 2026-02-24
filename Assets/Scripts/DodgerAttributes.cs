using UnityEngine;

public class DodgerAttributes
{
   public  int health;
    public int maxHealth;
    public int score;

    public DodgerAttributes(int currentHealth, int currentMaxHealth, int currentScore)
{
    health = currentHealth;
    maxHealth = currentMaxHealth;
    score = currentScore;
}

}
