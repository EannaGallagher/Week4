using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    private Health health;

    private void Start()
    {
        health = GetComponent<Health>();
    }

    void Update()
    {
        if (health.GetHealth() == 0)
        {
            Destroy(gameObject);
        }
    }
}
