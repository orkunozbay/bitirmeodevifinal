using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    // Çarpýþma algýlama
    private void OnTriggerEnter2D(Collider2D collision) // Oyunun 3D ise "OnTriggerEnter(Collider other)" yap
    {
        // Çarpan þeyin etiketi "Player" ise
        if (collision.CompareTag("Player"))
        {
            // Sahnedeki UIManager'ý bul ve kazanma fonksiyonunu çalýþtýr
            UIManager uiManager = FindObjectOfType<UIManager>();

            if (uiManager != null)
            {
                uiManager.WinGame();
            }
        }
    }
}