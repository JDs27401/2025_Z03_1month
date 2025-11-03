
using System;
using Unity.VisualScripting;
using UnityEngine;

public class PatrollingEnemy : MovingPlatform
{
    [SerializeField] private int damage = 250;
    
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
        
        if (_targetPosition == pointA.position && IsPlayerBetween(transform, _targetPosition, collision.gameObject.transform))
        {
            _targetPosition = pointB.position;
            _horizontal = -1;
        }
        else if  (_targetPosition == pointB.position && IsPlayerBetween(transform, _targetPosition, collision.gameObject.transform))
        {
            _targetPosition = pointA.position;
            _horizontal = 1;
        }
        
        Collider2D thisCollider = collision.otherCollider;
        
        if (thisCollider == _edge)
        {
            Debug.Log("Gracz trafił w głowę przeciwnika!");
            Destroy(gameObject);
        }
    }
    
    private bool IsPlayerBetween(Transform enemy, Vector3 target, Transform player)
    {
        // porównanie po osi X
        return (player.position.x > Mathf.Min(enemy.position.x, target.x)) &&
               (player.position.x < Mathf.Max(enemy.position.x, target.x));
    }

    public int GetDamage()
    {
        return damage;
    }
}