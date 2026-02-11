using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public float speed = 10;
    private Rigidbody2D body;
    private Transform target;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();

        //search the scene for the player
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }

    void Update()
    {
        if (target != null)
        {
            Vector2 direction = target.position - transform.position;
            body.linearVelocity = direction.normalized * speed;
        }
    }
}
