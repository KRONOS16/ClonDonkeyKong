using UnityEngine;

public class MusicStarter : MonoBehaviour
{
    public AudioClip musica;

    void Start()
    {
        AudioManager.Instance.PlayMusic(musica, 0.2f);
    }
}
