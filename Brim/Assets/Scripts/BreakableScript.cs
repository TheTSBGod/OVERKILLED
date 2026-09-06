using UnityEngine;
using System;

public class BreakableScript : MonoBehaviour
{
    public int Health;
    [SerializeField]
    private bool Destroyed = false;

    private void OnEnable()
    {
        if (Destroyed)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Attack"))
        {
            Health -= 1;
            if (Health <= 0)
            {
                BreakSelf();
            }
        }
    }

    private void BreakSelf()
    {
        gameObject.SetActive(false);
    }
}
