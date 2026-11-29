using System;
using UnityEngine;
public enum ItemType {SpeedCan, SuperShot, TurboMag, LightCharge}
public class ItemsBehaviour : MonoBehaviour
{
    [Header("Item Data")]
    public ItemType Type = ItemType.SpeedCan;
    [Min(0)] public int Amount = 1;
    [Min(0f)] public float Duration = 3f;

    [Header("Item Animation")]
    [Min(0.0001f)] public float AnimationSpeed = 0.0015f;

    [Header("Objects Needed")]
    public GameObject Player;
    public OneShotSound PowerUpSound;

    // Internal Variables
    public static Action OnPlayerTake;
    private float AnimationTime;

    private void ItemBehaviour(ItemType Item)
    {
        switch (Item)
        {
            case ItemType.SpeedCan:
                Player.GetComponent<StarterAssets.FirstPersonController>().CanCollected(Duration);
                break;
            case ItemType.SuperShot:
                Player.GetComponent<ShootingSystem>().SuperShots += Amount;
                break;
            default:
                break;
        }
    }
    private void GetItem()
    {
        ItemBehaviour(Type);
        OnPlayerTake?.Invoke();
        AudioManager.Instance.PlaySound(PowerUpSound);
        Debug.Log($"Player colleted {Type} at X: {transform.position.x} Y: {transform.position.y} Z: {transform.position.z}");
        Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Projectile"))
            GetItem();
    }
    private void Update()
    {
        AnimationTime += Time.deltaTime;

        Vector3 ObjectPosition = transform.position;
        Vector3 ObjectRotation = transform.rotation.eulerAngles;

        transform.SetPositionAndRotation(
            new Vector3(
                ObjectPosition.x,
                ObjectPosition.y + Mathf.Sin(AnimationTime)*AnimationSpeed,
                ObjectPosition.z
            ),
            Quaternion.Euler(ObjectRotation.x, ObjectRotation.y + AnimationSpeed*100, ObjectRotation.z)
        );
    }
}
