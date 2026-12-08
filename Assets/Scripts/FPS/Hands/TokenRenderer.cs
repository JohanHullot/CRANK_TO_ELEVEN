using System;
using UnityEngine;

public class TokenRenderer : MonoBehaviour
{
    [SerializeField] private GameObject token;
    
    private MeshRenderer mesh;

    void Awake()
    {
        mesh = token.GetComponent<MeshRenderer>();
    }

    public void EnableToken()
    {
        mesh.enabled = true;
    }

    public void DisableToken()
    {
        mesh.enabled = false;
    }
}