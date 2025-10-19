using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CardManager : MonoBehaviour
{
    [SerializeField] private List<Card> cards; // Assign in Inspector
    [SerializeField] private List<Image> cardPlaceholders; // Assign card placeholders in Inspector

    private GameObject player; // Reference to the player object
    private Card lastCard;

    private void Start()
    {
        //find player
        player = GameObject.FindWithTag("Player");
        // Assign each card's icon to a placeholder image
        for (int i = 0; i < cards.Count && i < cardPlaceholders.Count; i++)
        {
            cardPlaceholders[i].sprite = cards[i].icon;
        }
    }
    private void Update()
    {
        // Array of keys corresponding to card indices
        KeyCode[] keys = { KeyCode.J, KeyCode.K, KeyCode.L };
        int upto = keys.Length;
        if (upto > cards.Count) upto = cards.Count;

        // Iterate through the keys and trigger the corresponding card action if pressed
        for (int i = 0; i < upto; i++)
        {
            if (Input.GetKeyDown(keys[i]) && cards[i] != null)
            {
                lastCard = cards[i];
                cards[i].Trigger(player);
                cardPlaceholders[i].sprite = null;
                cards[i] = null;
            }
        }
    }

    public void ReturnCheckPoint()
    {
        if (lastCard != null) {
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i] == null)
                {
                    cards[i] = lastCard;
                    cardPlaceholders[i].sprite = cards[i].icon;
                    break;
                }
            }
        }
    }
}
