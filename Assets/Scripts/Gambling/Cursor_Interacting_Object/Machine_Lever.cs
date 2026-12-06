using UnityEngine;

public class Machine_Lever : Cursor_Interacting_Object
{
    public Gambling_Machine gamblingMachine;

    public override void Hovered()
    {
        base.Hovered();
    }

    public override void Interact(bool is_player)
    {
        GetComponent<Animator>().SetBool("IsPulled", true);
        gamblingMachine.Rolls(is_player);
    }
}
