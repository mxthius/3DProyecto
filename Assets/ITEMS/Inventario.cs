using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.Unicode;

public class Inventario : MonoBehaviour
{
    //Controles para inventario
    private InputActionReference abrirInventario;
    private PlayerController PlayerController;
    public Canvas CanvaInventario;
    public TextMeshProUGUI TextoInventario;
    private bool inventarioAbierto = false;


    private HashSet<string> codigosItems = new HashSet<string>();

    private void Start()
    {
        var player = GetComponent<PlayerController>(); // si Inventario está en el Player
        PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
        abrirInventario = PlayerController.abrirInventario;

        CanvaInventario.enabled = inventarioAbierto;

    }

    private void OnEnable()
    {
        abrirInventario.action.Enable();
    }

    private void OnDisable()
    {
        abrirInventario.action.Disable();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {

        if (abrirInventario.action.WasPressedThisFrame())
        {

            inventarioAbierto = !inventarioAbierto;
            CanvaInventario.enabled = inventarioAbierto;

            TextoInventario.text = string.Join(", ", codigosItems);

            //CanvaInventario.GetComponent

        }

    }

    public void GUardarEnInventario(string codigoItem)
    {
        codigosItems.Add(codigoItem);

    }


}
