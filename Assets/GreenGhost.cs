using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenGhost : MonoBehaviour
{
    // Public list of GameObjects to assign multiple targets to destroy or deactivate
    public List<GameObject> targetObjectsToDeactivate;
    
    // Public list of GameObjects to assign multiple targets to activate
    public List<GameObject> targetObjectsToActivate;

    // OnTriggerEnter is called when another Collider enters the trigger
    private void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object is the ball (assuming the ball has the "Ball" tag)
        if (other.CompareTag("Ball"))
        {
            // Loop through the list of targetObjectsToDeactivate and deactivate them
            foreach (GameObject target in targetObjectsToDeactivate)
            {
                if (target != null)
                {
                    // Deactivate the target object
                    target.SetActive(false);
                    Debug.Log(target.name + " has been deactivated!");
                }
            }

            // Loop through the list of targetObjectsToActivate and activate them
            foreach (GameObject target in targetObjectsToActivate)
            {
                if (target != null)
                {
                    // Activate the target object
                    target.SetActive(true);
                    Debug.Log(target.name + " has been activated!");
                }
            }

            // Optionally, deactivate or destroy the GreenGhost itself after collision
            // gameObject.SetActive(false); // Deactivate the GreenGhost
            // Destroy(gameObject); // Destroy the GreenGhost object
        }
    }
}



