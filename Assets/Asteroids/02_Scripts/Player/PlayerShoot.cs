using System.Collections;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    PlayerMovement pm;
    float shootAngle;
    [SerializeField] private Transform firePoint;

    [SerializeField] private GameObject bullet;
    public float fireRate = 1.0f;
    bool canShoot = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pm = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0) && canShoot)
        {
            //Fires bullet from player at mouse position
            Fire();
        }
    }

    void Fire()
    {
        shootAngle = pm.GetTargetVector();
        Instantiate(bullet, firePoint.position, Quaternion.Euler(new Vector3(0, 0, shootAngle - 90)));
        canShoot = false;
        StartCoroutine("ReloadShot");
    }

    IEnumerator ReloadShot()
    {
        //Wait for x seconds before allowing shot to fire again
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }
}
