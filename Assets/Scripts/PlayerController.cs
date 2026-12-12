using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private float speed = 25;
    public Vector2 moveInput;
    private Vector3 dimensionesJugador;
    //Variables de salto
    private float gravedad = -50f;
    public float jumpforce = 8f;
    private float verticalVelocity;
    public Transform groundcheck;
    public float grounRadius = 0.3f;
    public LayerMask groundLayer;
    private bool isGround;

    public Animator anim;

    //--------Controles de usuario----------------//
    public InputActionReference moveAction;
    public InputActionReference salto;
    public InputActionReference shoot;
    public InputActionReference interactuar;
    public InputActionReference run;
    public InputActionReference agacharse;
    public InputActionReference abrirInventario;
    public InputActionReference clickear;
    //--------------------------------------------//

    public GameObject bullet;

    public Transform bulletPosition;

    //Variables de transformacion de jugador
    private bool agachado = false;
    private float velocidadAgachado = 5f;

    //------Variables de vida------//
    public int life = 100;
    public bool isdead = false;

    private void OnEnable()
    {
        moveAction.action.Enable();
        salto.action.Enable();
        shoot.action.Enable();
        interactuar.action.Enable();
        run.action.Enable();
        agacharse.action.Enable();
        abrirInventario.action.Enable();
        clickear.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        salto.action.Disable();
        shoot.action.Disable();
        interactuar.action.Disable();
        run.action.Disable();
        agacharse.action.Disable();
        abrirInventario.action.Disable();
        clickear.action.Disable();

    }

    void Awake()
    {
        dimensionesJugador = transform.localScale;
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (anim == null)
            anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        //------------- Movimiento general -------------//
        moveInput = moveAction.action.ReadValue<Vector2>();

        Vector3 movimiento = transform.right * moveInput.x + transform.forward * moveInput.y;

        //Correr
        if (run.action.IsPressed())
        {

            movimiento *= speed*2;
        }
        else
        {
            movimiento *= speed;
        }

        //---------------------------------------------------//

        //--------------------------Agacharse--------------------------------------//

        //Solo cambia el estado al pulsar
        if (agacharse.action.WasPressedThisFrame())
        {
            agachado = !agachado;
        }

        //Cada frame, acerca la escala al objetivo
        float targetScaleY = agachado ? dimensionesJugador.y / 2 : dimensionesJugador.y;
        float newScaleY = Mathf.Lerp(transform.localScale.y, targetScaleY, Time.deltaTime * velocidadAgachado);

        transform.localScale = new Vector3(dimensionesJugador.x, newScaleY, dimensionesJugador.z);

        //-------------------------------------------------------------------------//

        //-------------------- Salto --------------------------------//

        isGround = controller.isGrounded ||
        Physics.CheckSphere(groundcheck.position, grounRadius, groundLayer, QueryTriggerInteraction.Ignore);

        if (isGround && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (salto.action.WasPressedThisFrame())
        {

            if (isGround)
            {
                verticalVelocity = jumpforce;
                if (anim != null) anim.SetTrigger("Jump");
            }
        }

        verticalVelocity += gravedad * Time.deltaTime;
        movimiento.y = verticalVelocity;

        //-----------------------------------------------------------//

        controller.Move(movimiento * Time.deltaTime);

        disparo();
        Interactuar();


        //-----------------Click-----------------------------//

        if (clickear.action.WasPressedThisFrame())
        {
            //Debug.Log("click del jugador");

        }
         //-----------------------------------------------------//

     }


    private void OnDrawGizmos()
    {
        if (groundcheck == null) return;
        Gizmos.color = Color.aliceBlue;
        Gizmos.DrawWireSphere(groundcheck.position, grounRadius);
    }

    private void OnTriggerEnter(Collider colision)
    {
        if (colision.CompareTag("Enemigo"))
        {
            //DanioJugador(DanioRecibido);
        }
        else if (colision.CompareTag("Circle"))
        {
            Destroy(gameObject);
        }
    }

    public void DanioJugador(int DanioRecibido)
    {
        life -= DanioRecibido;
        Debug.Log("Recibiste daño ❤️" + life);

        if (life <= 0)
        {
            //Destroy(gameObject);
            Debug.Log("MORISTE 🩻🩻");
            isdead = true;
        }
    }

    private void OnTriggerExit(Collider colision)
    {
        //if (colision.CompareTag("Cube"))
        //    Debug.Log("SALE DEL  CUBO 👍👍👍👍");
        //else if (colision.CompareTag("Circle"))
        //    Debug.Log("SALE DEL CIRCULO 😒😒😒");
    }

    private void Interactuar()
    {
        if (interactuar.action.WasPressedThisFrame())
            //Debug.Log("Interactua 👁️👁️👁️")
                ;
    }

    private void disparo()
    {
        if (shoot.action.WasPressedThisFrame())
        {
            Instantiate(bullet, bulletPosition.position, bulletPosition.rotation);
            Debug.Log("DISPARO");
        }
    }

}
