using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    // New material that will be applied when the pressure plate is triggered
    public Material newMaterial;

    // Static hit count that is shared across all instances of PressurePlate
    private static int hitCount = 0;

    // Two GameObjects to disable when the hit count reaches 2
    public GameObject objectToDisable1;
    public GameObject objectToDisable2;

    void OnTriggerEnter(Collider other)
    {
        // Increment the global hit counter
        hitCount++;

        // Print the current global hit count to the console
        Debug.Log("Global hit count: " + hitCount);

        // Change the material of the object this script is attached to
        GetComponent<Renderer>().material = newMaterial;

        // Disable the BoxCollider on this GameObject (instead of destroying it)
        BoxCollider boxCollider = GetComponent<BoxCollider>();
        if (boxCollider != null)
        {
            boxCollider.enabled = false;
        }

        // Check if hit count has reached 2 and disable the specified objects
        if (hitCount == 2)
        {
            if (objectToDisable1 != null)
            {
                objectToDisable1.SetActive(false);
            }
            if (objectToDisable2 != null)
            {
                objectToDisable2.SetActive(false);
            }
        }
    }
}
