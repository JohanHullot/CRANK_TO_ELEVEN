using UnityEngine;

public class StatsMob : MonoBehaviour
{
    public PlayerStats playerStats;
    float speedMultiplicator = 1;
    float strenghMultiplicator = 1;
    float healthMultiplicator = 1;

    const float defaultHealth = 10;
    float health = 1;

    const float defaultStrength = 1;
    float strengh = 1;
    
    public void SetMult(float multiplicator)
    {
        speedMultiplicator = multiplicator;
        strenghMultiplicator = multiplicator;
        healthMultiplicator = multiplicator;
    }

    public void TakeAHit(float damage, float mult)
    {
        health -= (damage + playerStats.tokenDamage)* mult;
        if (health > 0)
            return;
        
        Destroy(gameObject);
    }
}
