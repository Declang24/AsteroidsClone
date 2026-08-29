using UnityEngine;

public class Asteroid : MonoBehaviour, IDamageable
{
    private HealthComponent health;
    private Rigidbody2D body;
    [Range(20f, 400f)]
    [SerializeField] private float speed = 20f;
    private float dirX, dirY; private Vector3 spawnAngle; //Containers for determining angle of spawned asteroid

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<HealthComponent>();
        body = GetComponent<Rigidbody2D>();

        //Vector3 Properties
        dirX = Random.Range(-1f, 1f);
        dirY = Random.Range(-1f, 1f);
        spawnAngle = new Vector3(dirX, dirY, 0f).normalized;

        Debug.Log($"Asteroid spawned with an angle of: {dirX}, {dirY}, Speed of: {speed}");

    }

    // Update is called once per frame
    void Update()
    {
        //transform.position += spawnAngle * speed * Time.deltaTime;  
    }

    private void FixedUpdate()
    {
        //body.AddForce(new Vector2(dirX, dirY), ForceMode2D.Force); //Continual movement?
        body.linearVelocity = spawnAngle * speed * Time.deltaTime;
    }

    /// Interface Methods

    public void TakeDamage(float damageIn)
    {
        health.currentHealth -= damageIn;
    }
}
