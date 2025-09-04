using System;
using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    
    public Rigidbody2D bullet;
    private LogicManager _logicManager;
    void Start()
    {
        _logicManager = GameObject.FindGameObjectWithTag("LogicManager").GetComponent<LogicManager>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "Player Bounds")
        {
            Destroy(gameObject);
        } else if (other.gameObject.name == "Enemy(Clone)")
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
        }
    }
}
