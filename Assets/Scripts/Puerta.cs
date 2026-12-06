using UnityEngine;
using UnityEngine.InputSystem;

public class Puerta : MonoBehaviour
{
    private PlayerController PlayerController;
    public InputActionReference interactuar;
    public TextoCentral TextoCentral;
    private Vector3 dimensionesPuerta;

    private string descripcionTexto;

    private bool dentrodelArea;


    //Varialbes de rotacion
    private float rotacionHorizontal = 0f;


    private void Start()
    {
        dimensionesPuerta = transform.localScale;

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

       if (interactuar.action.WasPressedThisFrame() && dentrodelArea)
       {
            Debug.Log("INTERACCION CON PUERTA");

            //StartCoroutine(Rotar(abierta ? rotacionCerrada : rotacionAbierta));
            //abierta = !abierta;


        }


    }

    //private IEnumerator Rotar(Quaternion destino)
    //{
    //    moviendose = true;
    //    Quaternion inicio = objetoARotar.localRotation;
    //    float t = 0f;

    //    while (t < 1f)
    //    {
    //        t += Time.deltaTime / duracion;
    //        objetoARotar.localRotation = Quaternion.Slerp(inicio, destino, t);
    //        yield return null;
    //    }

    //    objetoARotar.localRotation = destino;
    //    moviendose = false;
    //}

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