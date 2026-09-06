using Unity.VisualScripting;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("Stats")]
    public float Health;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject collided = collision.gameObject;
        if (collision.CompareTag("Attack") && Health > 0)
        {
            Health -= 1f;
            if (Health <= 0)
            {
                EnemyDeath();
            }
        }
    }

    private void EnemyDeath()
    {
        print("Enemy Died");
    }
}
