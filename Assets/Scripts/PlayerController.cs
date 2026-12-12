using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float moveSpeed = 6f;
    public float jumpForce = 4f;

    public float airDrag = 2f;
    public float groundDrag = 6f;

    public float moveMultiplier = 10f;
    public float airMultiplier = 0.5f;

    Vector3 moveDirection;
    float v;
    float h;
    float playerHeight = 2f;
    bool isGrounded;
    bool shouldJump = false;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //get rb component
    }

    // Update is called once per frame
    void Update()
    {
        //raycast to ground to update grounded bool
        isGrounded = Physics.Raycast(transform.position, Vector3.down, playerHeight / 2 + 0.1f);
        //Get Inputs
        GetInput();
        //Control Drag
        ControlDrag();
        //Control Speed
        ControlSpeed();

        //jump controls
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            shouldJump = true;
            isGrounded = false;
        }
    }

    private void FixedUpdate()
    {
        //Move Player
        MovePlayer();

        if(shouldJump)
                    {
            shouldJump = false;
            Jump();
          
        }
    }

    //function to get imput
    void GetInput()
    {
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");

        moveDirection = transform.forward * v + transform.right * h;
    }

    //function to move player
    void MovePlayer()
    {
        if (isGrounded)
        {
            //we are on the ground
            rb.AddForce(moveDirection.normalized * moveSpeed * moveMultiplier, ForceMode.Acceleration);
        }
       else if(!isGrounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * airMultiplier, ForceMode.Acceleration);
        }
    }

    void Jump()
    {
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    // function to jump

    //function to control drag
    void ControlDrag()
    {
        if(isGrounded)
        {
            rb.linearDamping = groundDrag;
        }
        else
        {
            rb.linearDamping = airDrag;
        }
    }

    //function to control speed

    void ControlSpeed()
    {
        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        
        if(flatVelocity.magnitude > moveSpeed)
        {
            Vector3 limitVelocity = flatVelocity.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitVelocity.x, rb.linearVelocity.y, limitVelocity.x);
        }
    }
}

