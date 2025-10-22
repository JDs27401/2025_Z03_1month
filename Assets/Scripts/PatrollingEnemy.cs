
using System;
using Unity.VisualScripting;
using UnityEngine;

public class PatrollingEnemy : MovingPlatform
{
    private SpriteRenderer _sr;
    private Animator _animator;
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
        
        if (Vector2.Distance(transform.position, pointA.position) < 0.2f)
        {
            _horizontal = -1f;
        }

        if (Vector2.Distance(transform.position, pointB.position) < 0.2f)
        {
            _horizontal = 1f;
        }
        // Flip();
        
        // _animator.SetFloat("XInputAbs", Math.Abs(_horizontal));
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //checking if collision was with a player
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }
        
        Collider2D thisCollider = collision.otherCollider;

        //checking if collision was on top of the object
        if (thisCollider == edge)
        {
            Debug.Log("Gracz trafił w głowę przeciwnika!");
            Destroy(gameObject);
        }
        
        // if (thisCollider == box)
        // {
        //     PlayerDeath.GameOver(collision.gameObject, gameOverPanel);
        // }
    }
    
    private void Flip()
    {
        if (_horizontal > 0)
            _sr.flipX = false;
        else if (_horizontal < 0)
            _sr.flipX = true;
    }
}