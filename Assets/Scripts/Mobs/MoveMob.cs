using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class MoveMob : MonoBehaviour
{
    public Transform player;

    public Transform head_bones;
    AttackMob attack;

    bool is_ranged = false;
    bool can_attacked = true;
    bool has_attacked = false;
    public float reload_coodown = 2f;
    float time_without_attack = 0f;
    public float attack_range = 2.5f;

    private void Start() {
        attack = GetComponent<AttackMob>();
    }


    private void Update() {
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
            return;
        }

        time_without_attack += Time.deltaTime;

        if (time_without_attack > attack.time_anim && has_attacked)
        {
            GetComponent<Animator>().SetBool("IsAttacking", false);
        }

        if (reload_coodown < time_without_attack)
        {
            has_attacked = false;
            can_attacked = true;
            time_without_attack = 0;
        }

        StartCoroutine(lookat_framed(player.position));
        head_bones.LookAt(player.position);

        if (Vector3.Distance(player.position, transform.position) < attack_range)
        {
            is_ranged = true;
            if (GetComponent<Animator>().GetBool("IsRunning"))
                GetComponent<Animator>().SetBool("IsRunning", false);
        }
        else
        {
            is_ranged = false;
        }

        if (is_ranged)
        {
            if (!has_attacked)
            {
                //print("Attack is begin");
                GetComponent<Animator>().SetBool("IsAttacking", true);
                attack.Attack_Anim();
                has_attacked = true;
                can_attacked = false;
                time_without_attack = 0f;
            }
            return;
        }
        
        GetComponent<Animator>().SetBool("IsRunning", true);
        GetComponent<NavMeshAgent>().SetDestination(player.position);
    }

    IEnumerator lookat_framed(Vector3 player_pos)
    {
        yield return new WaitForSeconds(0.5f);
        transform.LookAt(new Vector3(player_pos.x, transform.position.y, player_pos.z));
        head_bones.LookAt(player.position);
    }
}
