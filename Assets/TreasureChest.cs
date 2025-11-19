using UnityEngine;
using UnityEngine.SceneManagement; // Make sure to include this namespace to manage scenes

public class TreasureChest : MonoBehaviour
{
    // Static counter to keep track of how many chests have been hit
    private static int hitCount = 0;

    // Total number of chests in the game
    public static int totalChests = 3;

    // Flag to ensure each chest can only be hit once
    private bool isHit = false;

    void OnCollisionEnter(Collision collision)
    {
        // Check if the chest has already been hit
        if (!isHit)
        {
            // Mark the chest as hit
            isHit = true;

            // Increment the hit counter
            hitCount++;

            // Print debugging information
            Debug.Log("Treasure chest hit! Current hit count: " + hitCount);

            // Disable the script to prevent further interaction
            Destroy(this);

            // Check if all chests have been hit
            if (hitCount == totalChests)
            {
                // Print debug message indicating all chests are hit
                Debug.Log("All treasure chests hit! Loading Main Menu...");

                // Load the Main Menu scene when all chests are hit
                SceneManager.LoadScene("Main Menu");
            }
        }
    }
}
