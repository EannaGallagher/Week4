using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Bullet BulletPrefab;

    void OnAttack()
    {
       Bullet bulletInstance = Instantiate(BulletPrefab, transform.position, Quaternion.identity);
        bulletInstance.Initialize(transform.up);
    }
}
