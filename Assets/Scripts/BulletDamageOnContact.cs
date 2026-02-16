using UnityEngine;

public class BulletDamageOnContact : MonoBehaviour
{
    public int Amount = 25;

    private void ApplyDamage(GameObject otherGameObject)
    {
        if (!otherGameObject.CompareTag("Player"))
        {
            Health health = otherGameObject.GetComponent<Health>();

            if (health != null)
            {
                health.ApplyDamage(Amount);
                Destroy(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ApplyDamage(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ApplyDamage(collision.gameObject);
    }


}
