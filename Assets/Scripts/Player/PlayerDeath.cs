using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private float deathY = -5f;

    public GameObject GameOverPanel;

    // Start is called before the first frame update
    void Start()
    {
        GameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < deathY)
        {
            GameOver(gameObject, GameOverPanel);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike"))
        {
            GameOver(gameObject, GameOverPanel);
        }
    }
    
    void GameOver(GameObject player, GameObject gameOverPanel)
    {
        Destroy(player);
        gameOverPanel.SetActive(true);
    }
}
