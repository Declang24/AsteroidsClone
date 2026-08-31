using UnityEngine;
using System;

public class Asteroid : MonoBehaviour, IDamageable
{
    public enum AsteroidSize { Large, Medium, Small }
    public AsteroidSize size;

    private HealthComponent health;
    private Rigidbody2D body;
    [SerializeField] private float minSpeed, maxSpeed;
    [SerializeField] private float damageToPlayer = 10000f;
    [SerializeField] private int asteroidPieces = 2;
    [SerializeField] private GameObject asteroidContainer;

    [Header("Asteroid Sizes")]
    [SerializeField] private GameObject asteroidMedium;
    [SerializeField] private GameObject asteroidSmall;


    private float dirX, dirY; private Vector3 spawnAngle; //Containers for determining angle of spawned asteroid
    private float speed;

    /// Actions
    public static event Action<GameObject> onAsteroidDeath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<HealthComponent>();
        body = GetComponent<Rigidbody2D>();

        speed = GetSpeed();
        spawnAngle = GetSpawnAngle(); //Get Vector3 direction of asteroid
        Debug.Log($"Asteroid spawned with an angle of: {dirX}, {dirY}, Speed of: {speed}");

    }

    private void FixedUpdate()
    {
        //body.AddForce(new Vector2(dirX, dirY), ForceMode2D.Force); //Continual movement?
        body.linearVelocity = spawnAngle * speed * Time.deltaTime;
    }

    private Vector3 GetSpawnAngle()
    {
        //Vector3 Properties
        dirX = UnityEngine.Random.Range(-1f, 1f);
        dirY = UnityEngine.Random.Range(-1f, 1f);
        Vector3 spawnDir = new Vector3(dirX, dirY, 0f).normalized;

        return spawnDir;
    }

    private float GetSpeed()
    {
        float newSpeed = UnityEngine.Random.Range(20f, 120f);
        return newSpeed;
    }

    public void SplitAsteroid()
    {
        if (size == AsteroidSize.Large)
        {
            SpawnChildren(asteroidMedium, AsteroidSize.Medium);        
        }
        else if (size == AsteroidSize.Medium)
        {
            SpawnChildren(asteroidSmall, AsteroidSize.Small);
        }
    }


    private void SpawnChildren(GameObject childPrefab, AsteroidSize nextSize)
    {
        if (childPrefab == null)
        {
            return;
        }

        for (int i = 0; i <= asteroidPieces; i++)
        {
            Debug.Log($"Asteroid of size {nextSize} spawned");
            Vector3 newSpawnDir = GetSpawnAngle();
            float newSpeed = GetSpeed();
            GameObject asteroidPiece = Instantiate(childPrefab, transform.position, 
                                                  Quaternion.Euler(newSpawnDir.x, newSpawnDir.y, 0)
                                                  );
            asteroidPiece.name = $"{asteroidPiece.name}{i + 1}";
        }

    }

    /// Interface Methods

    public void TakeDamage(float damageIn)
    {
        health.currentHealth -= damageIn;

        if (health.currentHealth <= 0)
        {
            Debug.Log("Asteroid is being destroyed in asteroid script");
            SplitAsteroid();
            onAsteroidDeath?.Invoke(gameObject);
            Destroy(gameObject);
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
                //Debug.Log($"{collision.gameObject.name} has taken {damageToPlayer} damage");
            }

        }
    }
}
