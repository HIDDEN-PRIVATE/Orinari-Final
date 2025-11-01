using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Rotating_Object : MonoBehaviour
{
    Transform _player;
    PlayerController _controller;
    CharacterInput _input;
    private Vector3 _distanceP;
    private Vector3 _currentPosition;
    public float distance;
    private float Prot;
    
    
    

    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        _controller = _player.GetComponent<PlayerController>();
        _input = new CharacterInput();
    }

    // Start is called before the first frame update
    private void OnEnable()
    {
        _input.Enable();
    }

    private void OnDisable()
    {
        _input.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        
        
        
        distance = Vector3.Distance(_player.position, this.transform.position);
        RotationCheck();
        
        Rotate_Object();
    }
    
    void Rotate_Object()
    {
        
        
        if (_input.Player.RotateRight.triggered | _input.Player.RotateLeft.triggered)
        {
            _currentPosition.x =  _player.position.x;
            _currentPosition.z =  _player.position.z;
            
            if (Prot == 0)
            {
                
                _currentPosition.x += distance;
                
            }
            else if (Prot == 1)
            {
                _currentPosition.z += distance;
            }
            else if(Prot == 2)
            {
                _currentPosition.x -= distance;
                
            }
            else if (Prot == 3)
            {
                _currentPosition.z -= distance;
            }
            _currentPosition.y = transform.position.y;
            this.transform.position = _currentPosition;
        }
        
        
    }

    void RotationCheck()
    {
        if (_input.Player.RotateRight.triggered)
        {
            
            Prot += 1;
            if (Prot > 3)
            {
                Prot -= 4;
            }
        }
        if (_input.Player.RotateLeft.triggered)
        {
            
            Prot -= 1;
            if (Prot < 0)
            {
                Prot += 4;
            }
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("Work");
        if (other.gameObject.CompareTag("PlayerSense"))
        {
            _controller._health -= 1;
        }
    }
}
