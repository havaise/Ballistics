using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TrajectoryRenderer : MonoBehaviour
{
    [Header("Настройки отрисовки")]
    [SerializeField] private int pointsCount = 50;
    [SerializeField] private float timeStep = 0.1f;
    
    [Header("Физические параметры воздуха")]
    [SerializeField] private float dragCoefficient = 0.47f;
    [SerializeField] private float airDensity = 1.225f;
    
    private LineRenderer lineRenderer;
    
    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
    }
    
    public void DrawTrajectory(Vector3 startPosition, Vector3 startVelocity, float mass, float radius)
    {
        Vector3 position = startPosition;
        Vector3 velocity = startVelocity;
        
        // Расчет площади поперечного сечения
        float crossSectionArea = Mathf.PI * radius * radius;
        
        // Установка количества точек
        lineRenderer.positionCount = pointsCount;
        
        for (int i = 0; i < pointsCount; i++)
        {
            // Установка позиции точки
            lineRenderer.SetPosition(i, position);
            
            // Расчет силы сопротивления воздуха
            float speed = velocity.magnitude;
            Vector3 dragForce = Vector3.zero;
            
            if (speed > 0.01f)
            {
                float dragForceMagnitude = 0.5f * airDensity * dragCoefficient * crossSectionArea * speed * speed;
                dragForce = -velocity.normalized * dragForceMagnitude;
            }
            
            // Расчет результирующего ускорения
            Vector3 acceleration = Physics.gravity + (dragForce / mass);
            
            // Интегрирование методом Эйлера
            velocity += acceleration * timeStep;
            position += velocity * timeStep;
            
            // Прекращение расчета при столкновении с землей
            if (position.y < 0) 
            {
                lineRenderer.positionCount = i + 1;
                break;
            }
        }
    }
    
    public void ClearTrajectory()
    {
        lineRenderer.positionCount = 0;
    }
}