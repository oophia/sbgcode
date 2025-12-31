using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("AudioSource not found on MusicPlayer!");
        }

        // Ensure looping is enabled for continuous music play
        audioSource.loop = true;
    }

    public void PlayMusic()
    {
        if (audioSource != null)
        {
            Debug.Log("PlayMusic called");
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            Debug.LogError("Cannot play music - AudioSource is null.");
        }
    }

    public void StopMusic()
    {
        if (audioSource != null)
        {
            Debug.Log("StopMusic called");
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
            else
            {
                Debug.Log("Music is already stopped.");
            }
        }
        else
        {
            Debug.LogError("Cannot stop music - AudioSource is null.");
        }
    }
}
