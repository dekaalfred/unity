using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void NextLevel()
    {
        Time.timeScale = 1f;

        string currentScene = SceneManager.GetActiveScene().name;

        int level = int.Parse(currentScene.Replace("Level", ""));
        string nextScene = "Level" + (level + 1);

        SceneManager.LoadScene(nextScene);
    }
}