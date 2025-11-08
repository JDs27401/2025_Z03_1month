using System.Collections;
using System.Collections.Generic;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectManager : MonoBehaviour
{
    [SerializeField] private Button buttonLevel1;
    [SerializeField] private Button buttonLevel2;
    [SerializeField] private Button buttonLevel3;
    
    [SerializeField] private PlayerConfig playerConfig;

    private void Awake()
    {
        buttonLevel1.gameObject.SetActive(false);
        buttonLevel2.gameObject.SetActive(false);
        buttonLevel3.gameObject.SetActive(false);
    }
    
    private void Start()
    {
        if (playerConfig.Level1Finished)
        {
            buttonLevel1.gameObject.SetActive(true);
        }

        if (playerConfig.Level2Finished)
        {
            buttonLevel2.gameObject.SetActive(true);
        }

        if (playerConfig.Level3Finished)
        {
            buttonLevel3.gameObject.SetActive(true);
        }
    }
    
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void SelectLevel1()
    {
        SceneManager.LoadScene("Level1");
        ClearPlayerStats();
    }
    
    public void SelectLevel2()
    {
        SceneManager.LoadScene("Level2");
        ClearPlayerStats();
    }
    
    public void SelectLevel3()
    {
        SceneManager.LoadScene("Level3");
        ClearPlayerStats();
    }

    private void ClearPlayerStats()
    {
        playerConfig.possessesKey = false;
        playerConfig.points = 0;
        playerConfig.collectedCoins = 0;
        playerConfig.hasSword = false;
        playerConfig.health = 500;
        playerConfig.healthPotionPossessed = 1;
        Time.timeScale = 1f;
    }
}
