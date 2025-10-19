using UnityEngine;

[System.Serializable, CreateAssetMenu(fileName = "DashCard", menuName = "Cards/DashCard")]
public class DashCard : Card
{
    public float dashSpeed = 10f; // Example property for DashCard
    [SerializeField] private Sprite dashIcon; // Assign the icon via Inspector

    public override Sprite icon => dashIcon;

    public override void Trigger(GameObject playerObject)
    {
        PlayerMovement playerMovement = playerObject.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.SaveCheckpoint();
            playerMovement.Dash(); // Implement your logic to dash
        }
    }
}