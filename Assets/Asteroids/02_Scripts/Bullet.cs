using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 2f;
    public float speed = 5f;
    public float damage = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    public void SetParameters(float lifetimeIn, float speedIn, float damageIn)
    {
        lifetime = lifetimeIn;
        speed = speedIn;
        damage = damageIn;
        //Debug.Log($"Bullet successfully initialised:\nLifetime: {lifetime},\nSpeed: {speed},\nDamage: {damage}");
        Destroy(this.gameObject, lifetime);
    }

    private void OnCollisionEnter2D(Collision2D collision) //Bullet will do this TO the collided gameobject
    {
        if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
            Destroy(gameObject);
        }

        //if (collision.gameObject.CompareTag("Enemy"))
        //{
        //    Destroy(collision.gameObject); //Note: Edit enemies or asteroids, this currently has no use case
        //    Destroy(gameObject);
        //}
    }

    //Getters

    public float GetDamage()
    {
        return damage;
    }
}
