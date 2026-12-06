using TMPro;
using UnityEngine;

public class TextoCentral : MonoBehaviour
{
    public TextMeshProUGUI textoCentral;
    private bool textoVisible = false;

    void Start()
    {
        textoCentral.enabled = false; // empieza oculto
    }

    public void Update()
    {
        //Debug.Log(textoVisible.ToString());
    }

    public void MostrarTexto(string descripcion)
    {
        textoVisible = true;
        textoCentral.text = descripcion;
        textoCentral.enabled = textoVisible;
    }

    public void OcultarTexto()
    {
        textoVisible = false;
        textoCentral.enabled = textoVisible;
    }
}