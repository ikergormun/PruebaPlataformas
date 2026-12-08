using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    private Vector3 puntoInicio;
    //Referencias
    PlayerInput playerInput;
    SpriteRenderer sr;
    Rigidbody2D rb;

    [Header("Movimiento")]
    [SerializeField] float jumpForce;
    [SerializeField] float movementForce;

    Vector2 movementInput;
    public bool isGrounded;
    private void Awake()
    {
        puntoInicio = transform.position;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();

        Physics2D.queriesStartInColliders = false;
        isGrounded = false;
    }

    // Update is called once per frame
    void Update()
    {
        movementInput = playerInput.actions["Move"].ReadValue<Vector2>();

        if(movementInput.x != 0f)
        {
            if(movementInput.x > 0f)
            {
                sr.flipX = false;
            }
            else
            {
                sr.flipX = true;
            }
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if(context.performed && isGrounded)
        {
            Debug.Log("Jump");
            isGrounded = false;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void FixedUpdate()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down);
        Debug.DrawRay(transform.position, Vector2.down, Color.red, 0.45f);

        if (hit.collider != null && hit.distance < 0.5 && rb.linearVelocityY < 0.01f)
        {
            isGrounded = true;
        }
        rb.AddForce(Vector3.right * movementInput.x * movementForce);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Key") 
        {
            collision.transform.position = transform.position;
        }
        
        if(collision.gameObject.tag == "Agua")
        {
            transform.position = puntoInicio;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Key")
        {
            collision.transform.position = transform.position;
        }
    }
}
