using UnityEngine;
using UnityEngine.SceneManagement;

public class PrincessController : MonoBehaviour
{
    [Header("Detección del jugador")]
    public float detectionRadius = 6f;
    public LayerMask playerLayer;

    [Header("Movimiento de la princesa")]
    public float speed = 2f;

    [Header("Sonidos")]
    public AudioClip sonidoDetecta;
    public AudioClip sonidoFinal;

    private Transform player;
    private bool playerDetected = false;
    private bool movingToPlayer = false;
    private bool sonidoDetectadoReproducido = false;

    private void Start()
    {
        // Encuentra al jugador automáticamente por Layer
        GameObject playerObj = FindObjectWithLayer(LayerMask.NameToLayer("Player"));
        if (playerObj != null)
            player = playerObj.transform;
    }

    private void Update()
    {
        if (player == null)
            return;

        // Detecta horizontalmente solamente
        float distanceX = Mathf.Abs(player.position.x - transform.position.x);

        if (distanceX <= detectionRadius && !playerDetected)
        {
            playerDetected = true;
            DisablePlayerMovement();
            MakePlayerLookAtPrincess();
            movingToPlayer = true;

            if (!sonidoDetectadoReproducido && sonidoDetecta != null)
            {
                AudioManager.Instance.PlaySFX(sonidoDetecta);
                sonidoDetectadoReproducido = true;
            }
        }

        if (movingToPlayer)
            MoveToPlayer();
    }

    private void MoveToPlayer()
    {
        Vector2 target = new Vector2(player.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < 0.3f)
        {
            movingToPlayer = false;

            if (sonidoFinal != null)
            {
                AudioManager.Instance.PlaySFX(sonidoFinal);
            }

            ChangeScene();
        }
    }

    private void DisablePlayerMovement()
    {
        PlayerController pc = player.GetComponent<PlayerController>();

        if (pc != null)
            pc.enabled = false;
    }

    private void MakePlayerLookAtPrincess()
    {
        Vector3 scale = player.localScale;

        // Si la princesa está a la derecha del jugador
        if (transform.position.x > player.position.x)
        {
            scale.x = Mathf.Abs(scale.x); // mira a la derecha
        }
        else
        {
            scale.x = -Mathf.Abs(scale.x); // mira a la izquierda
        }

        player.localScale = scale;
    }

    private void ChangeScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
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
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + detectionRadius, transform.position.y, 0));
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x - detectionRadius, transform.position.y, 0));
    }
}
