using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    private bool hasHit = false;
    
    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;
        Debug.Log("Bullet hit: " + collision.gameObject.name);

        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            hasHit = true;
            Debug.Log("Enemy detected!");
            enemy.TakeDamage();
        }
    }
}