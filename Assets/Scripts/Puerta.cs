using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Puerta : MonoBehaviour
{
    private PlayerController PlayerController;
    private InputActionReference interactuar;
    private TextoCentral TextoCentral;
    private Vector3 dimensionesPuerta;

    private string descripcionTexto;

    private bool dentrodelArea;


    //Varialbes de rotacion
    public Transform puertatransform;
    [SerializeField] private float duracion = 1f;
    [SerializeField] private float anguloApertura = 90f;

    private bool abierta = false;
    private bool moviendose = false;
    private Quaternion rotacionCerrada;
    private Quaternion rotacionAbierta;
    //private IEnumerator IEnumerator;


    private void Start()
    {
        dimensionesPuerta = transform.localScale;

        PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
        interactuar = PlayerController.interactuar;
        TextoCentral = GameObject.Find("TextoCentral").GetComponent<TextoCentral>();
        descripcionTexto = "Pulsa el botón '" + interactuar.action.GetBindingDisplayString() + "' para abrir.";

        rotacionCerrada = puertatransform.localRotation;
        rotacionAbierta = rotacionCerrada * Quaternion.Euler(puertatransform.localRotation.x, anguloApertura, puertatransform.localRotation.z);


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

            if (!moviendose) {
            Debug.Log("INTERACCION CON PUERTA");

            StartCoroutine(Rotar(abierta ? rotacionCerrada : rotacionAbierta));
            abierta = !abierta;

            }
        }


    }

    private IEnumerator Rotar(Quaternion destino)
    {
        moviendose = true;
        Quaternion inicio = puertatransform.localRotation;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            puertatransform.localRotation = Quaternion.Slerp(inicio, destino, t);
            yield return null;
        }

        puertatransform.localRotation = destino;
        moviendose = false;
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