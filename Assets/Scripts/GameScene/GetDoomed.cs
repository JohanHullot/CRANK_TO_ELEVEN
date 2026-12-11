using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GetDoomed : MonoBehaviour
{

    public GameObject hands;
    public Vector3 hands_finale_pos;
    public GameObject ui_doom;


    public void StartToDoom()
    {
        StartCoroutine(set_hand());
        ui_doom.SetActive(true);
    }

    IEnumerator set_hand()
    {
        hands.SetActive(true);

        while (hands.transform.localPosition != hands_finale_pos)
        {
            yield return new WaitForNextFrameUnit();
            hands.transform.localPosition = Vector3.Lerp(hands.transform.localPosition, hands_finale_pos, Time.deltaTime * 10);
        }
    }

}

