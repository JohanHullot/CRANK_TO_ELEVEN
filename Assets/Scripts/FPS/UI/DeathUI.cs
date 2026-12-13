using TMPro;
using UnityEngine;

public class DeathUI : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private ComboManager score;

    void Update()
    {
        text.text = $"{score.Score:N0}";
    }
}
