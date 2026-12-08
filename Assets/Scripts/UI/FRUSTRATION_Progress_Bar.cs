using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FRUSTRATION_Progress_Bar : MonoBehaviour
{
    public PlayerStats playerStats;

    public List<GameObject> list_image;
    public GameObject last;
    public TextMeshProUGUI text;


    private void Start() {
        refresh_frustration_ui();
    }
    public void refresh_frustration_ui() {
        if (last != null)
            last.SetActive(false);
        list_image[11 - playerStats.frustration].SetActive(true);
        last = list_image[11 - playerStats.frustration];
        text.text = playerStats.frustration.ToString();
        
        print(playerStats.frustration);
        if (playerStats.frustration == 0)
            text.color = new Color(0.15f,0.85f, 0.3f);
        else if (playerStats.frustration == 11)
            text.color = new Color(0.96f,0.1f,0.1f);
        else
            text.color = Color.black;
    }

}
