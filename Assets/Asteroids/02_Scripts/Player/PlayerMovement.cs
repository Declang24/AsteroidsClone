using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour, IDamageable
{
    [Header("Primary Stats")]
    public float maxSpeed = 80f;
    public float accelRate = 10f; //MoveTowards Step
    public float decelRate = 20f; //MoveTowards Step
    private Vector2 currentVelocity;

    private Vector2 moveInput;
    private Vector2 mousePos;
    private Vector2 screenBoundary;

    private float objWidth;
    private float objHeight;

    private HealthComponent health;
    private PlayerInput input;
    public GameObject spriteObj;

    public static event Action onPlayerDeath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        screenBoundary = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        objWidth = spriteObj.GetComponent<SpriteRenderer>().bounds.size.x / 2;
        objHeight = spriteObj.GetComponent<SpriteRenderer>().bounds.size.y / 2;
        health = GetComponent<HealthComponent>();
        input = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        
        currentVelocity = DetermineVelocity();
        mousePos = input.Look;

        transform.Translate(currentVelocity * Time.deltaTime, Space.World);
        //CalculateBounds();
        LookAtMouse();   
    }

    private Vector2 DetermineVelocity()
    {
        //Determine if input is being made in either axis, configure accel value accordingly
        float xAccel = (input.Move.x != 0) ? accelRate : decelRate;
        float yAccel = (input.Move.y != 0) ? accelRate : decelRate;

        //Accounts for both accel and decel calculation, Time.deltaTime makes accel rate relatively suitable per frame
        currentVelocity.x = Mathf.MoveTowards(currentVelocity.x, input.Move.x * maxSpeed, xAccel * Time.deltaTime);
        currentVelocity.y = Mathf.MoveTowards(currentVelocity.y, input.Move.y * maxSpeed, yAccel * Time.deltaTime);

        return currentVelocity;
    }

    
    //Calculate Bounds - Contain player within screen boundaries
    void CalculateBounds()
    {
        Vector3 currentPos = transform.position; //Need variable to use Mathf.Clamp
        currentPos.x = Mathf.Clamp(transform.position.x, screenBoundary.x * -1 + objWidth, screenBoundary.x - objWidth);
        currentPos.y = Mathf.Clamp(transform.position.y, screenBoundary.y * -1 + objHeight, screenBoundary.y - objHeight);
        transform.position = currentPos;
    }

    //LookAtMouse - Apply target vector calculation to object rotation
    void LookAtMouse()
    {
        float rot_z = GetTargetVector();
        spriteObj.transform.rotation = Quaternion.Euler(0f, 0f, rot_z - 90);
    }

    //GetTargetVector - Retrieve vector from mouse pos to target, calculate rotation and return value
    public float GetTargetVector()
    {
        Vector3 rotOffset = Camera.main.ScreenToWorldPoint(mousePos) - transform.position; //Get direction vector
        float rot_z = Mathf.Atan2(rotOffset.y, rotOffset.x) * Mathf.Rad2Deg; //Calculate look angle and convert to degrees
        return rot_z;
    }

    //////////////////////
    //Interface methods///
    //////////////////////
    
    public void TakeDamage(float damageIn)
    {
        health.currentHealth -= damageIn;

        if (health.currentHealth <= 0)
        {
            Debug.Log("Player died!");
            Destroy(gameObject);
            onPlayerDeath?.Invoke(); //Tell Score manager player has died
        }
    }
}
