using System.Collections;
using UnityEngine;

public class CacCollider : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        print("hey");
    }

    public void Set_Damage_Active(bool can)
    {
        GetComponent<BoxCollider>().enabled = can;
    }
}