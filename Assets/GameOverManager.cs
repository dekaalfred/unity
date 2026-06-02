using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public void Retry()
    {
        playerHealth.LoseHealth();

        Time.timeScale = 1;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    public void Menu()
    {
        PlayerHealth.health = 3; // 🔥 reset nyawa saat balik ke menu
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}