using System.Collections;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public PlayerController PlayerController;
    public GameObject bullet;
    public float timeshoot;
    //public IEnumerator IEnumerator;
    private bool isdead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerController = GameObject.Find("Player").GetComponent<PlayerController>();
        StartCoroutine(this.Shooting());

    }
    // Update is called once per frame
    void Update()
    {

       

        //if 
        //    (Input.GetKeyDown(KeyCode.L))
        //{
        //    Debug.Log(vidajugador);
        //}
    }

    IEnumerator Shooting()
    {
        while(PlayerController.isdead == false)
        {
            Instantiate(bullet, transform.position, transform.rotation);
            yield return new WaitForSeconds(timeshoot);
        }
    }

}
