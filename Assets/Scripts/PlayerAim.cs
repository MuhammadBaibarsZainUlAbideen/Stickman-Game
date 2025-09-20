using UnityEngine;
using System.Collections;          // optional
using System.Collections.Generic;

[System.Serializable]
public class Gun
{
    public string name;                   // Optional, just for clarity
    public GameObject gunObject;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public GameObject muzzleFlashPrefab;
    public float muzzleLife = 0.05f;
    public int bulletSpeed = 10;
    public ParticleSystem smokeEffect;
    public Transform gunpoint;
}

public class PlayerAim : MonoBehaviour
{
    public Camera mainCamera;
    public Rigidbody2D armRB; // the arm’s rigidbody
    public float rotateSpeed = 200f; // degrees per second


     [Header("All Guns")]
    public List<Gun> guns = new List<Gun>();
    private int currentGunIndex = 0;


    void Start()
    {
        if (guns.Count > 0 && guns[0].gunObject != null && guns[0].firePoint != null){
           Gun firstGun = guns[0];

           GameObject gun1 = Instantiate(firstGun.gunObject, firstGun.gunpoint.position, firstGun.gunpoint.rotation);
           gun1.transform.SetParent(firstGun.gunpoint); 
           gun1.transform.localPosition = Vector3.zero;
           gun1.transform.localRotation = Quaternion.identity;
        }
    }

    void Update()
    {
        //int current_index = 0;
        AimAtMouse();

        if (Input.GetMouseButtonDown(0)) // 1 = right click, 0 = left click
        {
            if (guns.Count > 0)
            {
                Shoot(guns[currentGunIndex]);
            }

        }
        for (int i = 0; i < guns.Count; i++)
        {
            // Number keys start at Alpha1 for "1"
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                currentGunIndex = i;
                Debug.Log("Switched to: " + guns[currentGunIndex].name);
            }
        }
    }
    

    void AimAtMouse()
    {
        // Get mouse position
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        // Direction vector
        Vector3 direction = mousePos - transform.position;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Smooth rotation
        float newAngle = Mathf.MoveTowardsAngle(armRB.rotation, targetAngle, rotateSpeed * Time.deltaTime);

        // Apply to Rigidbody2D (works with hinge joints)
        armRB.MoveRotation(newAngle);
    }

    void Shoot(Gun gun){
        if (gun == null || gun.bulletPrefab == null || gun.firePoint == null) return;

        GameObject bullet = Instantiate(gun.bulletPrefab, gun.firePoint.position, gun.firePoint.rotation * Quaternion.Euler(0, 0, -90f));
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(gun.firePoint.right * gun.bulletSpeed, ForceMode2D.Impulse);
        }
    // Spawn muzzle flash
        if (gun.muzzleFlashPrefab != null){
           GameObject flash = Instantiate(gun.muzzleFlashPrefab, gun.firePoint.position, gun.firePoint.rotation);
           Destroy(flash, gun.muzzleLife); 
        }

    // Play smoke
       if (gun.smokeEffect != null){
           gun.smokeEffect.Emit(1); // emit 1 particle per shot
       }

    Destroy(bullet, 5f);
    }

}
