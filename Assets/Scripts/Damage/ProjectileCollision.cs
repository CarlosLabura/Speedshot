
using UnityEngine;
public class ProjectileCollision : MonoBehaviour
{ 
    public GameObject DamageParticles;
    public OneShotSound HitSound;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ray"))
            return;

        SpawnParticles();
        AudioManager.Instance.PlaySound(HitSound.Audio, HitSound.Volume);

        Debug.Log($"Projectile Hitted {collision.gameObject.name}");
        Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ray"))
            return;

        SpawnParticles();
        AudioManager.Instance.PlaySound(HitSound.Audio, HitSound.Volume);

        Debug.Log($"Projectile Hitted {other.name}");
        Destroy(gameObject);
    }
    private void SpawnParticles()
    {
        GameObject DamageParticle = Instantiate(DamageParticles, transform.position, Quaternion.identity);
        Destroy(DamageParticle, 5f);
    }
}