using UnityEngine;

public class Bumper : MonoBehaviour
{
    public float force = 1000f;
    public int scoreValue = 100; // Points to add when the ball hits the bumper

    void OnCollisionEnter(Collision collision)
    {
        // Check if the object hitting the bumper is the ball
        if (collision.gameObject.CompareTag("Ball"))
        {
            // Apply an explosion force to the ball
            Rigidbody otherRB = collision.rigidbody;
            otherRB.AddExplosionForce(force, collision.contacts[0].point, 5);

            // Add score using the ScoreManager
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddScore(scoreValue); // Add the score value when the ball hits
            }
        }
    }
}
