using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBound = 30;
    private float lowerBound = -10;
    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    
    void Update()
    {
        if(transform.position.z > topBound)
        {
           
            Destroy(gameObject);
        }
        else if (transform.position.z < lowerBound)
        {
           
            Destroy(gameObject);
        }
    }
}
