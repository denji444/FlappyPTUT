using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BirdSelectMenu : MonoBehaviour
{
    // Key for storing the selected bird index in PlayerPrefs
    private const string SelectedBirdKey = "SelectedBirdIndex";

    // Call this method from the buttons in your Bird Selection Scene
    // Assign index 0 for the default bird, 1 for new_bird(2), etc.
    public void SelectBird(int birdIndex)
    {
        PlayerPrefs.SetInt(SelectedBirdKey, birdIndex);
        PlayerPrefs.Save();
        Debug.Log("Selected Bird Index: " + birdIndex);
        
        // Optionally go back to the main menu immediately, or let the user click a "Back" button
        LoadMainMenu();
    }

    [Tooltip("The Build Index of your Main Menu scene (usually 0). Check File > Build Settings.")]
    public int mainMenuSceneIndex = 0;

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneIndex); 
    }
}
