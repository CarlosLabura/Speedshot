using System;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;
public class HealthSystem : MonoBehaviour
{
    // Inspector Variables
    [Header("Health Configs")]
    public bool IsPlayer = false;
    [Min(0)] public int MaxHealth = 100;
    [ShowIf("IsPlayer")] [Min(0)] public int EnemyDamage = 10;
    [ShowIf("IsPlayer")] [Min(0)] public int ProjectileDamage = 20;
    [ShowIf("IsPlayer")] [Min(0)] public int RayDamage = 100;

    [Header("Visual Configs")]
    [ShowIf("IsPlayer")] [Min(1)] public float DamageShake = 1f;
    [ShowIf("IsPlayer", true)] [Min(0.1f)] public float EnemyDestroyTime = 3f;

    [Header("Objects Needed")]
    public Image HealthBar;
    public Image DamageBar;
    [ShowIf("IsPlayer", true)] public Transform EnemyHealthCanvas;

    [Header("Particles Needed")]
    [ShowIf("IsPlayer", true)] public GameObject DieParticles;
    [ShowIf("IsPlayer", true)] public GameObject DamageParticles;

    [Header("Script Data")]
    [ReadOnly] public int Health = 0;

    // Internal Variables
    [HideInInspector] public bool IsDead = false;
    public Action OnEnemyDeath;     // Runs only if IsPlayer = false
    public Action OnPlayerDeath;    // Runs only if IsPlayer = true
    public static Action OnAnyEnemyDeath; //Runs everytime some enemy die
    //https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/style-rules/ide1005

    // Needed Components 
    private StarterAssets.StarterAssetsInputs StarterAssetsInputs;
    private CinemachineImpulseSource CinemachineImpulseSource;

    private void Awake()
    {
        if (IsPlayer) {
            StarterAssetsInputs = GetComponent<StarterAssets.StarterAssetsInputs>();
            CinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
        }
    }
    public void Damage(int amount)
    {
        Health -= amount;
        Debug.Log($"{name}: Damaged by: {amount}");

        if (IsPlayer)
            CinemachineImpulseSource.GenerateImpulse(DamageShake);
        else {
            GameObject DamageParticle = Instantiate(DamageParticles, transform.position, Quaternion.identity);
            Destroy(DamageParticle, 5f);
        }

        if (Health <= 0 && !IsDead) {
            IsDead = true;
            if (IsPlayer) {
                OnPlayerDeath?.Invoke();
                StarterAssetsInputs.Locked = true;
                // Locked / Not destoyed to keep the scripts running
            } else {
                GameObject DeadParticle = Instantiate(DieParticles, transform.position, Quaternion.identity);
                Destroy(DeadParticle, 5f);
                OnEnemyDeath?.Invoke();
                OnAnyEnemyDeath?.Invoke();
                Destroy(gameObject, EnemyDestroyTime);
            }
            Debug.Log($"{name} died at Position: X: {transform.position.x} Y: {transform.position.y} Z: {transform.position.z}");
        }
    }
    private void Start()
    {
        Health = MaxHealth;
    }
    private void Update()
    {
        DamageBar.fillAmount = Mathf.Lerp(DamageBar.fillAmount, (float) Health/MaxHealth, Time.deltaTime*2.5f);
        HealthBar.fillAmount = Mathf.Lerp(HealthBar.fillAmount, (float) Health/MaxHealth, Time.deltaTime*5);

        if (!IsPlayer)
            EnemyHealthCanvas.rotation = Camera.main.transform.rotation;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
            Damage(ProjectileDamage);
    }
    void OnCollisionStay(Collision collision)
    {
        if (IsPlayer && collision.gameObject.CompareTag("Enemy"))
            Damage(EnemyDamage);
    }
    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer && other.CompareTag("Ray") && other.GetComponentInChildren<RayColor>().GetAlpha() > 0.5) {
            Debug.Log($"{name} damaged by Ray at X: {transform.position.x} Y: {transform.position.y} Z: {transform.position.z}");
            Damage(RayDamage);
        }
    }
}
