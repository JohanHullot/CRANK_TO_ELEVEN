using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SpawningMobs : MonoBehaviour
{
    public Transform spawner1, spawner2;
    public GameObject MobPrefab;
    public bool cancel = true;
    public float reload_time_spawning = 5;
    float reload_timer_spawning = 0;

    public int number_unit_by_spawn = 1;

    public Transform player_pos;

    public IEnumerator SpawnUnit()
    {
        while(cancel)
        {
            reload_timer_spawning += Time.deltaTime;

            if (reload_timer_spawning > reload_time_spawning)
            {
                print("hey");
                
                if (player_pos.localPosition.x > 0)
                    StartCoroutine(CreateUnitIntervalle(spawner2));
                else
                    StartCoroutine(CreateUnitIntervalle(spawner1));
                reload_timer_spawning = 0;
            }

            
            yield return new WaitForNextFrameUnit();
        }
    }

    IEnumerator CreateUnitIntervalle(Transform spawner_pos)
    {
        for (int i = 0; i < number_unit_by_spawn; ++i)
        {
            print("J'essaie de spawner");
            GameObject mob = Instantiate(MobPrefab, spawner_pos);
            mob.SetActive(true);
            yield return new WaitForSeconds(0.5f);
        }
    }

}
