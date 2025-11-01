using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyStartup : MonoBehaviour
{
    
    // Start is called before the first frame update
    void Start()
    {
        Invoke("DelayAddingScript", 0.1f);
    }

    void DelayAddingScript()
    {
        gameObject.AddComponent<NavMeshAgent>();
        gameObject.AddComponent<NewEnemyAi>();
        
        Destroy(gameObject.GetComponent<Rigidbody>());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
