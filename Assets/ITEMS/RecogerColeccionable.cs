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

    //Sonidos
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audiotomarobjeto;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
        interactuar = PlayerController.interactuar;
        Inventario = GameObject.Find("Player").GetComponent<Inventario>();

        descripcionTexto = "Pulsa el botón '" + interactuar.action.GetBindingDisplayString() + "' para recoger.";
        TextoCentral = GameObject.Find("TextoCentral").GetComponent<TextoCentral>();


        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.clip = audiotomarobjeto;
        audioSource.loop = false;


    }

    // Update is called once per frame
    void Update()
    {
        if (interactuar.action.WasPressedThisFrame() && dentrodelArea)
        {
            dentrodelArea = false; // evita recogerlo dos veces

            TextoCentral.OcultarTexto();
            Inventario.GUardarEnInventario(nombreObjetoColeccionable);

            audioSource.Play();

            foreach (var r in GetComponentsInChildren<Renderer>())
                r.enabled = false;
            foreach (var c in GetComponents<Collider>())
                c.enabled = false;

            Destroy(gameObject, audioSource.clip.length);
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
