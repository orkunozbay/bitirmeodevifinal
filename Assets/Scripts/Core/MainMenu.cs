using UnityEngine;
using UnityEngine.SceneManagement; // Sahne geçiþleri için 

public class MainMenu : MonoBehaviour
{
    
    public void OyunuBaslat()
    {
       
        SceneManager.LoadScene(1);
    }

 
    public void OyunuKapat()
    {
       
        Application.Quit();
    }
}