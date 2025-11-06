using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private MovingPlatform _movingPlatform;
    
    [SerializeField] private float moveSpeed;
    private float _horizontal; //variable responsible for tracking which side player is looking


    [SerializeField] private float jumpForce = 20;
    private bool _doubleJump;
    [SerializeField] private Transform groundCheck; //variable for collision reference
    [SerializeField] private LayerMask groundMask; //variable for Layer type to be perceived as "ground". I added custom one called "groud"
    
    private bool _canDash = true; //used to track if player already dashed - used to block and unblock it
    private bool _isDashing;
    [SerializeField] private float dashForce = 24f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCooldown = 2f;
    
    [SerializeField] private bool canDash;
    [SerializeField] private bool canDoubleJump;
    
    //used for Player Sprite flipping on X axis
    private SpriteRenderer _sr; 
    
    //used for changing animations
    private Animator _animator;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation; //freezing sprites rotation
        
        _sr = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        
        PhysicsMaterial2D mat = new PhysicsMaterial2D(); //this and next 2 lines prevents player from sticking to walls
        mat.bounciness = 0f;
        mat.friction = 0f;
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_isDashing)
        {
            if (!Input.GetButtonDown("Jump")) //but allows player to jump during dash
            {
                return; //prevents player from moving during dash    
            }
        }
        
        _horizontal = Input.GetAxis("Horizontal");
        _rb.velocity = new Vector2(_horizontal * moveSpeed, _rb.velocity.y);

        /*if (IsGrounded() && !Input.GetKeyDown(KeyCode.LeftShift))
        {
            canDash = true;
        }*/

        if (IsGrounded())
        {
            _doubleJump = true;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (IsGrounded())
            {
                _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
            }

            if (_doubleJump && !IsGrounded() && canDoubleJump)
            {
                _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
                _doubleJump = false;
            }
        }
            
        if (Input.GetKeyDown(KeyCode.LeftShift) && Input.GetButton("Horizontal") && _canDash && canDash) //fix for dashing in place
        {
            StartCoroutine(Dash());
        }
        
        Flip();
        
        _animator.SetFloat("XInputAbs", Math.Abs(_horizontal));
        _animator.SetBool("isGrounded", IsGrounded());
    }
    
    private void FixedUpdate()
    {
        if (!ReferenceEquals(_movingPlatform, null)) //changed from if(_movingPlatform == null
        {
            _rb.position += (Vector2)_movingPlatform.platformVelocity * Time.fixedDeltaTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            _movingPlatform = collision.gameObject.GetComponent<MovingPlatform>();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform")) //in-game platform has to have "Platform" tag added
        {
            _movingPlatform = null;
        }
    }

    //Method used to determine if Player sprite should be flipped or no
    private void Flip()
    {
        if (_horizontal > 0)
            _sr.flipX = false;
        else if (_horizontal < 0)
            _sr.flipX = true;
        
    }
    
    private IEnumerator Dash()
    {
        _canDash = false;
        _isDashing = true;
        _rb.velocity = new Vector2(transform.localScale.x * dashForce * _horizontal, 0f);
        yield return new WaitForSeconds(dashTime);
        _isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        _canDash = true;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundMask);
    }
}
