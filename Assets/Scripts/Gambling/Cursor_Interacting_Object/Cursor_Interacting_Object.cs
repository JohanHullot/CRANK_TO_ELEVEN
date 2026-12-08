using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cursor_Interacting_Object : MonoBehaviour
{
    public Canvas text_ui;
    public TextMeshProUGUI label;
    public InputActionReference interactInput;
    int check_c_hovered = 0;
    int c_hovered = 0;
    bool is_hovered = false;
    public bool is_interacted = false;

    public virtual void Set_Interacted(bool b)
    {
        is_interacted = b;
    }


    public virtual void Hovered()
    {
        c_hovered++;

        if (c_hovered > 10000)
            c_hovered = 0;

        if (is_hovered)
            return;

        is_hovered = true;
        text_ui.enabled = true;
        interactInput.action.performed += On_Interact;
        StartCoroutine(Activate_Hover());
    }

    IEnumerator Activate_Hover()
    {
        bool finished = false;
        while (finished == false)
        {
            //Debug.Log(check_c_hovered + " and " + c_hovered);
            if (check_c_hovered == c_hovered)
                finished = true;
            
            check_c_hovered = c_hovered;
            
            yield return new WaitForSeconds(0.1f);
        }
        //Debug.Log("ça s'arrete la");
        check_c_hovered = 0;
        c_hovered = 0;
        text_ui.enabled = false;
        is_hovered = false;
        interactInput.action.performed -= On_Interact;
    }

    public virtual void Interact(bool is_player)
    {
        
    }

    void On_Interact(InputAction.CallbackContext context)
    {
        if (is_interacted)
            return;
        is_interacted = true;
        Interact(true);
    }
}
