using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    Transform player;
    PlayerController playerController;
    CharacterInput characterInput;
    float rotation;
    private Vector3 Rotationset;
    
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void Awake()
    {
        player =  GameObject.FindGameObjectWithTag("Player").transform;
        characterInput = new CharacterInput();
        playerController = player.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        RotationCheck();
        RotateObject();
    }

    void OnEnable()
    {
        characterInput.Enable();
    }

    void OnDisable()
    {
        characterInput.Disable();
    }

    void RotateObject()
    {
        if (rotation == 0 | rotation == 2)
        {
            transform.rotation = new Quaternion(0,0,0,1);
        }
        else if (rotation == 1 |  rotation == 3)
        {
            transform.rotation = new Quaternion(0,-0.707106829f,0,0.707106829f);
        }

    }

    void RotationCheck()
    {
        if (characterInput.Player.RotateRight.triggered)
        {
            
            rotation += 1;
            if (rotation > 3)
            { 
                rotation -= 4;
            }
        }
        if (characterInput.Player.RotateLeft.triggered)
        {
            
            rotation -= 1;
            if (rotation < 0)
            { 
                rotation += 4;
            }
        }
        
        
    }
}
