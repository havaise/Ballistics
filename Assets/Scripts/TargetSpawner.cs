using UnityEngine;
using System.Collections;

public class TargetSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject targetPrefab;
    public float spawnInterval = 3f;
    public int maxTargets = 5;
    public float spawnRadius = 10f;
    public float minHeight = 5f;
    public float maxHeight = 15f;
    
    [Header("Target Parameters")]
    public float minMass = 0.3f;
    public float maxMass = 1f;
    public float minRadius = 0.5f;
    public float maxRadius = 1.5f;
    public float minSpeed = 2f;
    public float maxSpeed = 8f;
    
    private int currentTargets = 0;
    
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }
    
    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (currentTargets < maxTargets)
            {
                SpawnTarget();
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    
    void SpawnTarget()
    {
        Vector3 spawnPos = transform.position + Random.onUnitSphere * spawnRadius;
        spawnPos.y = Random.Range(minHeight, maxHeight);
        
        GameObject target = Instantiate(targetPrefab, spawnPos, Random.rotation);
        currentTargets++;
        
        // Set random parameters
        float mass = Random.Range(minMass, maxMass);
        float radius = Random.Range(minRadius, maxRadius);
        
        SphereCollider collider = target.GetComponent<SphereCollider>();
        TargetController targetController = target.GetComponent<TargetController>();
        
        collider.radius = radius;
        targetController.radius = radius;
        targetController.OnTargetDestroyed += OnTargetDestroyed;
        
        // Scale visually
        target.transform.localScale = Vector3.one * radius * 2;
    }
    
    void OnTargetDestroyed()
    {
        currentTargets--;
    }
}