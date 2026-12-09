using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    public GameObject LevelCompletedPanel;
    private bool levelCompleted = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ( levelCompleted)
        {
            return;
        }

        if (collision.GetComponent<MushroomBuddyMovement>() != null)
        {
            levelCompleted = true;
            Debug.Log("Level Completed!");

            if (SceneManager.GetActiveScene().name == "Level01")
            {
                PlayerPrefs.SetInt("UnlockedLevel", 2);
                PlayerPrefs.Save();
            }

            if (LevelCompletedPanel != null)
            {
                LevelCompletedPanel.SetActive(true);
            }
        }
    }

    public void ContinueToNextLevel()
    {
        if (levelCompleted && SceneManager.GetActiveScene().name == "Level01")
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Level02");
        }
    }
}
