using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatapultRotateCheck : MonoBehaviour
{
    public GameObject[] catapults = new GameObject[3]; // Array fixed to 3 catapult GameObjects
    public GameObject targetGameObject; // The first GameObject to be enabled/disabled
    public GameObject secondaryGameObject; // The second GameObject to be enabled/disabled

    private void OnTriggerEnter(Collider other)
    {
        // Check if all catapults are rotated
        bool allRotated = true;

        foreach (GameObject catapult in catapults)
        {
            if (catapult != null) // Ensure the catapult GameObject exists
            {
                // Get the Catapult script from the GameObject or its children
                Catapult catapultScript = catapult.GetComponentInChildren<Catapult>();

                // Check if the Catapult script exists
                if (catapultScript != null)
                {
                    if (!catapultScript.rotated)
                    {
                        allRotated = false;
                        break; // If any catapult isn't rotated, break out of the loop
                    }
                }
                else
                {
                    Debug.LogWarning("Catapult script missing in one of the catapults or its children.");
                    allRotated = false;
                    break; // Exit the loop if the script is missing
                }
            }
            else
            {
                Debug.LogWarning("One of the catapults is not assigned in the Inspector.");
                allRotated = false;
                break;
            }
        }

        // If all catapults are rotated, enable both GameObjects, otherwise disable them
        if (allRotated)
        {
            targetGameObject.SetActive(true);  // Enable the first GameObject
            secondaryGameObject.SetActive(false); // Enable the second GameObject
        }
        else
        {
            targetGameObject.SetActive(false);  // Disable the first GameObject
        }
    }
}
