using System.Collections;
using UnityEngine;

public class UI_See_You : MonoBehaviour
{
    [SerializeField] GameObject target;
    // Coroutine coroutine_targeting;
    
    // void Start() {
    //     //EventBus.UI_Focus += Set_Target;
    //     if (target != null){
    //         coroutine_targeting = StartCoroutine(Activate_targeting());
    //     }
    // }
    
    void Update()
    {
        if (target != null)
        {
            transform.LookAt(target.transform);
        }
    }

    // IEnumerator Activate_targeting()
    // {
    //     while (target != null)
    //     {
    //         transform.LookAt(target.transform);
    //         yield return new WaitForSeconds(0.01f);
    //     }
    // }

    void Set_Target(GameObject new_target)
    {
        // if (coroutine_targeting != null){
        //     StopCoroutine(coroutine_targeting);
        // }

        target = new_target;
        // coroutine_targeting = StartCoroutine(Activate_targeting());
    }

}
