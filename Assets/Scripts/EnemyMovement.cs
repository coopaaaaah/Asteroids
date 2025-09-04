using System;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Math.Abs(gameObject.transform.position.x) > 12 || Math.Abs(gameObject.transform.position.y) > 12)
        {
            Destroy(gameObject);
        }
    }
}
