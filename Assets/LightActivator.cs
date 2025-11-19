using UnityEngine;

public class LightActivator : MonoBehaviour
{
    // Two GameObjects that need to be hit to trigger the change.
    public GameObject targetObject1;
    public GameObject targetObject2;

    // GameObjects whose materials will change after both targets are hit.
    public GameObject gameObject1;
    public GameObject gameObject2;

    // Two GameObjects that will be disabled after both targets are hit.
    public GameObject objectToDisable1;
    public GameObject objectToDisable2;

    // Material that will be assigned to gameObject1 and gameObject2.
    public Material newMaterial;

    // Flags to track if each target has been hit.
    private bool isTarget1Hit = false;
    private bool isTarget2Hit = false;

    void OnTriggerEnter(Collider other)
    {
        // Check if the object that collided is targetObject1
        if (other.gameObject == targetObject1)
        {
            isTarget1Hit = true;
        }
        // Check if the object that collided is targetObject2
        else if (other.gameObject == targetObject2)
        {
            isTarget2Hit = true;
        }

        // If both targets have been hit, change materials and disable objects
        if (isTarget1Hit && isTarget2Hit)
        {
            ApplyMaterialToObjects();
            DisableObjects();
        }
    }

    // Method to assign the new material to gameObject1 and gameObject2
    void ApplyMaterialToObjects()
    {
        gameObject1.GetComponent<Renderer>().material = newMaterial;
        gameObject2.GetComponent<Renderer>().material = newMaterial;
    }

    // Method to disable the specified objects
    void DisableObjects()
    {
        objectToDisable1.SetActive(false);
        objectToDisable2.SetActive(false);
    }
}
