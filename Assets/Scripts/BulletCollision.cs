using UnityEngine;

public class BulletCollision : MonoBehaviour
{

    public GameObject bulletPrefab;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))

        {
            Destroy(collision.gameObject);
        }
    }
}
