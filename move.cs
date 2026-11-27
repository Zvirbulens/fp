using UnityEngine;

public class move : MonoBehaviour
{
    public Animator anim;
    public float speed = 5f;
    private Rigidbody2D rb;
    public int maxJumps = 2;
    public int jumpsLeft;
    

    public float jumpForce = 5f;
    private Vector2 movedericton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpsLeft = maxJumps;
    }

    // Update is called once per frame
    void Update()
    {
        movedericton.x = Input.GetAxisRaw("Horizontal");
        if(movedericton.x > 0 || movedericton.x < 0)
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }
        
        
        
        if (Input.GetKeyDown(KeyCode.Space) && jumpsLeft > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsLeft--;
        }
        movedericton = movedericton.normalized;

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movedericton.x * speed, rb.linearVelocity.y);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            jumpsLeft = maxJumps;
        }
       
    }
    

    
}
