using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    [SerializeField] private Transform position;

    void Update()
    {
        transform.position = position.position;
    }
}