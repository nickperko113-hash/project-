using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject bulletPrefab;

    public float fireRate = 300.0f;
    private float shootTimer;

    public Transform firePoint;

    // Update is called once per frame
    void Update()
    {
        if(shootTimer > 0.0f)
        {
            shootTimer -= Time.deltaTime;
        }

        if(Input.GetMouseButtonDown(0) && shootTimer <= 0.0f )
        {
            shootTimer = 60 / fireRate;
            Shoot();
        }
    }



    private void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
