using UnityEngine;

public class Target : MonoBehaviour
{
    // Reference to the fire particle system's GameObject
    public GameObject fireEffectGameObject;

    // This method is called when a collision occurs
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Hit detected, enabling fire effect!");

            // Ensure the fire effect GameObject is assigned and enable it
            if (fireEffectGameObject != null)
            {
                fireEffectGameObject.SetActive(true);
            }
            else
            {
                Debug.LogWarning("Fire effect GameObject not assigned!");
            }

            Destroy(collision.gameObject); // Optional: Destroy the projectile after hitting
        }
    }
}
