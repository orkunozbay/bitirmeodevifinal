using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Game Over")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private AudioClip gameOverSound;

    [Header("You Win")] 
    [SerializeField] private GameObject winScreen; 
    [SerializeField] private AudioClip winSound;   

    [Header("Pause")]
    [SerializeField] private GameObject pauseScreen;

    private void Awake()
    {
        gameOverScreen.SetActive(false);
        pauseScreen.SetActive(false);
        
        if (winScreen != null)
            winScreen.SetActive(false);
    }

    private void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.Escape))
        {
         
            if (!gameOverScreen.activeInHierarchy && (winScreen == null || !winScreen.activeInHierarchy))
            {
                PauseGame(!pauseScreen.activeInHierarchy);
            }
        }
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true);
        SoundManager.instance.PlaySound(gameOverSound);
    }

    
    public void WinGame()
    {
        
        if (gameOverScreen.activeInHierarchy || (winScreen != null && winScreen.activeInHierarchy))
            return;

        if (winScreen != null)
            winScreen.SetActive(true); 

        if (winSound != null)
            SoundManager.instance.PlaySound(winSound); 

        Time.timeScale = 0; 
    }

    public void Restart()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void PauseGame(bool status)
    {
        pauseScreen.SetActive(status);

        if (status)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }

    public void SoundVolume()
    {
        SoundManager.instance.ChangeSoundVolume(0.2f);
    }
    public void MusicVolume()
    {
        SoundManager.instance.ChangeMusicVolume(0.2f);
    }
}