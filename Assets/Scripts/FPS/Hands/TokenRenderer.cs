using System;
using UnityEngine;

public class TokenRenderer : MonoBehaviour
{
    [SerializeField] private GameObject token;
    [SerializeField] private GameObject ammo;
    
    private MeshRenderer mesh;
    private AmmoManager ammoManager;

    void Awake()
    {
        mesh = token.GetComponent<MeshRenderer>();
        ammoManager = ammo.GetComponent<AmmoManager>();
    }

    public void EnableToken()
    {
        if (ammoManager.Count > 0)
        {
            mesh.enabled = true;
        }
    }

    public void DisableToken()
    {
        if (ammoManager.Count > 0)
        {
            mesh.enabled = false;
        }
    }
}