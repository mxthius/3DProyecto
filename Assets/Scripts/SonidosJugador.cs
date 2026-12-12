using UnityEngine;
using UnityEngine.InputSystem;

public class SonidosJugador : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioPasos;
    [SerializeField] private AudioClip audioDanio;

    private PlayerController playerController;
    private InputActionReference moveAction;

    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        moveAction = playerController.moveAction;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.clip = audioPasos;
        audioSource.loop = true;
    }

    void Update()
    {
        bool seMueve = moveAction.action.ReadValue<Vector2>().sqrMagnitude > 0.01f;

        if (seMueve && !audioSource.isPlaying)
            audioSource.Play();
        else if (!seMueve && audioSource.isPlaying)
            audioSource.Stop();
    }

    public void SonidoDanio()
    {
        audioSource.PlayOneShot(audioDanio);
    }
}