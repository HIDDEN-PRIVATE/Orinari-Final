using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sensor : MonoBehaviour
{
    private Rigidbody _rb;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Start is called before the first frame update
   

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = transform.parent.position;
        
    }
    
}
