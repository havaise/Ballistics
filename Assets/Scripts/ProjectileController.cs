using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    void Start()
    {
        // Регистрация выстрела в статистике
        GameManager.Instance?.RegisterShot();
    }
    
    void OnCollisionEnter(Collision collision)
    {
        // Обработка попадания в мишень
        if (collision.gameObject.CompareTag("Target"))
        {
            GameManager.Instance?.RegisterHit();
            Destroy(collision.gameObject); // Уничтожение мишени
        }
        
        // Уничтожение снаряда через короткое время
        Destroy(gameObject, 0.5f);
    }
}