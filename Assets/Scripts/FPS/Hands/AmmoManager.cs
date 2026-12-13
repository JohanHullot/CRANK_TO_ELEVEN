using System;
using System.Collections.Generic;
using UnityEngine;

public class AmmoManager : MonoBehaviour
{
    [SerializeField] private GameObject tokenPrefab;
    [SerializeField] private int count;
    [SerializeField] private Vector3[] stacks = new Vector3[3];
    [SerializeField] private float tokenHeight;

    public int Count{get{return count;}}
    public event Action OnAmmoChange;

    private int currentStack = 0;
    private List<List<GameObject>> ammo = new List<List<GameObject>>()
    {
        new List<GameObject>(),
        new List<GameObject>(),
        new List<GameObject>()
    };

    void OnEnable()
    {
        StatsMob.OnEnnemyKill += GetAmmo;
    }

    void OnDisable()
    {
        StatsMob.OnEnnemyKill -= GetAmmo;
    }

    private void GetAmmo()
    {
        for (int i = 0; i < 5; i++)
        {
            AddAmmo();
        }
    }

    void Start()
    {
        SpawnAmmo();
        OnAmmoChange?.Invoke();
    }

    private void SpawnAmmo()
    {
        int c = count;

        for (int i = 0; i < c; i++)
        {
            AddAmmo();
        }

        count = c;
    }

    public void AddAmmo()
    {
        Vector3 position = new Vector3(
                stacks[currentStack].x,
                stacks[currentStack].y + ammo[currentStack].Count * tokenHeight,
                stacks[currentStack].z
                );
            
        Quaternion rotation = Quaternion.Euler(
            0f,
            UnityEngine.Random.Range(0f, 360f),
            0f
        );

        GameObject token = Instantiate(tokenPrefab, transform);
        token.layer = gameObject.layer;
        token.transform.localPosition = position;
        token.transform.localRotation = rotation;

        ammo[currentStack].Add(token);
        currentStack = Increment(currentStack);

        count += 1;

        OnAmmoChange?.Invoke();
    }

    public void RemoveAmmo()
    {
        currentStack = Decrement(currentStack);
        GameObject token = ammo[currentStack][ammo[currentStack].Count - 1];
        ammo[currentStack].RemoveAt(ammo[currentStack].Count - 1);
        Destroy(token);

        count -= 1;
        
        OnAmmoChange?.Invoke();
    }

    private int Increment(int index)
    {
        if (index == 2)
        {
            return 0;
        }
        
        return index + 1;
    }

    private int Decrement(int index)
    {
        if (index == 0)
        {
            return 2;
        }
        
        return index - 1;
    }
}