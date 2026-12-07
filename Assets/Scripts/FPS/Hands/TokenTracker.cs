using Unity.VisualScripting;
using UnityEngine;

public class TokenTracker : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 positionOffset;
    [SerializeField] private Vector3 rotationOffset;

    void Update()
    {
        transform.SetParent(target);
        transform.localPosition = positionOffset;
        transform.localRotation = Quaternion.Euler(rotationOffset);
    }
}
