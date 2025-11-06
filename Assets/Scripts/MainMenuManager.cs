using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private PlayerConfig playerConfig;
    
    public void GoToCredits()
    {
        SceneManager.LoadScene("Credits");
    }

    public void GoToLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Level1");
        playerConfig.Level1Finished = false;
        playerConfig.Level2Finished = false;
        playerConfig.Level3Finished = false;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
