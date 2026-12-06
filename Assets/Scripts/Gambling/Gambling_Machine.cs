using System.Collections;
using System.Linq;
using UnityEngine;

public class Gambling_Machine : MonoBehaviour
{
    public PlayerStats playerStats;
    public Machine_Lever lever;

    string[] gambling_values = {"7", "Cerise", "67", "Fuck hand", "Star", "0"};
    string[] out_values = {"0","0","0"};

    public void Rolls(bool is_player)
    {
        out_values[0] = gambling_values[Random.Range(0, gambling_values.Length - 1)];
        out_values[1] = gambling_values[Random.Range(0, gambling_values.Length - 1)];
        out_values[2] = gambling_values[Random.Range(0, gambling_values.Length - 1)];
        
        print("ROLLINNNGG !!!!!");
        Debug.Log("Result : "+ out_values[0] +" "+ out_values[1]+" "+ out_values[2]);

        StartCoroutine(Reset_Interaction(2));

        if (is_player)
        {
            Calculate_Winning_Money();
        }
    }

    void Calculate_Winning_Money()
    {
        playerStats.On_Player_Add_Money(8);
    }

    IEnumerator Reset_Interaction(float time)
    {
        yield return new WaitForSeconds(time);
        lever.is_interacted = false;
        lever.GetComponent<Animator>().SetBool("IsPulled", false);
    }
}
