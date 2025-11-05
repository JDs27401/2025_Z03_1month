using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNextLevel : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] PlayerConfig _playerConfig;
    [SerializeField] public string levelToLoad;
    [SerializeField] public int coinsRequired;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Debug.LogError(_playerConfig.collectedCoins);
        if (collision.gameObject.CompareTag("Player") && _playerConfig.collectedCoins >= coinsRequired)
        {
            SceneManager.LoadScene(levelToLoad, LoadSceneMode.Single);
            _playerConfig.possessesKey = false;
            _playerConfig.points = 0;
            _playerConfig.collectedCoins = 0;
        }

    }
}
