using System.Collections;
using UnityEngine;

public class CacCollider : MonoBehaviour
{
    public StatsMob statsMob;
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player"))
        {
            statsMob.PlayerTakeDamage();
        }
    }

    public void Set_Damage_Active(bool can)
    {
        GetComponent<BoxCollider>().enabled = can;
    }
}