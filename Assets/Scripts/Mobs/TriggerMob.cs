using Unity.VisualScripting;
using UnityEngine;

public class TriggerMob : MonoBehaviour
{
    public float damage = 1;
    public float multiplicator = 1;
    //set Mult 2 for headshot

    public StatsMob statsMob;


    private void OnTriggerEnter(Collider other) {
        print("Token Collision");
        statsMob.TakeAHit(damage, multiplicator);
    }
}
