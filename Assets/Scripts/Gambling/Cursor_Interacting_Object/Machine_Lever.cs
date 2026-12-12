using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Machine_Lever : Cursor_Interacting_Object
{
    public Gambling_Machine gamblingMachine;
    public AudioSource button_pressed_sound;


    public override void Set_Interacted(bool b)
    {
        base.Set_Interacted(b);
        label.enabled = !b;
    }
    public override void Hovered()
    {
        base.Hovered();

        label.text = "Do a machine roll !";
        if (gamblingMachine.playerStats.frustration == 10)
            label.text = "ALL IN !!!!!";

        if (gamblingMachine.playerStats.money == 0)
            label.text = "You know you're broke, right ?";
    }

    public override void Interact(bool is_player)
    {
        if (gamblingMachine.playerStats.money == 0)
            return;

        GetComponent<Animator>().SetBool("IsPulled", true);
        label.enabled = false;
        StartCoroutine(to_rolls_coroutine(is_player));
    }

    IEnumerator to_rolls_coroutine(bool is_player)
    {
        yield return new WaitForSeconds(0.1f);
        button_pressed_sound.Play();
        yield return new WaitForSeconds(0.1f);
        gamblingMachine.Rolls(is_player);
    }
    
}
