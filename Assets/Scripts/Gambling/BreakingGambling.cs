using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BreakingGambling : MonoBehaviour
{
    public GameObject ui_breaking;
    public InputActionReference interactInput;
    public GetDoomed getDoomed;

    public MeshFilter Machine;
    public Mesh brokenMachine;

    public AudioSource explosion;

    public void SetUp()
    {
        ui_breaking.SetActive(true);
        interactInput.action.performed += On_Interact;
    }
    
    void On_Interact(InputAction.CallbackContext context)
    {
        interactInput.action.performed -= On_Interact;
        StartCoroutine(anim_breaking());
    }


    IEnumerator anim_breaking()
    {
        GetComponent<Canvas>().enabled = false;
        explosion.Play();
        Machine.mesh = brokenMachine;
        ui_breaking.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        getDoomed.StartToDoom();
    }
}
