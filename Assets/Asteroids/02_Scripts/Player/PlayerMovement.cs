using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class PlayerMovement : MonoBehaviour, IDamageable
{
    [Header("Primary Stats")]
    [SerializeField] private int lifeCount = 3;
    private int oLifeCount; // Original number for checking against

    public float maxSpeed = 80f;
    public float accelRate = 10f; // MoveTowards Step
    public float decelRate = 20f; // MoveTowards Step
    private float invulnTime = 2.5f; // Time before player is vulnerable again after respawning
    private Vector2 currentVelocity;

    private Vector2 moveInput;
    private Vector2 mousePos;
    private bool canLook;
    private Vector2 screenBoundary;

    private float objWidth;
    private float objHeight;

    private HealthComponent health;
    private PlayerInput input;
    public GameObject spriteObj;
    private BoxCollider2D playerCol;
    [SerializeField] private SpriteRenderer sprite;

    public static event Action<int> onPlayerDeath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        screenBoundary = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        objWidth = spriteObj.GetComponent<SpriteRenderer>().bounds.size.x / 2;
        objHeight = spriteObj.GetComponent<SpriteRenderer>().bounds.size.y / 2;
        health = GetComponent<HealthComponent>();
        input = GetComponent<PlayerInput>();
        playerCol = GetComponent<BoxCollider2D>();

        canLook = true;
        oLifeCount = lifeCount;
        HandlePlayerSpawn(); // Just for spawning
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

    private void OnEnable()
    {
        PauseMenu.playerRotToggle += TogglePlayerRotation;
    }

    private void OnDisable()
    {
        PauseMenu.playerRotToggle -= TogglePlayerRotation;
    }

    private Vector2 DetermineVelocity()
    {
        // Determine if input is being made in either axis, configure accel value accordingly
        float xAccel = (input.Move.x != 0) ? accelRate : decelRate;
        float yAccel = (input.Move.y != 0) ? accelRate : decelRate;

        // Accounts for both accel and decel calculation, Time.deltaTime makes accel rate relatively suitable per frame
        currentVelocity.x = Mathf.MoveTowards(currentVelocity.x, input.Move.x * maxSpeed, xAccel * Time.deltaTime);
        currentVelocity.y = Mathf.MoveTowards(currentVelocity.y, input.Move.y * maxSpeed, yAccel * Time.deltaTime);

        return currentVelocity;
    }

    
    // Calculate Bounds - Contain player within screen boundaries
    void CalculateBounds()
    {
        Vector3 currentPos = transform.position; //Need variable to use Mathf.Clamp
        currentPos.x = Mathf.Clamp(transform.position.x, screenBoundary.x * -1 + objWidth, screenBoundary.x - objWidth);
        currentPos.y = Mathf.Clamp(transform.position.y, screenBoundary.y * -1 + objHeight, screenBoundary.y - objHeight);
        transform.position = currentPos;
    }

    // LookAtMouse - Apply target vector calculation to object rotation
    void LookAtMouse()
    {
        if (canLook) // For pause menu functionality
        {
            float rot_z = GetTargetVector();
            spriteObj.transform.rotation = Quaternion.Euler(0f, 0f, rot_z - 90);
        }
    }

    // GetTargetVector - Retrieve vector from mouse pos to target, calculate rotation and return value
    public float GetTargetVector()
    {
        Vector3 rotOffset = Camera.main.ScreenToWorldPoint(mousePos) - transform.position; //Get direction vector
        float rot_z = Mathf.Atan2(rotOffset.y, rotOffset.x) * Mathf.Rad2Deg; //Calculate look angle and convert to degrees
        return rot_z;
    }

    // HandlePlayerSpawn - Determine life count of player and determine whether to "respawn" or destroy

    public void HandlePlayerSpawn()
    {
        if (lifeCount > 0)
        {
            if (lifeCount != oLifeCount) // Prevent starting playerHit sfx with scene re/start
            {
                AudioManager.instance.PlayOneShot(FMODEvents.instance.playerHit, this.transform.position);
            }
            transform.position = Vector2.zero;
            StartCoroutine(HandleRespawn());
            StartCoroutine(HandleRespawnBlink());
        }
        else // 0 or less
        {
            AudioManager.instance.PlayOneShot(FMODEvents.instance.playerHitDeath, this.transform.position);
            SceneManager.LoadScene(2); // On death, change scene to results scene
        }
    }

    // Toggle Sprite

    public void ToggleSpriteRenderer()
    {
        if(sprite != null)
        {
            sprite.enabled = !sprite.enabled;
        }
    }

    // Toggle rotation for pause menu

    private void TogglePlayerRotation()
    {
        canLook = !canLook;
    }

    //////////////////////
    //Interface methods///
    //////////////////////
    
    public void TakeDamage(float damageIn)
    {
        health.currentHealth -= damageIn;

        if (health.currentHealth <= 0)
        {
            lifeCount--;
            Debug.Log($"Player died!\nLives left: {lifeCount}");
            HandlePlayerSpawn();
            onPlayerDeath?.Invoke(lifeCount); // Tell Score manager player has lost life or died
        }
    }

    /////////////////////
    ///Coroutines////////
    /////////////////////
    
    IEnumerator HandleRespawn()
    {
        //Debug.Log($"Player respawned, collider disabled for {invulnTime} seconds");
        playerCol.enabled = false;
        yield return new WaitForSeconds(invulnTime);
        //Debug.Log("Player collider enabled again");
        playerCol.enabled = true;
    }

    IEnumerator HandleRespawnBlink()
    {
        InvokeRepeating("ToggleSpriteRenderer", 0, 0.05f);
        yield return new WaitForSeconds(invulnTime);
        CancelInvoke("ToggleSpriteRenderer");

        if (sprite.enabled == false) //Ensure its left on
        {
            ToggleSpriteRenderer();
        }

        
    }    
}
