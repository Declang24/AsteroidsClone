using UnityEngine;

public class PlayerMovement : MonoBehaviour, IDamageable
{
    [Header("Primary Stats")]
    public float speed = 10f;

    private Vector2 moveInput;
    private Vector2 mousePos;
    private Vector2 screenBoundary;

    private float objWidth;
    private float objHeight;

    private HealthComponent health;
    private PlayerInput input;
    public GameObject spriteObj;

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
        //moveInput.x = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        //moveInput.y = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        mousePos = input.Look;
        moveInput = speed * Time.deltaTime * input.Move;

        transform.Translate(moveInput.x, moveInput.y, 0);
        CalculateBounds();
        LookAtMouse();   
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
    }
}
