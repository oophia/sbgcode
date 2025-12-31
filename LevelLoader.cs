using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{

    public Animator transition;

    public float transitionTime = 1f;

    //new stuff
    // Add background-related variables
    public Image backgroundImage; // Assign your background UI Image in the Inspector
    public List<Sprite> levelBackgrounds; // Add your background sprites for each level in order

    private void Start()
    {
        // Update the background when the menu loads
        UpdateBackground();
    }

    public void LoadNextLevel()
    {
        //coroutine: these delay the immediate switch and gives time for anim to play!
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 1));
        //errr this might be problamatic, loads the next scene in numerical order
    }

   
    IEnumerator LoadLevel(int levelIndex)
    {
        //play anim
       transition.SetTrigger("Start");
        //wait
        yield return new WaitForSeconds(transitionTime);
        //load scene
        SceneManager.LoadScene(levelIndex);
    }

    public void Level1()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 1));
    }

    public void Level2()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 2));
    }

    public void Level3()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 3));
    }

    public void Level4()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 4));
    }

    public void Level5()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 5));
    }

    public void Level6()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 6));
    }

    public void Level7()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 7));
    }

    public void Level8()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 8));
    }

    public void Level9()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 9));
    }

    public void Level10()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 10));
    }

    // this is from credits back to main menu
    public void Beginning()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex - 13));
    }

    ////new stuff
    //// Update the background image based on the highest unlocked level
    //private void UpdateBackground()
    //{
    //    int highestUnlockedLevel = PlayerPrefs.GetInt("HighestUnlockedLevel", 0); // Default to 0
    //    if (highestUnlockedLevel >= 0 && highestUnlockedLevel < levelBackgrounds.Count)
    //    {
    //        backgroundImage.sprite = levelBackgrounds[highestUnlockedLevel];
    //    }
    //}

    private void UpdateBackground()
    {
        // Get the highest unlocked level from PlayerPrefs
        int highestUnlockedLevel = PlayerPrefs.GetInt("levelsUnlocked", 0);

        // Adjust the index to match the level backgrounds
        int backgroundIndex = Mathf.Max(0, highestUnlockedLevel - 1); // Prevent negative index

        // Set the background sprite based on the adjusted index
        if (backgroundIndex >= 0 && backgroundIndex < levelBackgrounds.Count)
        {
            backgroundImage.sprite = levelBackgrounds[backgroundIndex];
            Debug.Log($"Background updated to: {levelBackgrounds[backgroundIndex].name}");
        }
        else
        {
            Debug.LogWarning("Background index is out of bounds or no backgrounds available!");
        }
    }

}
