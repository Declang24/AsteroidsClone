using UnityEngine;
using System;

public class Asteroid : MonoBehaviour, IDamageable
{
    private HealthComponent health;
    private Rigidbody2D body;
    [SerializeField] private float minSpeed, maxSpeed;
    [SerializeField] private float minSpin, maxSpin;
    [SerializeField] private float damageToPlayer = 10000f;
    [SerializeField] private int asteroidPieces = 2;

    [Header("Score Settings")]
    [SerializeField] float scoreVal;
    public static event Action<float> onScoreIncrement;
    public static event Action<float> onUpdateAsteroidCount;

    [Header("Asteroid Sizes")]
    [SerializeField] private GameObject nextSizeDown;
    public enum AsteroidSize { Large, Medium, Small }
    public AsteroidSize size;


    private float dirX, dirY; private Vector3 spawnAngle; //Containers for determining angle of spawned asteroid
    private float speed; private float spinVal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<HealthComponent>();
        body = GetComponent<Rigidbody2D>();

        speed = GetSpeed();
        spinVal = GetTorqueValue();
        spawnAngle = GetSpawnAngle(); //Get Vector3 direction of asteroid
        body.linearVelocity = spawnAngle * speed * Time.deltaTime;
        body.AddTorque(spinVal, ForceMode2D.Impulse);
        onUpdateAsteroidCount?.Invoke(1); //Add 1 to asteroid count
        //Debug.Log($"Asteroid spawned with an angle of: {dirX}, {dirY},\nSpeed of: {speed}, Spin of: {spinVal}");
    }

    private Vector3 GetSpawnAngle()
    {
        //Vector3 Properties
        dirX = UnityEngine.Random.Range(-1f, 1f);
        dirY = UnityEngine.Random.Range(-1f, 1f);
        Vector3 spawnDir = new Vector3(dirX, dirY, 0f).normalized;

        return spawnDir;
    }

    private float GetTorqueValue()
    {
        return UnityEngine.Random.Range(minSpin, maxSpin);
    }

    private float GetSpeed()
    {
        float newSpeed = UnityEngine.Random.Range(minSpeed, maxSpeed);
        return newSpeed;
    }

    public void SplitAsteroid()
    {
        if (size == AsteroidSize.Large)
        {
            SpawnChildren(nextSizeDown, AsteroidSize.Medium);        
        }
        else if (size == AsteroidSize.Medium)
        {
            SpawnChildren(nextSizeDown, AsteroidSize.Small);
        }

        //Small asteroids are just destroyed
    }


    private void SpawnChildren(GameObject childPrefab, AsteroidSize nextSize)
    {
        if (childPrefab == null)
        {
            return;
        }

        // Can edit asteroidPieces in the inspector
        for (int i = 0; i < asteroidPieces; i++)
        {
            // Get spawnDirection and speed of a given asteroid piece
            Vector3 newSpawnDir = GetSpawnAngle();
            float newSpeed = GetSpeed();
            
            // Instantiate piece, store rigidbody2D and change name
            GameObject asteroidPiece = Instantiate(childPrefab, transform.position, Quaternion.identity, transform.parent);
            Rigidbody2D tempBody = asteroidPiece.GetComponent<Rigidbody2D>();
            asteroidPiece.name = $"{asteroidPiece.name}{i + 1}";

            // Project every asteroid piece into a random direction
            if (tempBody != null)
            {
                tempBody.linearVelocity = newSpawnDir * newSpeed * Time.deltaTime;
            }
        }

    }

    /// Interface Methods

    public void TakeDamage(float damageIn)
    {
        health.currentHealth -= damageIn;

        if (health.currentHealth <= 0)
        {
            SplitAsteroid();
            Destroy(gameObject);
            onUpdateAsteroidCount?.Invoke(-1); //Decrement asteroid count on score manager
            onScoreIncrement?.Invoke(scoreVal);
        }
    }

    /// Trigger Collider stuff

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damageToPlayer); //Instant kill
            }
        }
    }
}
