using System.Collections;
using System.Collections.Generic;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonScript : MonoBehaviour
{
    public void start()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        //SceneManager.LoadScene("SampleScene");
    }

    public void OpenBirdMenu()
    {
        // You need to make sure the Bird Selection scene is added to Build Settings!
        // Loading by name is often safer if index order changes
        SceneManager.LoadScene("BirdSelectScene"); 
    }
    public void OnApplicationQuit()
    {
        Application.Quit();
    }
}
