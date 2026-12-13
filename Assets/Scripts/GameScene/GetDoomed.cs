using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GetDoomed : MonoBehaviour
{
    public GameObject hands;
    public Vector3 hands_finale_pos;
    public GameObject ui_doom;
    public AudioSource music;


    public List<SpawningMobs> spawners;


    public void StartToDoom()
    {
        StartCoroutine(set_hand());
        ui_doom.SetActive(true);
        foreach (SpawningMobs spawner in spawners)
            StartCoroutine(spawner.SpawnUnit());
        StartCoroutine(PlayMusicAfterDelay(1.2f));
    }

    IEnumerator set_hand()
    {
        hands.SetActive(true);

        while (hands.transform.localPosition != hands_finale_pos)
        {
            yield return new WaitForNextFrameUnit();
            hands.transform.localPosition = Vector3.Lerp(hands.transform.localPosition, hands_finale_pos, Time.deltaTime * 5);
        }
    }

    private IEnumerator PlayMusicAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        music.Play();
    }
}