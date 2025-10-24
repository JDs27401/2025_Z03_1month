
using System;
using Unity.VisualScripting;
using UnityEngine;

public class PatrollingEnemy : MovingPlatform
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Rigidbody2D _rb;
    
    [SerializeField] private Collider2D edge; //has to be referenced in the editor
    [SerializeField] private Collider2D box; //this as well

    private new void Start()
    {
        base.Start();
        _rb = GetComponent<Rigidbody2D>();
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation; //freezing sprites rotation
    }

    private new void FixedUpdate()
    {
        base.FixedUpdate();
        
        spriteRenderer.flipX = _horizontal < 0; //references _horizontal variable from the MovingPlatform.cs in order to flip sprite
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //checking if collision was with a player
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }
        
        Collider2D thisCollider = collision.otherCollider;
        
        if (thisCollider == edge)
        {
            Debug.Log("Gracz trafił w głowę przeciwnika!");
            Destroy(gameObject);
        }
    }
}