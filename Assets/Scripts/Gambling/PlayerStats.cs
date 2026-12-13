using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int money = 0;
    public TextMeshProUGUI ui_money_number;
    public TextMeshProUGUI ui_money_supplementaries;
    Coroutine v_anim_add_money;
    public int frustration = 0;

    public BreakingGambling breakingGambling;

    public FRUSTRATION_Progress_Bar ui_frustration_bar;

    public float tokenDamage = 1;


    private void Start() {
        ui_money_supplementaries.enabled = false;
        ui_money_number.text = money.ToString();
    }

    public void Add_Money(int nb)
    {
        money += nb;
        
        if (v_anim_add_money != null)
            StopCoroutine(v_anim_add_money);
        if (nb != 0)
            v_anim_add_money = StartCoroutine(anim_add_money(nb));
    }
    IEnumerator anim_add_money(int nb)
    {
        ui_money_supplementaries.enabled = true;
        string final_text;
        if (nb > 0)
        {
            final_text = " + ";
            ui_money_supplementaries.color = Color.green;
        }
        else
        {
            nb = Math.Abs(nb);
            final_text = " - ";
            ui_money_supplementaries.color = Color.red;
        }

        final_text += nb.ToString();
        ui_money_supplementaries.text = final_text;
        yield return new WaitForSeconds(1f);
        ui_money_number.text = money.ToString();
        yield return new WaitForNextFrameUnit();
        ui_money_number.text = money.ToString();
        ui_money_supplementaries.enabled = false;
    }

    public void Add_Frustration(int nb)
    {
        frustration += nb;
        print("frustration add " + nb);
        if (frustration == 11)
        {
            breakingGambling.SetUp();
        }
        
        if (frustration < 0)
            frustration = 0;

        ui_frustration_bar.refresh_frustration_ui();
    }
}
