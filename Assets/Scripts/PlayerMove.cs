using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;
    Animator animator;

    public float maxSpeed;
    public float jumpPower;
    public float moveSpeed;
    public float FallingThreshold = 0f;

    private int attackMotion;
    
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        maxSpeed = 7;
        jumpPower = 17;
        moveSpeed = 10;
        animator.SetInteger("attackMotion", 1);
        attackMotion = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonUp("Horizontal"))
        {
            rigid.velocity = new Vector2(0.1f * rigid.velocity.normalized.x, rigid.velocity.y);
        }

        if (Input.GetButton("Horizontal"))
        {
            spriteRenderer.flipX = Input.GetAxisRaw("Horizontal") == -1;
        }

        if (Mathf.Abs(rigid.velocity.x) < 0.3f)
        {
            animator.SetBool("isWalking", false);
        }
        else
        {
            animator.SetBool("isWalking", true);
        }

        if (Input.GetButtonDown("Jump") && !animator.GetBool("isJumping"))
        {
            rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            animator.SetBool("isJumping", true);
        }

        if (rigid.velocity.y <= -0.1)
        {
            //Falling = true;
            animator.SetBool("isFalling", true);
        }
        else
        {
            //Falling = false;
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            rigid.velocity = new Vector2(moveSpeed, rigid.velocity.y);
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            rigid.velocity = new Vector2(-moveSpeed, rigid.velocity.y);
        }

        if (Input.GetKeyDown(KeyCode.Z) && !animator.GetBool("isAttacking") && attackMotion == 1)
        {
            animator.SetBool("isAttacking", true);
            animator.SetInteger("attackMotion", 1);
            attackMotion = 2;
        }

        if (Input.GetKeyDown(KeyCode.Z) && !animator.GetBool("isAttacking") && attackMotion == 2)
        {
            animator.SetBool("isAttacking", true);
            animator.SetInteger("attackMotion", 2);
            attackMotion = 1;
        }



        Debug.DrawRay(rigid.position, Vector3.down, new Color(0, 1, 0));

        RaycastHit2D rayHit = Physics2D.Raycast(rigid.position, Vector3.down, 1f, LayerMask.GetMask("Platform"));
        if (rigid.velocity.y < 0)
        {
            if (rayHit.collider != null)
            {
                if (rayHit.distance < 0.75f)
                {
                    animator.SetBool("isJumping", false);
                    animator.SetBool("isFalling", false);

                }


            }
        }


    }

    public void AlertObservers(string message)
    {
        if (message.Equals("AttackAnimationEnded"))
        {
            animator.SetBool("isAttacking", false);
            // Do other things based on an attack ending.
        }
    }
}
