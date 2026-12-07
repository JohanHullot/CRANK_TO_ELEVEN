using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int money = 0;
    public int frustration = 0;

    public void Add_Money(int nb)
    {
        money += nb;
        print("moula add " + nb);
    }
    public void Add_Frustration(int nb)
    {
        frustration += nb;
        print("frustration add " + nb);
        if (frustration == 11)
            print("DOOM COMING MOUOAHAHAHAH");
    }
}
