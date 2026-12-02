using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.Unicode;

public class Linterna : MonoBehaviour
{

    public Light linterna;
    public InputActionReference encenderlinterna;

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
        
    }

    // Update is called once per frame
    void Update()
    {

        // 1. Solo cambia el estado al pulsar
        if (encenderlinterna.action.WasPressedThisFrame())
        {
            linternaEncendida = !linternaEncendida;
        }

        linterna.enabled = linternaEncendida;

    }
}
