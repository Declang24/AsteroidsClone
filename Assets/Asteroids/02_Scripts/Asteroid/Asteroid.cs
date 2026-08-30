using UnityEngine;

public class Asteroid : MonoBehaviour, IDamageable
{
    private HealthComponent health;
    private Rigidbody2D body;
    [Range(20f, 400f)]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damageToPlayer = 10000f;
    [SerializeField] private GameObject asteroidSpliter;
    private float dirX, dirY; private Vector3 spawnAngle; //Containers for determining angle of spawned asteroid

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<HealthComponent>();
        body = GetComponent<Rigidbody2D>();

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
        dirX = Random.Range(-1f, 1f);
        dirY = Random.Range(-1f, 1f);
        Vector3 spawnDir = new Vector3(dirX, dirY, 0f).normalized;

        return spawnDir;
    }

    private void Split() //When Asteroid is destroyed - Figure out new spawn angle, or if we even need it
    {
        GameObject splinterAsteroid1 = Instantiate(asteroidSpliter, this.transform);
    }

    /// Interface Methods

    public void TakeDamage(float damageIn)
    {
        health.currentHealth -= damageIn;
    }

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
