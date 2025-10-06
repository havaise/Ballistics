using UnityEngine;

public class QuadraticDrag : MonoBehaviour
{
    private Rigidbody rb;
    private float crossSectionArea;
    
    // Константы должны совпадать с TrajectoryRenderer
    private const float DRAG_COEFFICIENT = 0.47f;
    private const float AIR_DENSITY = 1.225f;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    private void FixedUpdate()
    {
        // Применение силы сопротивления воздуха
        float speed = rb.linearVelocity.magnitude;
        if (speed > 0.01f)
        {
            float dragForceMagnitude = 0.5f * AIR_DENSITY * DRAG_COEFFICIENT * crossSectionArea * speed * speed;
            Vector3 dragForce = -rb.linearVelocity.normalized * dragForceMagnitude;
            rb.AddForce(dragForce, ForceMode.Force);
        }
    }
    
    public void SetPhysicalParams(float mass, float radius, Vector3 initialVelocity)
    {
        // Настройка Rigidbody
        rb.mass = mass;
        rb.linearVelocity = initialVelocity;
        
        // Расчет площади поперечного сечения
        crossSectionArea = Mathf.PI * radius * radius;
        
        // Визуальное масштабирование снаряда
        transform.localScale = Vector3.one * radius * 2f;
        
        // Настройка коллайдера
        SphereCollider collider = GetComponent<SphereCollider>();
        if (collider != null)
        {
            collider.radius = radius;
        }
    }
}