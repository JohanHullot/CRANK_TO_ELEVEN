using System.Collections;
using UnityEngine;

public class CacAttack : AttackMob
{
    public CacCollider attack_trigger;
    public float time_hitting;
    public override void Attack()
    {
        attack_trigger.Set_Damage_Active(true);
        StartCoroutine(stop_hitting());
    }

    IEnumerator stop_hitting()
    {
        yield return new WaitForSeconds(time_hitting);
        attack_trigger.Set_Damage_Active(false);
    }
}
