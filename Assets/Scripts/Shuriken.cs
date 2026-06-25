using System;
using UnityEngine;

public class Shuriken : MonoBehaviour
{
    [SerializeField] private float _speed = 7f;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Vector2 _direction = Vector2.right;

    [SerializeField] private bool isFacingRight = true;

void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        _rb.gravityScale = 0;
    }

    void FixedUpdate()
    {
        // Así mantienes velocidad constante sin acumular fuerzas
        _rb.linearVelocity = _direction * _speed;
    }

    void Flip()
    {   
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void SetDirection(bool facingRight)
    {
        Debug.Log($"SetDirection llamado con facingRight = {facingRight}, {isFacingRight}");
        if (facingRight != isFacingRight)
        {
            Flip();
        }


        _direction = facingRight ? Vector2.right : Vector2.left;
        _rb.linearVelocity = _direction * _speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"Colisión con: {collision.gameObject.name}, Tag: {collision.gameObject.tag}");
        if(collision.gameObject.CompareTag("Terrain"))
        {
            Destroy(gameObject);
        }
    }
}
