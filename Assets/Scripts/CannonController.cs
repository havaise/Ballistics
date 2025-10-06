using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private Transform cameraTransform;
    
    [Header("Настройки стрельбы")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private float muzzleVelocity = 20f;
    [SerializeField, Range(5, 85)] private float muzzleAngle = 45f;
    
    [Header("Случайные параметры снаряда")]
    [SerializeField] private float minMass = 0.5f;
    [SerializeField] private float maxMass = 2f;
    [SerializeField] private float minRadius = 0.1f;
    [SerializeField] private float maxRadius = 0.3f;
    
    [Header("Префабы")]
    [SerializeField] private GameObject projectilePrefab;
    
    [Header("Ссылки")]
    [SerializeField] private TrajectoryRenderer trajectoryRenderer;
    
    private Vector3 initialVelocity;
    private float currentMass;
    private float currentRadius;
    
    private void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
            
        GenerateRandomParameters();
    }
    
    private void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleShooting();
        UpdateTrajectory();
    }
    
    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        // Движение относительно камеры
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;
        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward.Normalize();
        cameraRight.Normalize();
        
        Vector3 movement = (cameraForward * vertical + cameraRight * horizontal) * 
                          moveSpeed * Time.deltaTime;
        transform.Translate(movement, Space.World);
    }
    
    private void HandleRotation()
    {
        float rotation = 0f;
        if (Input.GetKey(KeyCode.Q)) rotation = -1;
        else if (Input.GetKey(KeyCode.E)) rotation = 1;
        
        transform.Rotate(0, rotation * rotationSpeed * Time.deltaTime, 0);
    }
    
    private void HandleShooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
        
        // Регенерация параметров по клавише R
        if (Input.GetKeyDown(KeyCode.R))
        {
            GenerateRandomParameters();
        }
    }
    
    private void UpdateTrajectory()
    {
        if (trajectoryRenderer != null)
        {
            initialVelocity = CalculateVelocity(muzzleAngle);
            trajectoryRenderer.DrawTrajectory(muzzle.position, initialVelocity, currentMass, currentRadius);
        }
    }
    
    private void Shoot()
    {
        if (projectilePrefab == null) return;
        
        // Создание снаряда
        GameObject projectile = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        
        // Настройка физических параметров
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        QuadraticDrag quadraticDrag = projectile.GetComponent<QuadraticDrag>();
        
        if (rb != null && quadraticDrag != null)
        {
            quadraticDrag.SetPhysicalParams(currentMass, currentRadius, initialVelocity);
        }
        
        // Очистка траектории после выстрела
        if (trajectoryRenderer != null)
        {
            trajectoryRenderer.ClearTrajectory();
        }
        
        Debug.Log($"Выстрел: Масса={currentMass:F2}, Радиус={currentRadius:F2}");
        
        // Генерация новых параметров для следующего выстрела
        GenerateRandomParameters();
        
        // Автоуничтожение снаряда
        Destroy(projectile, 3f);
    }
    
    private Vector3 CalculateVelocity(float angle)
    {
        float vx = muzzleVelocity * Mathf.Cos(angle * Mathf.Deg2Rad);
        float vy = muzzleVelocity * Mathf.Sin(angle * Mathf.Deg2Rad);
        return muzzle.forward * vx + muzzle.up * vy;
    }
    
    private void GenerateRandomParameters()
    {
        currentMass = Random.Range(minMass, maxMass);
        currentRadius = Random.Range(minRadius, maxRadius);
        
        Debug.Log($"Новые параметры: Масса={currentMass:F2}, Радиус={currentRadius:F2}");
    }
}