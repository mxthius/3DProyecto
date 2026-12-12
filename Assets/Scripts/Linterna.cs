using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.Unicode;

public class Linterna : MonoBehaviour
{

    public Light linterna;
    public InputActionReference encenderlinterna;

    //Sonidos
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioEncendido;



    private bool linternaEncendida = false;

    private void OnEnable()
    {
        encenderlinterna.action.Enable();
    }

    private void OnDisable()
    {
        encenderlinterna.action.Disable();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.clip = audioEncendido;
        audioSource.loop = false;
    }

    // Update is called once per frame
    void Update()
    {

        // 1. Solo cambia el estado al pulsar
        if (encenderlinterna.action.WasPressedThisFrame())
        {
            linternaEncendida = !linternaEncendida;
            audioSource.Play();
        }

        linterna.enabled = linternaEncendida;

    }
}
