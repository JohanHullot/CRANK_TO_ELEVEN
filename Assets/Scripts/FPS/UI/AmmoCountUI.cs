using TMPro;
using UnityEngine;

public class AmmoCountUI : MonoBehaviour
{
    [SerializeField] private AmmoManager manager;
    [SerializeField] private TMP_Text counter;
    

    void OnEnable()
    {
        manager.OnAmmoChange += UpdateCount;
    }

    void OnDisable()
    {
        manager.OnAmmoChange -= UpdateCount;
    }

    private void UpdateCount()
    {
        counter.text = $"X {manager.Count}";
    }
}
