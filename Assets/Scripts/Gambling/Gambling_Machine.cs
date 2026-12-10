using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Gambling_Machine : MonoBehaviour
{

    public AudioSource roll_sound;
    public AudioSource win_sound;
    public AudioSource six_seven_sound;
    public AudioSource lucky_sound;
    public AudioSource staf_sound;
    public AudioSource loser_sound;
    public PlayerStats playerStats;
    public Machine_Lever lever;
    public UI_Gambling_Machine ui_Gambling_Machine;

    int mise;
    string[] gambling_values = {"7", "6", "67", "Fuck_hand", "Star", "Moon", "FA", "CHO", "AI", "0"};
    List<string> out_values = new List<string>{"0","0","0"};

    public void Rolls(bool is_player)
    {
        if (playerStats.frustration < 10)
        {
            mise = 1;
            playerStats.Add_Money(-1);
        }
        else
        {
            //ALLL INNNNNNNNNN
            mise = playerStats.money;
            playerStats.Add_Money(-playerStats.money);
            print("ALL INNNNNNNNNNN !!!!! -> " + mise);
        }

        for (int i = 0; i < 3; ++i)
        {
            out_values[i] = gambling_values[Random.Range(0, gambling_values.Length)];
        }

        print("ROLLINNNGG !!!!!");
        roll_sound.Play();
        Debug.Log("Result : "+ out_values[0]+ out_values[1]+ out_values[2]);

        StartCoroutine(Reset_Interaction(5.5f, is_player));
        StartCoroutine(ui_Gambling_Machine.SetAnimationRoll(out_values));
    }

    void Calculate_Winning_Money()
    {
        //RULES
        // three 7 multiply the mise by 7 + down your frustration
        // three 6 up your frustration
        // 67 give 67 if have 6 and 7
        // Moon give for each star 3 money
        // AI make star give 0 money
        // Fuck hand give 100 if have FA and CHO
        // AI give 50 if have 2 Fuck hand


        int win_value = 0;
        int mult_value = 0;
        int additional_value = 0;
        int additional_f = 0;

        if (out_values.Count(n => n == "7") == 3)
        {
            mult_value = 7;
            additional_f = -3;
            lucky_sound.Play();
        }
        if (out_values.Count(n => n == "6") == 3)
        {
            additional_f = 1;
        }
        if (out_values.Contains("67"))
        {
            int six = 0;
            int seven = 0;
            foreach(string value in out_values)
            {
                if (value == "6")
                    six++;
                else if (value == "7")
                    seven++;
            }
            if (six == 1 && seven == 1)
            {
                mult_value = 1;
                additional_value += 67;
                six_seven_sound.Play();
            }
        }
        if (out_values.Contains("Moon"))
        {
            int streak = 1;
            int star_value = 0;
            foreach(string value in out_values)
            {
                if (value == "Star")
                    star_value += 3;
            }
            if (out_values.Contains("AI"))
                streak = 0;
            
            additional_value += star_value * streak;
            if (star_value * streak > 0)
            {
                mult_value = 1;
                win_sound.Play();
            }
                
        }
        if (out_values.Contains("Fuck_hand"))
        {
            if (out_values.Contains("AI"))
            {
                int streak = 0;
                foreach(string value in out_values)
                {
                    if (value == "Fuck_hand")
                        streak++;
                }
                if (streak >= 2)
                {
                    additional_value += 50;
                    win_sound.Play();
                    mult_value = 1;
                }
            }
            else
            {
                int fa = 0;
                int cho = 0;
                foreach(string value in out_values)
                {
                    if (value == "FA")
                        fa++;
                    else if (value == "CHO")
                        cho++;
                }
                if (fa == 1 && cho == 1)
                {
                    additional_value += 100;
                    staf_sound.Play();
                    mult_value = 1;
                }
            }
        }

        win_value = mult_value * mise + additional_value;
        if (win_value == 0)
            loser_sound.Play();
            
        playerStats.Add_Money(win_value);

        if (win_value == 0)
            additional_f += 1;
        
        if (additional_f != 0)
            playerStats.Add_Frustration(additional_f);
    }

    IEnumerator Reset_Interaction(float time, bool is_player)
    {
        print("GOOO");
        yield return new WaitForSeconds(time - 1f);
        lever.GetComponent<Animator>().SetBool("IsPulled", false);
        yield return new WaitForSeconds(1f);
        if (is_player)
        {
            Calculate_Winning_Money();
        }
        lever.Set_Interacted(false);
        
    }
}
