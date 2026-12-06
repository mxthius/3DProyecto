using UnityEngine;
using UnityEngine.InputSystem;

public class Puerta : MonoBehaviour
{
    private PlayerController PlayerController;
    public InputActionReference interactuar;
    public TextoCentral TextoCentral;
    private string descripcionTexto;

    private bool dentrodelArea;

    private void Start()
    {
        PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
        interactuar = PlayerController.interactuar;
        TextoCentral = GameObject.Find("TextoCentral").GetComponent<TextoCentral>();
        descripcionTexto = "Pulsa el botón '" + interactuar.action.GetBindingDisplayString() + "' para abrir.";

}
    private void Awake()
    {
        //interactuar = PlayerController.interactuar;
    }
    private void OnEnable()
    {
        interactuar.action.Enable();

    }

    private void Update()
    {
        if (dentrodelArea)
        {

            if (interactuar.action.WasPressedThisFrame())
            {
                Debug.Log("INTERACCION CON PUERTA");
            }

            //Debug.Log("DENTRO DEL CON PUERTA");

        }
    }

    private void OnTriggerEnter(Collider colision)
    {
        if (colision.CompareTag("AreaInteraccion"))
        {
            TextoCentral.MostrarTexto(descripcionTexto);
            dentrodelArea = true;
        }

    }

    private void OnTriggerExit(Collider colision)
    {
        if (colision.CompareTag("AreaInteraccion"))
        {
            dentrodelArea = false;
            TextoCentral.OcultarTexto();
        }
    }
}