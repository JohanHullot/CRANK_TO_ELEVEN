using UnityEngine;

public class AmmoManager : MonoBehaviour
{
    [SerializeField] private GameObject tokenPrefab;
    [SerializeField] private int count;

    void Start()
    {
        GameObject token = Instantiate(tokenPrefab, transform);
        token.layer = gameObject.layer;
        token.transform.localPosition = new Vector3(0, 0, 0);
        token.transform.localRotation = Quaternion.identity;
    }

    private void SpawnAmmo()
    {
        
    }
}