using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoNextScene : MonoBehaviour
{
    [Header("Tiempo para cambiar de escena")]
    public float delay = 3f; // segundos antes de avanzar

    private void Start()
    {
        Invoke(nameof(CambiarEscena), delay);
    }

    private void CambiarEscena()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
