using System;
using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;

public class PlayerMovement : MonoBehaviour
{

    public Rigidbody2D ship;
    public Rigidbody2D bullet;
    public GameObject firePoint;
    private InputAction _moveAction;
    private InputAction _fireAction;
    
    [SerializeField] 
    private float _moveSpeed = 1.2f;
    
    [SerializeField] 
    private float _bulletSpeed = 100f;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _fireAction = InputSystem.actions.FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = _moveAction.ReadValue<Vector2>().normalized;
        if (_moveAction.inProgress)
        {
            if (direction == Vector2.right)
            {
                ship.transform.Rotate(0, 0, -.6f);
            } else if (direction == Vector2.left)
            {
                ship.transform.Rotate(0, 0, .6f);
            } else if (direction == Vector2.up)
            {
                ship.AddForce(transform.up * _moveSpeed);
            } else if (direction == Vector2.down)
            {
                ship.AddForce(-transform.up * _moveSpeed);
            }
            
        }

        if (_fireAction.triggered)
        {
            FireBullet();
        }
    }

    void FireBullet()
    {
        Rigidbody2D firedBullet = Instantiate(bullet, firePoint.transform.position, firePoint.transform.rotation);
        firedBullet.AddForce(transform.up * _bulletSpeed);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        ship.linearVelocity = Vector2.zero;
    }
}
