using System;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    void OnEnable()
    {
        ComboManager.OnScoreUpdate += UpdateScore;
    }

    void OnDisable()
    {
        ComboManager.OnScoreUpdate -= UpdateScore;
    }

    private void UpdateScore(int score)
    {
        text.text = $"{score:N0}";
    }
}
