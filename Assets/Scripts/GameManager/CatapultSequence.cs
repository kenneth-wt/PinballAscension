using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CatapultSequence : MonoBehaviour
{
    public GameObject[] catapults;
    public GameObject[] projectiles;
    public GameObject rampExit;
    public new GameObject camera;

    public int currentNum;
    public int target_count = 0;

    public void InitiateCatapultSequence()
    {
        foreach (GameObject catapult in catapults)
        {
            if (catapult != null && catapult.GetComponent<Catapult>().rotated)
            {
                camera.GetComponent<CameraFollow>().CatapultFollow();
                break;
            }
        }

        EnableNextCatapult();
    }

    public void EnableNextCatapult()
    {
        if (currentNum >= catapults.Length)
        {
            InitiateReset();
            return;
        }

        // Check if the current catapult exists and is valid
        if (catapults[currentNum] == null)
        {
            Debug.LogWarning("Current catapult is missing.");
            return;
        }

        Catapult catapultScript = catapults[currentNum].GetComponent<Catapult>();

        // If the current catapult has not rotated, reset
        if (!catapultScript.rotated)
        {
            InitiateReset();
            return;
        }

        // Disable the previous projectile and plunger if any
        if (currentNum > 0 && projectiles[currentNum - 1] != null)
        {
            projectiles[currentNum - 1].SetActive(false);
            if (catapults[currentNum - 1] != null)
            {
                catapults[currentNum - 1].GetComponentInParent<Plunger>().enabled = false;
            }
        }

        // Enable the plunger and set the current catapult as ready
        if (catapults[currentNum] != null)
        {
            catapults[currentNum].GetComponentInParent<Plunger>().enabled = true;
        }
        catapultScript.ready = true;
        currentNum++;
    }

    private void InitiateReset()
    {
        currentNum = 0;

        // Reset all projectiles
        foreach (GameObject projectile in projectiles)
        {
            if (projectile != null)
            {
                projectile.GetComponent<Projectile>().Reset();
            }
        }

        // Disable all plungers
        foreach (GameObject catapult in catapults)
        {
            if (catapult != null)
            {
                catapult.GetComponentInParent<Plunger>().enabled = false;
            }
        }

        StartCoroutine(WaitToReset());
    }

    IEnumerator WaitToReset()
    {
        yield return new WaitForSeconds(2f);

        camera.GetComponent<CameraFollow>().ResetCamera();

        yield return new WaitForSeconds(2f);

        if (rampExit != null)
        {
            rampExit.GetComponent<RampExit>().ExitRamp();
        }
    }

    public void RegisterHit()
    {
        target_count++;
        Debug.Log("Hit! Target count: " + target_count);

        if (target_count == 3)
        {
            Debug.Log("Change sequence");

            StartCoroutine(ChangeSceneAfterDelay(5f)); // Wait 5 seconds before changing scene
        }

        EnableNextCatapult();
    }

    IEnumerator ChangeSceneAfterDelay(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        SceneManager.LoadScene(3);
    }
}
