using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    // Animasyonun kaç saniye sürüyorsa ona yakýn bir süre ver (örn: 0.5f)
    public float delay = 0.5f;

    void Start()
    {
        // Doðduðu an geri sayýmý baþlatýr ve kendini yok eder
        Destroy(gameObject, delay);
    }
}