using UnityEngine;
using System;
using System.Collections;
using UnityEditor.Rendering;
using FMOD.Studio;
using Unity.VisualScripting;

public class Asteroid : MonoBehaviour, IDamageable
{
    private HealthComponent health;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private PolygonCollider2D col;
    [SerializeField] private float minSpeed, maxSpeed;
    [SerializeField] private float minSpin, maxSpin;
    [SerializeField] private float damageToPlayer = 10000f;
    [SerializeField] private int asteroidPieces = 2;
    [SerializeField] private float spawnGracePeriod = 1f;
    private float blinkPeriod = 0.95f;

    private EventInstance asteroidBlinkSound;

    [Header("Score Settings")]
    [SerializeField] float scoreVal;
    public static event Action<float> onScoreIncrement;
    public static event Action<float> onUpdateAsteroidCount;

    [Header("Asteroid Sizes")]
    [SerializeField] private GameObject nextSizeDown;
    public enum AsteroidSize { Large, Medium, Small }
    public AsteroidSize size;


    [Header("Sprite Settings")]

    // Default colours
    [SerializeField] private Color active = Color.white;
    [SerializeField] private Color inactive = Color.gray;

    private float dirX, dirY; private Vector3 spawnAngle; //Containers for determining angle of spawned asteroid
    private float speed; private float spinVal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<HealthComponent>();
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<PolygonCollider2D>();
        asteroidBlinkSound = AudioManager.instance.CreateInstance(FMODEvents.instance.asteroidBlink);

        speed = GetSpeed();
        spinVal = GetTorqueValue();
        spawnAngle = GetSpawnAngle(); //Get Vector3 direction of asteroid
        body.linearVelocity = spawnAngle * speed * Time.deltaTime;
        body.AddTorque(spinVal, ForceMode2D.Impulse);
        onUpdateAsteroidCount?.Invoke(1); //Add 1 to asteroid count
        //Debug.Log($"Asteroid spawned with an angle of: {dirX}, {dirY},\nSpeed of: {speed}, Spin of: {spinVal}");

        DetermineAsteroid(); //If large (newly spawned in) treat it as such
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

    private void DetermineAsteroid()
    {
        if (size == AsteroidSize.Large) // Should only happen to newly spawned asteroids, no pieces
        {
            // Gray out asteroid via SpriteRenderer for a certain amount of time, maybe make it blink a bit
            // Disable collider as well, when time runs out, turn sprite to white and enable collider
            StartCoroutine(HandleSpawnProperties());
            StartCoroutine(AsteroidSpawnBlink());
            AudioManager.instance.PlayOneShot(FMODEvents.instance.asteroidSpawn, this.transform.position);
        }
    }

    public void ToggleSpriteRenderer()
    {
        if (sprite != null)
        {
            sprite.enabled = !sprite.enabled;
        }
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

        if (size != AsteroidSize.Small) // For sound effects
        {
            AudioManager.instance.PlayOneShot(FMODEvents.instance.asteroidSplit, this.transform.position);
        } 
        else // Small asteroids die when broken
        {
            AudioManager.instance.PlayOneShot(FMODEvents.instance.asteroidDeath, this.transform.position);
        }
    }

    private void SpawnChildren(GameObject childPrefab, AsteroidSize nextSize)
    {
        if (childPrefab == null)
        {
            return;
        }

        //AudioManager.instance.PlayOneShot(FMODEvents.instance.asteroidHit, this.transform.position);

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

    // Interface Methods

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
        else
        {
            //AudioManager.instance.PlayOneShot(FMODEvents.instance.asteroidHit, this.transform.position);
        }
    }

    // Trigger Collider stuff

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

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Asteroid"))
    //    { 
    //        AudioManager.instance.PlayOneShot(FMODEvents.instance.asteroidBump, this.transform.position); 
    //    }      
    //}

    // Coroutines

    IEnumerator HandleSpawnProperties()
    {
        col.enabled = false;
        sprite.color = inactive;
        yield return new WaitForSeconds(spawnGracePeriod);
        AudioManager.instance.PlayOneShot(FMODEvents.instance.asteroidSpawn, this.transform.position);
        col.enabled = true;
        sprite.color = active;
    }


    IEnumerator AsteroidSpawnBlink()
    {
        PLAYBACK_STATE playbackState;
        asteroidBlinkSound.getPlaybackState(out playbackState);
        if (playbackState.Equals(PLAYBACK_STATE.STOPPED))
        {
            asteroidBlinkSound.start();
        }

        InvokeRepeating("ToggleSpriteRenderer", 0, 0.05f);
        yield return new WaitForSeconds(blinkPeriod);
        CancelInvoke("ToggleSpriteRenderer");
        asteroidBlinkSound.stop(STOP_MODE.ALLOWFADEOUT);
        if (sprite.enabled == false) //Ensure its left on
        {
            ToggleSpriteRenderer();
        }


    }
}
