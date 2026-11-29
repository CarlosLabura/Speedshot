using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
[RequireComponent(typeof(HealthSystem))]
public class ShootingSystem : MonoBehaviour
{
    [Header("Shooting Settings")]
    [Min(0.1f)] public float ProjectileSpeed = 15f;
    [Min(0f)] public float ShootingDelay = 0.3f;
    [ShowIf(typeof(HealthSystem), "IsPlayer")] [Min(0)] public int SuperShots = 0;
    
    [Header("Visual Settings")]
    [ShowIf(typeof(HealthSystem), "IsPlayer")] [Min(1f)] public float AnimationTime = 15f;
    [Min(0.1f)] public float DestroyTime = 3f;
    [ShowIf(typeof(HealthSystem), "IsPlayer")] [Min(1f)] public float SuperShotShake = 3f;

    [Header("Sounds Needed")]
    public AudioClip ShotSound;
    [Min(0)] float ShotVolume = 5f;
    [ShowIf(typeof(HealthSystem), "IsPlayer")] public AudioClip SuperShotSound;
    [ShowIf(typeof(HealthSystem), "IsPlayer")] [Min(0)] float SuperShotVolume = 3f;

    [Header("Objects Needed")]
    public GameObject Projectile;
    [ShowIf(typeof(HealthSystem), "IsPlayer")] public GameObject Ray;
    public Transform SpawnPoint;
    [ShowIf(typeof(HealthSystem), "IsPlayer")] public Transform GunModel;
    [ShowIf(typeof(HealthSystem), "IsPlayer")] public Transform FastGunModel;

    [Header("Script Data")]
    [ReadOnly] public float DelayTimer;
    
    // Components Needed
    private HealthSystem HealthSystem;
    private StarterAssets.StarterAssetsInputs StarterAssetsInputs;
    private CinemachineImpulseSource CinemachineImpulseSource;

    private void Awake()
    {
        HealthSystem = GetComponent<HealthSystem>();

        if (HealthSystem.IsPlayer) {
            StarterAssetsInputs = GetComponent<StarterAssets.StarterAssetsInputs>();
            CinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
        }
    }
    public void OnShoot(InputValue value)
    {
        if (StarterAssetsInputs.Locked || StarterAssetsInputs.MovementLocked)
            return;

        Shoot(SuperShots != 0);
    }
    public void Shoot(bool Supershot = false)
    {
        if (DelayTimer > 0)
            return;
        DelayTimer = ShootingDelay;

        if (Supershot)
        {
            SuperShots--;
            GameObject ProjectileObject = Instantiate(Ray, SpawnPoint.position, SpawnPoint.rotation);
            Destroy(ProjectileObject, 2f);
            AudioManager.Instance.PlaySound(SuperShotSound, SuperShotVolume);
            CinemachineImpulseSource.GenerateImpulse(SuperShotShake);
            Debug.Log($"{name} shot Ray from X: {transform.position.x} Y: {transform.position.y} Z: {transform.position.z}");
        } 
        else 
        {
            GameObject ProjectileObject = Instantiate(Projectile, SpawnPoint.position, SpawnPoint.rotation);
            ProjectileObject.GetComponent<Rigidbody>().AddRelativeForce(new Vector3(0,0, ProjectileSpeed), ForceMode.Impulse);

            float Volume = 1;
            if (!HealthSystem.IsPlayer) {
                ProjectileObject.GetComponent<Outline>().OutlineColor = Color.red;
                Volume = 0.3f;
            }
            AudioManager.Instance.PlaySound(ShotSound, Volume*ShotVolume);

            Destroy(ProjectileObject, DestroyTime);
            Debug.Log($"{name} shot Projectile from X: {ProjectileObject.transform.position.x} Y: {ProjectileObject.transform.position.y} Z: {ProjectileObject.transform.position.z}");
        }
    }
    private void Update()
    {
        if (DelayTimer > 0) 
            DelayTimer -= Time.deltaTime;

        if (!HealthSystem.IsPlayer) //Below: Only for the player
            return;

        GunModel.localPosition = Vector3.Lerp(GunModel.localPosition, (SuperShots > 0) ? Vector3.down * 10 : Vector3.zero, Time.deltaTime*AnimationTime);
        FastGunModel.localPosition = Vector3.Lerp(FastGunModel.localPosition, (SuperShots < 1) ? Vector3.up * 10 : Vector3.zero, Time.deltaTime*AnimationTime);
    }
}
