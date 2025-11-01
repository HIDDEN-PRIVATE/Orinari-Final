using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NewEnemyAi : MonoBehaviour
{
    Transform player;
    PlayerController Pcontroller;
    NavMeshAgent agent;
    Vector3 CurrentPosition;
    public float distance;
    private float Prot;
    CharacterInput _input;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = 5f;
        agent.stoppingDistance = 2.5f;

        player = GameObject.Find("Player").transform;

        Pcontroller = player.GetComponent<PlayerController>();
        _input = new CharacterInput();
    }

    // Start is called before the first frame update
    void Start()
    {

    }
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
        distance = Vector3.Distance(player.position, this.transform.position);
        CurrentPosition = transform.position;
        agent.SetDestination(player.position);

        agent.transform.position = CurrentPosition;
        RotationCheck();
        Rotate_Object();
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
    void Rotate_Object()
    {
        
        
        if (_input.Player.RotateRight.triggered | _input.Player.RotateLeft.triggered)
        {
            CurrentPosition.x =  player.position.x;
            CurrentPosition.z =  player.position.z;
            
            if (Prot == 0)
            {
                
                CurrentPosition.x += distance;
                
            }
            else if (Prot == 1)
            {
                CurrentPosition.z += distance;
            }
            else if(Prot == 2)
            {
                CurrentPosition.x -= distance;
                
            }
            else if (Prot == 3)
            {
                CurrentPosition.z -= distance;
            }
            CurrentPosition.y = transform.position.y;
            this.transform.position = CurrentPosition;
        }
        
        
    }

    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("Work");
        if (other.gameObject.CompareTag("PlayerSense"))
        {
            Pcontroller._health -= 1;
        }
    }
}
