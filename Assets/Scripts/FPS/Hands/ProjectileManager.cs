using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    void Start()
    {
        transform.localScale *= 3f;
    }

    void Update()
    {
        transform.localScale += Vector3.one * 10f * Time.deltaTime;
    }
}