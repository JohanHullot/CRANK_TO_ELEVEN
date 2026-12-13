using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawningMobs : MonoBehaviour
{
    public Transform spawner1, spawner2;
    public GameObject MobPrefab;
    public bool cancel = true;
    public float reload_time_spawning = 5;
    public float reload_timer_spawning = 5;

    public float number_unit_by_spawn = 3;

    public List<float> list_nubp;
    public List<float> list_speed;
    public List<float> list_strength;
    public List<float> list_health;
    public Transform player_pos;

    int couting_SU = 0;
    int counting_UM = 0;

    // private void Start() {
    //     list_nubp.Add(0);
    //     list_nubp.Add(0);
    //     list_nubp.Add(0.5f);

    //     list_speed.Add(0);
    //     list_speed.Add(0.1f);
    //     list_speed.Add(1f);

    //     list_strength.Add(0);
    //     list_strength.Add(0.1f);
    //     list_strength.Add(0.5f);

    //     list_health.Add(0);
    //     list_health.Add(1.1f);
    //     list_health.Add(0.2f);
    // }

    public IEnumerator SpawnUnit()
    {
        while(cancel)
        {
            reload_timer_spawning += Time.deltaTime;

            if (reload_timer_spawning > reload_time_spawning)
            {
                //print("hey");
                
                if (player_pos.localPosition.x > 0)
                    StartCoroutine(CreateUnitIntervalle(spawner2));
                else
                    StartCoroutine(CreateUnitIntervalle(spawner1));
                reload_timer_spawning = 0;
                couting_SU++;
                if (couting_SU > 1)
                {
                    UpMultiplicator();
                    couting_SU = 0;
                }
            }
            yield return new WaitForNextFrameUnit();
        }
    }

    public void UpMultiplicator()
    {
        int indice = (list_nubp.Count - 1) - (counting_UM % (list_nubp.Count - 1));
        number_unit_by_spawn += list_nubp[indice];
        
        StatsMob mobStats = MobPrefab.GetComponent<StatsMob>();

        int i_sp = (list_speed.Count - 1) - (counting_UM % (list_speed.Count - 1));
        int i_st = (list_strength.Count - 1) - (counting_UM % (list_strength.Count - 1));
        int i_h = (list_health.Count - 1) - (counting_UM % (list_health.Count - 1));

        if (counting_UM % 2 == 0)
            mobStats.AddPlus(list_nubp[i_sp], list_nubp[i_st], list_nubp[i_h]);
        else
            mobStats.AddMult(list_nubp[i_sp], list_nubp[i_st], list_nubp[i_h]);
        

        print("number_unit_by_spawn : " + number_unit_by_spawn);

        counting_UM++;
    }

    IEnumerator CreateUnitIntervalle(Transform spawner_pos)
    {
        print("Spawn");
        if (number_unit_by_spawn > 15)
            for (int i = 0; i < number_unit_by_spawn / 2; ++i)
            {
                GameObject mob = Instantiate(MobPrefab, spawner1);
                mob.transform.localPosition = Vector3.zero;
                mob.SetActive(true);

                GameObject mob2 = Instantiate(MobPrefab, spawner2);
                mob2.transform.localPosition = Vector3.zero;
                mob2.SetActive(true);
                yield return new WaitForSeconds(0.5f);
            }
        else
        {
            for (int i = 0; i < number_unit_by_spawn; ++i)
            {
                GameObject mob = Instantiate(MobPrefab, spawner_pos);
                mob.transform.localPosition = Vector3.zero;
                mob.SetActive(true);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }

}
