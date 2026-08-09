using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 2f;
    public float speed = 5f;
    public float damage = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        KillBullet();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    void KillBullet()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
        {
            damageable.TakeDamage(1);
            Destroy(gameObject);
        }

        //if (collision.gameObject.CompareTag("Enemy"))
        //{
        //    Destroy(collision.gameObject); //Note: Edit enemies or asteroids, this currently has no use case
        //    Destroy(gameObject);
        //}
    }
}
