using System.Collections;
using UnityEngine;

public class AttackMob : MonoBehaviour
{
    public float damage;
    public float additional_damage; //Weapon additionnal damage

    public float default_timing_anim;
    public float timing_anim;
    public float default_time_anim;
    public float time_anim;

    public virtual void Attack_Anim()
    {
        StartCoroutine(attack_anim());
    }
    public virtual void Attack()
    {
        
    }

    IEnumerator attack_anim()
    {
        yield return new WaitForSeconds(timing_anim);
        Attack();
    }
}
