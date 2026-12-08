using UnityEngine;

public class Cursor_Pointer : MonoBehaviour
{
    public Transform mainCamera;
    LayerMask layerMask;

    void Awake()
    {
        layerMask = LayerMask.GetMask("Cursor_Interacting_Object");
    }

    void FixedUpdate()
    {
        RaycastHit hit;
        //Debug.DrawLine(mainCamera.position, mainCamera.position + mainCamera.TransformDirection(Vector3.forward) * 10, Color.red, Time.deltaTime);
        if (Physics.Raycast(mainCamera.position, mainCamera.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, layerMask))
        {
            if (hit.collider.tag == "Block")
                return;
            
            if (hit.distance < 1.5f)
            {
                Cursor_Interacting_Object obj = hit.collider.gameObject.GetComponent<Cursor_Interacting_Object>();
                obj.Hovered();
            }
        }
    }
}
