using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
     public GameObject bulletPrefab;
    public float fireRate = 0.25f; // segundos entre tiros
    float nextFire;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    
    void Update()
    {
        if (Time.timeScale == 0f) return; // não atira com o jogo pausado

        if (Input.GetMouseButton(0) && Time.time >= nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }
    }
     void Shoot()
    {
        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouse - transform.position);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Instantiate(bulletPrefab, transform.position,
                    Quaternion.Euler(0, 0, angle));
    }
}



