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

    private GameObject playerObj;

    private Animator animator;
    
    private bool canTakeDamage = true;
    private float IframeDuration = 2f;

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
            playerObj = gameObject;
            GameOver(gameObject, GameOverPanel);
        }
        // Debug.Log(player.health);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike"))
        {
            playerObj = gameObject;
            GameOver(gameObject, GameOverPanel);
        }
        
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (collision.collider is EdgeCollider2D)
            {
                return;
            }

            if (!canTakeDamage) return;
            
            player.DealDamage(collision.gameObject.GetComponent<PatrollingEnemy>().GetDamage());
            Debug.Log(player.health);
            StartCoroutine(IFrame());
            
            if (player.health <= 0)
            {
                playerObj = gameObject;
                GameOver(gameObject, GameOverPanel);
            }
        }
    }
    
    //exposed the method as public and changed to static in order to use it in PatrollingEnemy class
    // public static void GameOver(GameObject player, GameObject gameOverPanel)
    private void GameOver(GameObject player, GameObject gameOverPanel)
    {
        player.GetComponent<Animator>().Play("player_death_animation");
        gameOverPanel.SetActive(true);
    }

    private void OnFinishDeathAnimation()
    {
        Destroy(playerObj);
    }

    private IEnumerator IFrame()
    {
        canTakeDamage = false;
        yield return new WaitForSeconds(IframeDuration);
        canTakeDamage = true;
    }
}
