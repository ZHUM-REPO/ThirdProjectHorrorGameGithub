using System;
using Unity.VisualScripting;
using UnityEngine;

public class Shooting : MonoBehaviour
{


    public Transform bulletSpawnPoint;
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public float despawnTime;
    public DateTime startTime = DateTime.Now;
    void Start()
    {

    }

    void Update()
    {


        if (Input.GetKey(KeyCode.Mouse0))
        {
            GameObject bulletInstance = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
            bulletInstance.GetComponent<Rigidbody>().linearVelocity = bulletSpawnPoint.forward * bulletSpeed * Time.deltaTime;

            Destroy(bulletInstance, 5f);

        }

        if (bulletPrefab.GetComponent<Rigidbody>() != null)
        {

        }

    }
}