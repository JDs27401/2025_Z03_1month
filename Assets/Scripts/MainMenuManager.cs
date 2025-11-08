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
        
        playerConfig.possessesKey = false;
        playerConfig.points = 0;
        playerConfig.collectedCoins = 0;
        playerConfig.hasSword = false;
        playerConfig.health = 500;
        playerConfig.healthPotionPossessed = 1;
        Time.timeScale = 1f;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
