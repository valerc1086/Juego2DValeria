
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Jugador : MonoBehaviour
{

    [SerializeField] private GameManager gameManager;
    [Header("**************** Movimiento ****************")]

    private float movimientoX;
    public float velocidad = 2;
    private Rigidbody2D rb2d;


    [Header("**************** Salto ****************")]

    public float fuerzaSalto = 2;


    [Header("**************** CompruebaSuelo ****************")]

    private bool estaEnSuelo;
    public LayerMask layerSuelo;
    public float radioEsferaTocaSuelo = 0.1f;
    public Transform compruebaSuelo;
    public bool estaMuerto;


    [Header("**************** Animaciones ****************")]

    private Animator animator;


    [Header("Audio")]

    public AudioSource audioSource;
    public AudioClip cogerFruta;
    public AudioClip muerte;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();   
        animator = GetComponent<Animator>();
    }

    

    //me muevo horizontalmente, por eso se modifica la x y la y se queda igual
    void Update()
    {
        rb2d.linearVelocity = new Vector2(movimientoX * velocidad, rb2d.linearVelocity.y);

        if(movimientoX == 0)
        {
            animator.SetBool("estaCorriendo", false);
        }
    }

    private void FixedUpdate()
    {
        estaEnSuelo = Physics2D.OverlapCircle(compruebaSuelo.position, radioEsferaTocaSuelo, layerSuelo);

        animator.SetBool("estaSaltando", estaEnSuelo);
    }

    private void OnMove(InputValue inputMovimiento)
    {
        movimientoX = inputMovimiento.Get<Vector2>().x;
        animator.SetBool("estaCorriendo", true);

        if (movimientoX != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(movimientoX),1,1);
            
        }
        
    }

    //me muevo verticalmente, la y se mueve y la x se queda igual
    private void OnJump(InputValue inputSalto)
    {
        if (estaEnSuelo)
        {
            
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, fuerzaSalto);
            
        }

       
    }
    IEnumerator ReiniciarNivel()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Comida"))
        {
            audioSource.PlayOneShot(cogerFruta);
            FindAnyObjectByType<GameManager>().SumaPuntos();
           
            Destroy(collision.gameObject);
            
        }

        if (collision.transform.CompareTag("SueloMorir"))
        {
            animator.SetBool("estaMuerto", true);
            audioSource.PlayOneShot(muerte);
            StartCoroutine(ReiniciarNivel());
        }


        if (collision.transform.CompareTag("Enemigo"))
        {
            animator.SetBool("estaMuerto", true);
            audioSource.PlayOneShot(muerte);
            StartCoroutine(ReiniciarNivel());
        }
    }

    
}
