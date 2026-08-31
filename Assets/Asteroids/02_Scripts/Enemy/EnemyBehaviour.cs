using UnityEngine;

public class EnemyBehaviour : MonoBehaviour, IDamageable
{
    public float speed = 5f;
    [SerializeField] private Transform plTarget;
    private bool canChase = false; //Can chase player
    private SpriteRenderer spriteObj;
    private HealthComponent health;
    //Enemy should move towards player constantly and rotate to face them

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteObj = GetComponentInChildren<SpriteRenderer>(); //Retrieves Sprite Renderer found in sprite child of enemy
        health = GetComponent<HealthComponent>();
        SetChase(true);
    }

    // Update is called once per frame
    void Update()
    {
        if(plTarget != null)
        {
            LookAtPlayer(plTarget); //Look at Player

            if (canChase)
            {
                Chase(plTarget); //Chase Player
            }
        }
    }

    private void Chase(Transform target)
    {
        float correctedSpeed = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target.position, correctedSpeed);
    }

    private void LookAtPlayer(Transform target)
    {
        Vector3 rotOffset = target.position - transform.position;
        float rot_z = Mathf.Atan2(rotOffset.y, rotOffset.x) * Mathf.Rad2Deg;
        spriteObj.transform.rotation = Quaternion.Euler(0, 0, rot_z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(1);
            }
        }
    }


    //////////////////////
    //Interface methods///
    //////////////////////

    public void TakeDamage(float damageIn)
    {
        Debug.Log($"Health: {health}, Damage received: {damageIn}");
        health.currentHealth -= damageIn;
        Debug.Log($"Resulting health: {health}");

        if (health.currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    //////////////////////
    ///Getters, Setters///
    //////////////////////
    
    private void SetChase(bool chaseFlag)
    {
        canChase = chaseFlag;
    }

}
