using System.Collections;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    PlayerMovement pm;
    float shootAngle;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletContainer;

    [Header("Bullet Properties")]
    [SerializeField] private GameObject bulletGO; ///    "Bullet GameObject"
    [SerializeField] private float bulletLifetime = 2f;
    [SerializeField] private float bulletSpeed = 5f;
    [SerializeField] private float bulletDamage = 1f;

    private PlayerInput input;
    public float fireRate = 1.0f;
    public bool canShoot = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        pm = GetComponent<PlayerMovement>();
        input = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        if(input.FireHeld)
        {
            Fire();
        }
    }

    private void OnEnable()
    {
        PauseMenu.playerShootToggle += ToggleCanShoot;
    }

    void Fire()
    {
        if (canShoot && Time.timeScale != 0f) // Can shoot AND game is not paused
        {
            shootAngle = pm.GetTargetVector();
            GameObject bulletPrefab = Instantiate(bulletGO, firePoint. position,Quaternion.Euler(new Vector3(0, 0, shootAngle - 90)), bulletContainer.transform);
            bulletPrefab.GetComponent<Bullet>().SetParameters(bulletLifetime, bulletSpeed, bulletDamage);
            canShoot = false;
            StartCoroutine("ReloadShot");
            AudioManager.instance.PlayOneShot(FMODEvents.instance.playerShoot, this.transform.position);
        }
    }

    public void ToggleCanShoot()
    {
        canShoot = !canShoot;
    }

    IEnumerator ReloadShot()
    {
        //Wait for x seconds before allowing shot to fire again
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }
}
