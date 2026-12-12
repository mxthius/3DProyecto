using UnityEngine;
using UnityEngine.InputSystem;

public class SonidosJugador : MonoBehaviour
{
    private PlayerController PlayerController;
    private InputActionReference moveAction;

    //Variables de Sonido
    [SerializeField] private AudioListener audioListener;
    [SerializeField] private AudioClip audioPasos;
    [SerializeField] private AudioClip audioDanio;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
        moveAction = PlayerController.moveAction;
    }

    // Update is called once per frame
    void Update()
    {
        if (moveAction.action.IsPressed())
        {
            Debug.Log("se esta moviendo");


        }
        
    }
}
