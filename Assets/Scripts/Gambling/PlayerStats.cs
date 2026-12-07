using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int money = 0;

    public void On_Player_Add_Money(int nb)
    {
        money -= nb;
        print("moula add" + nb);
    }

}
