using UnityEngine;

[System.Serializable, CreateAssetMenu(fileName = "InvisibilityCard", menuName = "Cards/InvisibilityCard")]
public class InvisibilityCard : Card
{
    [SerializeField] private Sprite invisibleIcon; // Assign the icon via Inspector

    public override Sprite icon => invisibleIcon;

    public override void Trigger(GameObject playerObject)
    {
        PlayerMovement playerMovement = playerObject.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.SaveCheckpoint();
            playerMovement.Invisible(); // Implement your logic to dash
        }
    }
}