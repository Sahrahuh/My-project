using UnityEngine;

public class mouvement : MonoBehaviour
{
    public float speed = 1;
    public Rigidbody2D rb;
    public bool isGrounded;
    public float jumpForce = 1;
    public LayerMask mask;
    bool doubleJumpUsed = false;
    float hDirection = 0f;
    float vDirection = 0f;
    public void Update()
    {
        hDirection = 0f;
        if (isGrounded) 
        {
         if (Input.GetKeyDown(KeyCode.Space))
            {
                vDirection = jumpForce;
                doubleJumpUsed = false;
            }
   
        }

        else if (!doubleJumpUsed)
        { 
            if (Input.GetKeyDown(KeyCode.Space))
            {
            vDirection = jumpForce;
            doubleJumpUsed = true;
            }

         }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            hDirection = -1f;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            hDirection = 1f;
        }

    }

    private void FixedUpdate()
    {
        isGrounded = CheckGround();
        if (vDirection != 0f)
        {
            rb.linearVelocity = new Vector2(hDirection * speed * Time.deltaTime, vDirection);
            vDirection = 0f;
        }
        else
        {
            rb.linearVelocity = new Vector2(hDirection * speed, rb.linearVelocity.y);
        }
    }
    public bool CheckGround()
    {
        var rayCastHit = Physics2D.Raycast(transform.position, new Vector2(0, -1), 1.1f, mask);
        if (rayCastHit)
        {
            return true;
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawRay(transform.position, Vector3.down * 1.1f);
    }

}

