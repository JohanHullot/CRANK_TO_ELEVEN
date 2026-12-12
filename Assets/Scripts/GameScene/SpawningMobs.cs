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
    float reload_timer_spawning = 0;

    public float number_unit_by_spawn = 1;

    public float sec_btw_upMutl = 12;

    public List<float> list_nubp;
    public Transform player_pos;

    int couting_SU = 0;
    int counting_UM = 0;

    private void Start() {
        list_nubp.Add(0);
        list_nubp.Add(1);
        list_nubp.Add(0);
        list_nubp.Add(2);
        list_nubp.Add(0.5f);
    }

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
                if (couting_SU > 0)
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
        if (counting_UM % 2 == 0)
            number_unit_by_spawn += list_nubp[indice];
        else
            number_unit_by_spawn *= list_nubp[indice];

        print("number_unit_by_spawn : " + number_unit_by_spawn);

        counting_UM++;
    }

    IEnumerator CreateUnitIntervalle(Transform spawner_pos)
    {
        print("Spawn");
        for (int i = 0; i < number_unit_by_spawn; ++i)
        {
            GameObject mob = Instantiate(MobPrefab, spawner_pos);
            mob.SetActive(true);
            yield return new WaitForSeconds(0.5f);
        }
    }

}
