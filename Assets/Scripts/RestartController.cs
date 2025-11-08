using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartController : MonoBehaviour
{
    [SerializeField] PlayerConfig _playerConfig;
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        _playerConfig.possessesKey = false;
        _playerConfig.points = 0;
        _playerConfig.collectedCoins = 0;
        _playerConfig.hasSword = false;
        _playerConfig.health = 500;
        _playerConfig.healthPotionPossessed = 1;
        Time.timeScale = 1f;
    }

    public void Quit()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
    }
}
