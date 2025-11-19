using UnityEngine;

public class RegisterTargetHit : MonoBehaviour
{
    public bool hit = false;
    public GameObject gameManager;
    public new Light light;

    // Points to add for this target
    public int scoreValue = 200;  // Set a default value, adjustable in the Inspector

    void Start()
    {
        if (hit)
        {
            light.color = Color.blue;
        }
    }

    // Tombstone (Collision-based hit)
    void OnCollisionEnter()
    {
        if (!hit)
        {
            // Unlock crypt using the CryptUnlock script
            CryptUnlock cryptUnlockScript = gameManager.GetComponent<CryptUnlock>();
            cryptUnlockScript.Unlock();

            // Change the light color to indicate the hit
            light.color = Color.blue;

            // Mark the target as hit
            hit = true;

            // Add score using the ScoreManager
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddScore(scoreValue);  // Add the score for the tombstone hit
            }
        }
    }

    // Rollover (Trigger-based hit)
    void OnTriggerEnter()
    {
        if (!hit)
        {
            // Mark the target as hit and change light color
            hit = true;
            light.color = Color.blue;

            // Enable the catapult using the CatapultEnable script
            gameManager.GetComponent<CatapultEnable>().Enable();

            // Add score using the ScoreManager
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddScore(scoreValue);  // Add the score for the rollover hit
            }
        }
    } 
}
