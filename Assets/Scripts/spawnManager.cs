using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnManager : MonoBehaviour
{
    PlayerController playerControllerScript;
    float startDelay = 2;
    float repeatRate = 2;
    public GameObject obstaclePrefab;
    Vector3 spawnPos = new Vector3(50, 0, 4);
    // Start is called before the first frame update
    void Start()
    {
        //get the components/info on the playercontroller script
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }

    // Update is called once per frame
    void Update()
    {
      
    }
    void SpawnObstacle()
    {
        if(playerControllerScript.gameOver == false)
        {
        Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
        }
    }
}
