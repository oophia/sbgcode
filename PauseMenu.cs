using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    public GameObject pauseMenuUI;
    public GameObject canvasUI;

    public PlayerLife life;

    // sound
    public Toggle musicToggle;
    public Toggle soundEffectsToggle;

    private void Start()
    {
        // Initialize the toggle states based on AudioManager values
        musicToggle.isOn = AudioManager.instance.isMusicEnabled;
        soundEffectsToggle.isOn = AudioManager.instance.areSoundEffectsEnabled;
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        canvasUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        canvasUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelMenuScene");
    }

    // i meean restart game here
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        //idk man not supposed to do anything, steal code from level loader??
    }

    public void OnMusicToggle()
    {
        Debug.Log("OnMusicToggle called");  // Confirm it's called
        AudioManager.instance.ToggleMusic(musicToggle.isOn);
    }

    public void OnSoundEffectsToggle()
    {
        AudioManager.instance.ToggleSoundEffects(soundEffectsToggle.isOn);
    }

}
