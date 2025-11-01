using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterInput _controls; // Our _controls we defined
    private Vector3 _velocity; // To hold our current _velocity
    private Vector2 _move; // To hold our move
    private CharacterController _controller; // Character controller
    public float moveSpeed = 6f; // To calibrate our movement
    public float jumpHeight = 0.5f; // To calibrate our jump
    public float gravity = -9.81f; // To calibrate our gravity
    public Transform ground; // Ground check empty goes in here
    public float distanceToGround; // How close the ground needs to be to register
    public List<string> keysList = new List<string>();
    public LayerMask groundMask; // What layer is ground?
    // Start is called before the first frame update
    public float rotation; // 0 = front on, 1 = from right on etc
    public float jumpCount;
    private Vector3 _wallDirection;
    private float _directionWall;
    private Vector3 moving;
    public float _health = 10f;
    public string flip;
    void Start()
    {
        
    }

    void Awake()
    {
        _controls = new CharacterInput();
        _controller = GetComponent<CharacterController>();
    }

    void OnEnable()
    {
        _controls.Enable();
    }

    void OnDisable()
    {
        _controls.Disable();
    }

    public void KeyCounter(string newname)
    {
        keysList.Add(newname);
        Debug.Log(newname);
    }
    void Update()
    {
        Rotate();
        PlayerMovement();
        Grav();
        Jump();
    }

    private void Grav()
    {
        if (isGrounded() && _velocity.y < 0)
        {
            _velocity.y = -3f;
            jumpCount = 0;
        }
        _velocity.y += gravity * 2* Time.deltaTime;
        if (_velocity.y > 5f)
        {
            _velocity.y = 5f;
        }
        _controller.Move(_velocity * Time.deltaTime);
        
    }

    private bool isGrounded()
    {
        return Physics.CheckSphere(ground.position, distanceToGround, groundMask);
        
    }

    private void Rotate()
    {
        if (_controls.Player.RotateRight.triggered)
        {
            
            rotation += 1;
            if (rotation > 3)
            {
                rotation -= 4;
            }
        }
        if (_controls.Player.RotateLeft.triggered)
        {
            
            rotation -= 1;
            if (rotation < 0)
            {
                rotation += 4;
            }
        }
        
    }

    private void PlayerMovement()
    {
        _move = _controls.Player.Movement.ReadValue<Vector2>();
        if (rotation == 0)
        {
            moving = (_move.x * transform.right);
            
            
        }
        else if (rotation == 1)
        {
            moving = (_move.x * transform.forward);
            
        }
        else if (rotation == 2)
        {
            moving = (-1 * _move.x * transform.right);
            
        }
        else if (rotation == 3)
        {
            moving = (-1 * _move.x * transform.forward);
            
        }
        _controller.Move(moving * moveSpeed * Time.deltaTime);
    }

    private void Jump()
    {
        if (_controls.Player.Jump.triggered && isGrounded())
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -1.5f * gravity);
        }
        else if (_controls.Player.Jump.triggered && jumpCount > 0)
        {
            
            _velocity.y = Mathf.Sqrt(jumpHeight * -1.5f * gravity);
            _velocity = _wallDirection * moveSpeed;
            jumpCount = 0;
        }
    }

    

    
}
