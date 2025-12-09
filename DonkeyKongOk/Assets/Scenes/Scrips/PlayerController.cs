using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float fuerzaSalto = 7f;

    [Header("Raycast Suelo")]
    public float longitudRaycast = 0.7f;

    [Header("UI")]
    public TMP_Text textoIntentos;

    [Header("Sonidos")]
    public AudioClip sonidoSalto;
    public AudioClip sonidoMuerte;

    private bool enSuelo = false;
    private bool estaMuerto = false;
    private int intentos = 0;

    private Rigidbody2D rb;
    private Animator anim;
    private int layerSuelo;
    private int layerEnemigo;

    private Vector3 posicionInicial;
    private Vector3 ultimoCheckpoint;
    private bool tieneCheckpoint = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        layerSuelo = LayerMask.GetMask("Suelo");
        layerEnemigo = LayerMask.NameToLayer("Enemy");

        posicionInicial = transform.position;

        // 🔥 Asegurar que arranque siempre en 0
        ActualizarTextoIntentos();
    }

    private void Update()
    {
        if (estaMuerto) return;

        // Reinicio manual
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        // Movimiento horizontal
        float mov = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(mov * velocidad, rb.linearVelocity.y);
        anim.SetFloat("movement", Mathf.Abs(mov));

        // Flip de sprite
        if (mov < 0) transform.localScale = new Vector3(1, 1, 1);
        if (mov > 0) transform.localScale = new Vector3(-1, 1, 1);

        // Raycast suelo
        enSuelo = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, layerSuelo);
        anim.SetBool("ensuelo", enSuelo);

        // Salto
        if (enSuelo && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            AudioManager.Instance?.PlaySFX(sonidoSalto);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!estaMuerto && collision.gameObject.layer == layerEnemigo)
            Morir();
    }

    private void Morir()
    {
        estaMuerto = true;

        anim.SetTrigger("playerDeath");

        if (sonidoMuerte != null)
            AudioManager.Instance?.PlaySFX(sonidoMuerte);

        rb.linearVelocity = Vector2.zero;

        // 🔥 Sumar intento
        intentos++;
        Debug.Log("Intentos ahora son: " + intentos);

        ActualizarTextoIntentos();

        Invoke(nameof(ReiniciarDesdeCheckpoint), 1.2f);
    }

    private void ReiniciarDesdeCheckpoint()
    {
        estaMuerto = false;

        if (tieneCheckpoint)
            transform.position = ultimoCheckpoint;
        else
            transform.position = posicionInicial;

        rb.linearVelocity = Vector2.zero;
        anim.Play("playerIdle");
    }

    private void ActualizarTextoIntentos()
    {
        if (textoIntentos != null)
            textoIntentos.text = "Intentos: " + intentos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            ultimoCheckpoint = other.transform.position;
            tieneCheckpoint = true;

            Animator bandera = other.GetComponent<Animator>();
            bandera?.SetTrigger("Activar");
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position,
                        transform.position + Vector3.down * longitudRaycast);
    }
}
