using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float velocidadCamara = 0.025f;
    public Vector3 desplazamiento = new Vector3(0, 0, -10);

    private Transform objetivo;

    private void Start()
    {
        // Busca automáticamente el objeto con layer "Player"
        GameObject playerObj = FindObjectWithLayer(LayerMask.NameToLayer("Player"));
        if (playerObj != null)
        {
            objetivo = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("No se encontró ningún objeto con la capa 'Player'.");
        }
    }

    private void LateUpdate()
    {
        if (objetivo == null)
            return;

        Vector3 posicionDeseada = objetivo.position + desplazamiento;
        Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, velocidadCamara);
        transform.position = posicionSuavizada;
    }

    // Método auxiliar para buscar un objeto con un layer específico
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
}
