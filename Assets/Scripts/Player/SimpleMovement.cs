using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    
    [SerializeField] private float moveSpeed;
    private float move;


    [SerializeField] private float jumpForce = 20;
    private bool doubleJump;
    [SerializeField] private Transform groundCheck; //variable for collision reference
    [SerializeField] private LayerMask groundMask; //variable for Layer type to be perceived as "ground". I added custom one called "groud"
    
    [SerializeField] private float dashForce = 1000;
    private bool dash;

    // Start is called before the first frame update

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; //freezing sprites rotation
    }

    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        if (IsGrounded() && !Input.GetButton("Fire3"))
        {
            dash = true;
        }

        if (Input.GetButtonDown("Fire3") && rb.velocity.x != 0 && !IsGrounded() && dash)
        {
            // rb.velocity = new Vector2(rb.velocity.x * dashForce, rb.velocity.y);
            rb.AddForce(new Vector2(rb.velocity.x * dashForce, rb.velocity.y));
            dash = !dash;
            // print("Dash input test works");
        }

        if (IsGrounded() && !Input.GetButton("Jump"))
        {
            doubleJump = false;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (IsGrounded() || doubleJump)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                doubleJump = !doubleJump;
            }
            // rb.AddForce(new Vector2(rb.velocity.x, jumpForce));
        }
        
        
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundMask);
    }
}
