using UnityEngine;

public static class ColliderManager
{
    public static void DisableCollidersByTag(string targetTag)
    {
        GameObject[] allObjects = GameObject.FindGameObjectsWithTag(targetTag);
        foreach (GameObject obj in allObjects)
        {
            obj.GetComponent<Collider2D>().enabled = false;
        }
        Debug.Log($"All colliders with tag '{targetTag}' disabled.");
    }

    public static void EnableCollidersByTag(string targetTag)
    {
        GameObject[] allObjects = GameObject.FindGameObjectsWithTag(targetTag);
        Debug.Log(allObjects.Length);
        foreach (GameObject obj in allObjects)
        {
            obj.GetComponent<Collider2D>().enabled = true;
        }
        Debug.Log($"All colliders with tag '{targetTag}' enabled.");
    }
}
