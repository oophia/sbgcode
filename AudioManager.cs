using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public bool isMusicEnabled = true;
    public bool areSoundEffectsEnabled = true;

    public MusicPlayer musicPlayer; // Reference to the MusicPlayer script
    public GameObject player;       // Reference to the player game object that holds sound effects

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Optionally play music at the start if music is enabled
        if (isMusicEnabled)
        {
            musicPlayer.PlayMusic();
        }
    }

    public void ToggleMusic(bool isEnabled)
    {
        Debug.Log("ToggleMusic called with: " + isEnabled);  // Verify toggle input

        if (musicPlayer != null)
        {
            if (isEnabled)
            {
                Debug.Log("Playing music");
                musicPlayer.PlayMusic();
            }
            else
            {
                Debug.Log("Stopping music");
                musicPlayer.StopMusic();
            }
        }
        else
        {
            Debug.LogError("MusicPlayer reference is missing in AudioManager.");
        }
    }


    public void ToggleSoundEffects(bool isEnabled)
    {
        areSoundEffectsEnabled = isEnabled;

        // Assuming all sound effects are AudioSources under the Player game object
        AudioSource[] soundEffectAudioSources = player.GetComponentsInChildren<AudioSource>();

        foreach (var soundEffectSource in soundEffectAudioSources)
        {
            soundEffectSource.enabled = isEnabled;
        }
    }
}
