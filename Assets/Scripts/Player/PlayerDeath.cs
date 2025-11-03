using System;
using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private float deathY = -5f;

    [SerializeField] private GameObject GameOverPanel;
    
    [SerializeField] private PlayerConfig player;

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
        Debug.Log(player.health);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike"))
        {
            GameOver(gameObject, GameOverPanel);
        }
        
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (collision.collider is EdgeCollider2D)
            {
                return;
            }
            
            player.DealDamage(collision.gameObject.GetComponent<PatrollingEnemy>().GetDamage());
            Debug.Log(player.health);
            
            if (player.health <= 0)
            {
                GameOver(gameObject, GameOverPanel);
            }
        }
    }
    
    //exposed the method as public and changed to static in order to use it in PatrollingEnemy class
    // public static void GameOver(GameObject player, GameObject gameOverPanel)
    private void GameOver(GameObject player, GameObject gameOverPanel)
    {
        Destroy(player);
        gameOverPanel.SetActive(true);
    }
}
