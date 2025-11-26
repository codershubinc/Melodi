using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic _instance;

    private void Awake()
    {
        // Singleton pattern to keep music playing across scenes
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // If a music player already exists, destroy this duplicate
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;

        // Ensure play on awake is handled or play manually
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}
