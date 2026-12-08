using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    void Start()
    {
        transform.localScale *= 4f;
    }

    void Update()
    {
        transform.localScale += Vector3.one * 10f * Time.deltaTime;
    }
}