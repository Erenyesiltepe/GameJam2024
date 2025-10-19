using UnityEngine;

[System.Serializable, CreateAssetMenu(fileName = "DoubleJumpCard", menuName = "Cards/DoubleJumpCard")]
public class DoubleJumpCard : Card
{
    public float jumpBoost = 5f; // Example property for JumpCard
    [SerializeField] private Sprite jumpIcon; // Assign the icon via Inspector

    public override Sprite icon => jumpIcon;

    public override void Trigger(GameObject playerObject)
    {
        PlayerMovement playerMovement = playerObject.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.SaveCheckpoint();
            playerMovement.DoubleJump(); // Implement your logic to boost jump
        }
    }
}