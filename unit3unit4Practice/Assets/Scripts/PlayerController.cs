using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    private float zBound = 10f;

    public InputAction moveAction;

    private Rigidbody playerRb;
    private Vector2 moveInput;


    void Start()
    {
        playerRb = GetComponent<Rigidbody>();

        moveAction.Enable();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        ConstrainPlayerPositon(); 
    }

    private void FixedUpdate() 
    {
        MovePlayer(); 
    }

    //플레이어 이동
    void MovePlayer() 
    {
        float horizontalInput = moveInput.x;
        float verticalInput = moveInput.y;

        Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput);

        playerRb.AddForce(moveDirection*speed);
    }
    // 이동 경계 제한
    void ConstrainPlayerPositon() 
    {
        if(transform.position.z < -zBound) 
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -zBound);
        }

        if(transform.position.z > zBound) 
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zBound);
        }
    }
}
