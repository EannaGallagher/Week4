using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 2;
    public float speed = 20;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector2 direction)
    {
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        body.linearVelocity = direction * speed;
    }

}
