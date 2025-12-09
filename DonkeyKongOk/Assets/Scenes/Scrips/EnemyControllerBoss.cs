using UnityEngine;

public class EnemyControllerBoss : MonoBehaviour
{
    [Header("Movimiento")]
    public float detectionRadius = 6f;
    public float speed = 3.5f;

    [Header("Salto del Boss")]
    public float fuerzaSalto = 7f;
    public float tiempoEntreSaltos = 2f;   // cada cuánto salta
    public float distanciaParaSaltar = 3f; // salta si está muy cerca

    private float tiempoSaltar;

    [Header("Sonido del Boss")]
    public AudioClip sonidoChispas;

    private Transform player;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector3 posicionInicial;

    private bool sonidoReproducido = false;
    private bool enSuelo = false;

    [Header("Detección de Suelo")]
    public float raycastDistancia = 0.7f;
    public LayerMask sueloLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        posicionInicial = transform.position;
        tiempoSaltar = tiempoEntreSaltos;

        GameObject playerObj = FindObjectWithLayer(LayerMask.NameToLayer("Player"));
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null)
            return;

        // ==== DETECTAR DISTANCIA =====
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // ==== MOVIMIENTO =====
        if (distanceToPlayer < detectionRadius)
        {
            if (!sonidoReproducido)
            {
                if (sonidoChispas != null && AudioManager.Instance != null)
                    AudioManager.Instance.PlaySFX(sonidoChispas);

                sonidoReproducido = true;
            }

            Vector2 direction = (player.position - transform.position).normalized;
            movement = new Vector2(direction.x, rb.linearVelocity.y);
        }
        else
        {
            movement = new Vector2(0, rb.linearVelocity.y);
            sonidoReproducido = false;
        }

        rb.linearVelocity = new Vector2(movement.x * speed, rb.linearVelocity.y);

        // ==== DETECTAR SUELO =====
        enSuelo = Physics2D.Raycast(transform.position, Vector2.down, raycastDistancia, sueloLayer);

        // ==== SISTEMA DE SALTO =====
        tiempoSaltar -= Time.deltaTime;

        bool cercaParaSaltar = distanceToPlayer < distanciaParaSaltar;

        if (enSuelo && tiempoSaltar <= 0 && cercaParaSaltar)
        {
            Saltar();
            tiempoSaltar = tiempoEntreSaltos; // reiniciar contador
        }
    }

    void Saltar()
    {
        rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
    }

    public void Reiniciar()
    {
        transform.position = posicionInicial;
        rb.linearVelocity = Vector2.zero;
        sonidoReproducido = false;
        tiempoSaltar = tiempoEntreSaltos;
    }

    private GameObject FindObjectWithLayer(int layer)
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.layer == layer)
                return obj;
        }
        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * raycastDistancia);
    }
}
