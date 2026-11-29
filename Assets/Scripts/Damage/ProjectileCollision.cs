
using UnityEngine;
public class ProjectileCollision : MonoBehaviour
{ 
    public GameObject DamageParticles;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ray"))
            return;

        SpawnParticles();

        Debug.Log($"Projectile Hitted {collision.gameObject.name}");
        Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ray"))
            return;

        SpawnParticles();

        Debug.Log($"Projectile Hitted {other.name}");
        Destroy(gameObject);
    }
    private void SpawnParticles()
    {
        GameObject DamageParticle = Instantiate(DamageParticles, transform.position, Quaternion.identity);
        Destroy(DamageParticle, 5f);
    }
}