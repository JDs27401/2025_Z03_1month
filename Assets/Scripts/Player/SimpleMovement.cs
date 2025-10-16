using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    
    [SerializeField] private float moveSpeed;
    private float horizontal; //variable responsible for tracking which side player is looking


    [SerializeField] private float jumpForce = 20;
    private bool doubleJump;
    [SerializeField] private Transform groundCheck; //variable for collision reference
    [SerializeField] private LayerMask groundMask; //variable for Layer type to be perceived as "ground". I added custom one called "groud"
    
    private bool canDash = true; //used to track if player already dashed - used to block and unblock it
    private bool isDashing;
    [SerializeField] private float dashForce = 24f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCooldown = 2f;
    [SerializeField] private GameObject GOPanel; //variable to hold reference to UI panel

    // Start is called before the first frame update
    void Start()
    {
        GOPanel.SetActive(false);
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; //freezing sprites rotation
    }

    // Update is called once per frame
    void Update()
    {
        if (isDashing)
        {
            return; //prevents player from moving during dash
        }
        
        horizontal = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);

        /*if (IsGrounded() && !Input.GetKeyDown(KeyCode.LeftShift))
        {
            canDash = true;
        }*/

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
        }
            
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(Dash());
        }
    }
    
    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        rb.velocity = new Vector2(transform.localScale.x * dashForce * horizontal, 0f);
        yield return new WaitForSeconds(dashTime);
        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundMask);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Spike"))
        {
            Destroy(gameObject);
            GOPanel.SetActive(true);
        }
    }
}
