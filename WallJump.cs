using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallJump : MonoBehaviour
{
    PlayerController _player;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PlayerSense"))
        {
            _player =  collision.gameObject.GetComponentInParent<PlayerController>();
            _player.jumpCount += 1;
            
        }
    }
    
}
