
using UnityEngine;

public class SimplePickup : MonoBehaviour
{
    public enum PickupType
    {
        Health,
        //JumpBoost,
        Score,
        RangedAttack,
    }

    [SerializeField] private PickupType type;
    [SerializeField] private int scoreAmount;
    [SerializeField] private int healthAmount = 20;
    [SerializeField] private AudioClip pickupSound;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            collected = true;

            PlayerController controller = collision.GetComponent<PlayerController>();
            PickupAudio pickupAudio = collision.GetComponent<PickupAudio>();

            switch (type)
            {
                case PickupType.Health:
                    GameManager.Instance.health += healthAmount;
                    break;

                case PickupType.Score:
                    GameManager.Instance.score += scoreAmount;
                    break;

                case PickupType.RangedAttack:
                    controller.RangedAttack();
                    break;
            }

            if (pickupAudio != null)
                pickupAudio.PlayPickupSound(pickupSound);

            Destroy(gameObject);
        }
    }
}
