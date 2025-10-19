using UnityEngine;

public abstract class Card : ScriptableObject
{
    public abstract Sprite icon { get; }
    public abstract void Trigger(GameObject playerObject);
}

// Add more card types as needed
