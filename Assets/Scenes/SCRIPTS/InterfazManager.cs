using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InterfazManager : MonoBehaviour
{
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeScene(int nivel)
    {

        SceneManager.LoadScene(nivel);

    }

    public void Quit()
    {
        Application.Quit();
    }


}
