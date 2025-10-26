
using System;
using Unity.VisualScripting;
using UnityEngine;

public class PatrollingEnemy : MovingPlatform
{
    private SpriteRenderer _sr;
    private Rigidbody2D _rb;
    
    private Collider2D _edge;

    private new void Start()
    {
        base.Start();
        _rb = GetComponent<Rigidbody2D>();
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation; //freezing sprites rotation
        
        _sr = GetComponent<SpriteRenderer>();
        
        _edge = GetComponent<EdgeCollider2D>();
    }

    private new void FixedUpdate()
    {
        base.FixedUpdate();
        
        _sr.flipX = _horizontal < 0; //references _horizontal variable from the MovingPlatform.cs in order to flip sprite
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //checking if collision was with a player
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }
        
        Collider2D thisCollider = collision.otherCollider;
        
        if (thisCollider == _edge)
        {
            Debug.Log("Gracz trafił w głowę przeciwnika!");
            Destroy(gameObject);
        }
    }
}