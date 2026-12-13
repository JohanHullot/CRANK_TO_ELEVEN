using System;
using UnityEngine;
using UnityEngine.AI;

public class StatsMob : MonoBehaviour
{
    public PlayerStats playerStats;
    float speedMultiplicator = 1;
    float strenghMultiplicator = 1;
    float healthMultiplicator = 1;

    float speedAdditional = 0;
    float strenghAdditional = 0;
    float healthAdditional = 0;

    public float defaultSpeed = 5;

    public float defaultStrength = 1;
    float strengh = 1;

    public static event Action OnEnnemyKill;
    
    public float defaultHealth = 10;
    float health = 1;

    public AttackMob attackMob;
    public AudioSource outch_sound;

    private void Start() {
        UpdateStats();
    }



    public void SetMult(float spMult, float stMult,float hMult)
    {
        speedMultiplicator = spMult;
        strenghMultiplicator = stMult;
        healthMultiplicator = hMult;

        UpdateStats();
    }

    public void AddMult(float spMult, float stMult,float hMult)
    {
        speedMultiplicator += spMult;
        strenghMultiplicator += stMult;
        healthMultiplicator += hMult;
        print(speedMultiplicator + " " + strenghMultiplicator + " " + healthMultiplicator);
        UpdateStats();
    }

    public void SetPlus(float spAdd, float stAdd,float hAdd)
    {
        speedAdditional = spAdd;
        strenghAdditional = stAdd;
        healthAdditional = hAdd;

        UpdateStats();
    }

    public void AddPlus(float spAdd, float stAdd,float hAdd)
    {
        speedAdditional += spAdd;
        strenghAdditional += stAdd;
        healthAdditional += hAdd;

        UpdateStats();
    }

    void UpdateStats()
    {
        GetComponent<Animator>().speed = speedMultiplicator * 2 + (speedAdditional/defaultSpeed);
        GetComponent<NavMeshAgent>().speed = (defaultSpeed - 2) + (2 * speedMultiplicator) + speedAdditional;
        GetComponent<NavMeshAgent>().acceleration = defaultSpeed * (speedMultiplicator / 2) + speedAdditional / 2;

        strengh = defaultStrength * strenghMultiplicator + strenghAdditional;
        health = defaultHealth * healthMultiplicator + healthAdditional;

        AttackMob a_m = GetComponent<AttackMob>();
        a_m.damage = strengh;
        a_m.time_anim = a_m.default_time_anim / (speedMultiplicator + (speedAdditional/defaultSpeed));
        a_m.timing_anim = a_m.default_timing_anim * (a_m.time_anim / a_m.default_time_anim);
    }


    public void TakeAHit(float damage, float mult)
    {
        health -= (damage + playerStats.tokenDamage)* mult;
        outch_sound.Play();
        if (health > 0)
            return;
        
        OnEnnemyKill?.Invoke();
        Destroy(gameObject);
    }

    public void PlayerTakeDamage()
    {
        playerStats.AddHealth(-(attackMob.damage + strengh + strenghAdditional));
    }
}
