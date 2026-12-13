using System;
using Unity.VisualScripting;
using UnityEngine;

public class ComboManager : MonoBehaviour
{
    [SerializeField] private ShootAnimationController anim;
    [SerializeField] private float comboResetTime;
    [SerializeField] private float maxSpeedMultiplier;
    [SerializeField] private float comboToMultiplierRatio;

    private float speedMultiplier;
    private float combo = 0;
    private double lastHitTime;
    private float score = 0;

    public float Combo {get{return combo;}}
    public float Score {get{return score;}}

    public static event Action<int> OnScoreUpdate;

    void Awake()
    {
        speedMultiplier = anim.SpeedMultiplier;
    }

    void OnEnable()
    {
        TriggerMob.OnTokenHit += UpdateCombo;
        StatsMob.OnEnnemyKill += UpdateScore;
    }

    void OnDisable()
    {
        TriggerMob.OnTokenHit -= UpdateCombo;
        StatsMob.OnEnnemyKill -= UpdateScore;
    }

    private void UpdateAnimSpeed()
    {
        speedMultiplier += combo / comboToMultiplierRatio;
        if (speedMultiplier > maxSpeedMultiplier)
        {
            speedMultiplier = maxSpeedMultiplier;
        }
        anim.SpeedMultiplier = speedMultiplier;
        anim.UpdateSpeed();

        Debug.Log("SPEED : X" + speedMultiplier);
    }

    private void UpdateScore()
    {
        score += combo * 10;
        OnScoreUpdate?.Invoke((int)score);
    }

    private void UpdateCombo()
    {
        if (combo == 0)
        {
            combo = 1;
            lastHitTime = Time.timeAsDouble;
            return;
        }
        else
        {
            double hitTime = Time.timeAsDouble;
            double elapsedTime = hitTime - lastHitTime;

            if (elapsedTime > comboResetTime)
            {
                combo = 1;
            }
            else
            {
                combo += 1;
                lastHitTime = Time.timeAsDouble;
            }
        }

        UpdateAnimSpeed();
    }
}
