using Unity.VisualScripting;
using UnityEngine;

public class Machine_Lever : Cursor_Interacting_Object
{
    public Gambling_Machine gamblingMachine;

    public override void Hovered()
    {
        base.Hovered();
        if (gamblingMachine.playerStats.money == 0)
            label.text = "You are sick, poor.";
    }

    public override void Interact(bool is_player)
    {
        if (gamblingMachine.playerStats.money == 0)
            return;

        GetComponent<Animator>().SetBool("IsPulled", true);
        gamblingMachine.Rolls(is_player);
    }
}
