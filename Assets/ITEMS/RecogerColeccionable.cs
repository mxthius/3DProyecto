using UnityEngine;
using UnityEngine.InputSystem;

public class RecogerColeccionable : MonoBehaviour
{
    private Inventario Inventario;
    private PlayerController PlayerController;
    private InputActionReference interactuar;

    private string descripcionTexto;
    private TextoCentral TextoCentral;

    private bool dentrodelArea;

    public string nombreObjetoColeccionable;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
        interactuar = PlayerController.interactuar;
        Inventario = GameObject.Find("Player").GetComponent<Inventario>();

        descripcionTexto = "Pulsa el botón '" + interactuar.action.GetBindingDisplayString() + "' para recoger.";
        TextoCentral = GameObject.Find("TextoCentral").GetComponent<TextoCentral>();

    }

    // Update is called once per frame
    void Update()
    {

        if (interactuar.action.WasPressedThisFrame() && dentrodelArea)
        {
            TextoCentral.OcultarTexto();
            Inventario.GUardarEnInventario(nombreObjetoColeccionable);
            Destroy(gameObject);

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
