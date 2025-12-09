using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float detectionRadius = 5.0f;
    public float speed = 3.0f;

    [Header("Sonido del Enemigo")]
    public AudioClip sonidoChispas;

    [Range(0f, 1f)]
    public float volumenChispas = 0.15f;

    private Transform player;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector3 posicionInicial;

    private AudioSource audioSource;   // ← Aquí controlas el volumen
    private bool sonidoReproducido = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        posicionInicial = transform.position;

        // Crear y configurar AudioSource del enemigo
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = volumenChispas;
        audioSource.spatialBlend = 0;   // 2D

        // Buscar jugador por layer
        GameObject playerObj = FindObjectWithLayer(LayerMask.NameToLayer("Player"));
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null)
            return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < detectionRadius)
        {
            if (!sonidoReproducido)
            {
                audioSource.PlayOneShot(sonidoChispas); // ← volumen ya controlado
                sonidoReproducido = true;
            }

            Vector2 direction = (player.position - transform.position).normalized;
            movement = new Vector2(direction.x, 0);
        }
        else
        {
            movement = Vector2.zero;
            sonidoReproducido = false;
        }

        rb.MovePosition(rb.position + movement * speed * Time.deltaTime);
    }

    public void Reiniciar()
    {
        transform.position = posicionInicial;
        rb.linearVelocity = Vector2.zero;
        sonidoReproducido = false;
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
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
