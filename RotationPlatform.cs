using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationPlatform : MonoBehaviour
{
    PlayerController Pcontroller;
    Transform Player;
    
    
    Vector3 CurrentPosition;
    Vector3 ReturnPosition;

    private void Awake()
    {
        Player = GameObject.Find("Player").transform;
        Pcontroller = Player.GetComponent<PlayerController>();
        
    }

    // Start is called before the first frame update
    void Start()
    {
        ReturnPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        RotatingPlatform();
    }

    void RotatingPlatform()
    {
        CurrentPosition = transform.position;
        
        if (Pcontroller.rotation == 0 | Pcontroller.rotation == 2)
        {
            
            CurrentPosition.z =  Player.position.z;
            CurrentPosition.x = ReturnPosition.x;
            
        }
        if (Pcontroller.rotation == 1 | Pcontroller.rotation == 3)
        {
            CurrentPosition.x =  Player.position.x;
            CurrentPosition.z = ReturnPosition.z;
            
            
        }
        
        transform.position = Vector3.MoveTowards(transform.position, CurrentPosition, Time.deltaTime*10);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PlayerSense"))
        {
            Player.parent = this.gameObject.transform;
        }
    }

    private void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("PlayerSense"))
        {
            Player.parent = null;
        }
    }
}
