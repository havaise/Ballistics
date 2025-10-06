using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TargetController : MonoBehaviour
{
    [Header("Target Settings")]
    public float radius = 1f;

    public System.Action OnTargetDestroyed;

    void OnCollisionEnter(Collision collision)
    {
        // Check if hit by projectile
        if (collision.gameObject.CompareTag("Projectile"))
        {
            DestroyTarget();
        }
    }

    void DestroyTarget()
    {
        OnTargetDestroyed?.Invoke();

        Destroy(gameObject);
    }

    void OnBecameInvisible()
    {
        // Destroy when out of camera view
        DestroyTarget();
    }
}