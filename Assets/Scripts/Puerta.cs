using UnityEngine;
using UnityEngine.InputSystem;

public class Puerta : MonoBehaviour
{
    //private PlayerController PlayerController;
    //public InputActionReference interactuar;

    private bool dentrodelArea;

    private void Awake()
    {
        //interactuar = PlayerController.interactuar;
    }
    private void OnEnable()
    {
        //interactuar.action.Enable();

    }

    private void Update()
    {
        //if (interactuar.action.WasPressedThisFrame() && dentrodelArea)
        //{
        //    Debug.Log("INTERACCION CON PUERTA");
        //}
    }

    private void OnTriggerEnter(Collider colision)
    {
        if (colision.CompareTag("AreaInteraccion"))
            dentrodelArea = true;
    }

    private void OnTriggerExit(Collider colision)
    {
        if (colision.CompareTag("AreaInteraccion"))
            dentrodelArea = false;
    }
}