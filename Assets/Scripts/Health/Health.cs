using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth = 100f;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    [Header("iFrames")] //invincibility frames
    [SerializeField] private float iFramesDuration = 0.5f; //toplam dokunulmazlýk süresi
    [SerializeField] private int numberOfFlashes = 3; //yanýp sönme sayýsý
    private SpriteRenderer spriteRend; //sprite düzenleme için - kýrmýzý
    private bool invulnerable; //o sýrada invulnerable

    [Header("Sounds")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hurtSound;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(float damage)
    {
        if (invulnerable || dead) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            // Hasar aldý ama ölmedi
            anim.SetTrigger("hurt");
            StartCoroutine(Invulnerability());
            SoundManager.instance.PlaySound(hurtSound);
        }
        else
        {
            // --- ÖLÜM KISMI ---
            if (!dead)
            {
                dead = true;

                // 1. Hareket Scriptini KAPAT (ÇÖZÜM BU)
                // Böylece "Update" çalýþýp animasyonlarý bozamaz.
                if (GetComponent<PlayerMovement>() != null)
                    GetComponent<PlayerMovement>().enabled = false;

                // 2. Havada öldüyse de fiziði durdurma, yere düþsün
                // Ama kontrol bizde olsun diye grounded'ý true yapabiliriz animasyon için
                // VEYA Animator'da Die geçiþinden "Grounded" þartýný kaldýrman lazým.
                anim.SetBool("grounded", true);
                anim.SetTrigger("die");

                SoundManager.instance.PlaySound(deathSound);
            }
        }
    }

    public void AddHealth(float value) //pickuplar için
    {
        currentHealth = Mathf.Clamp(currentHealth + value, 0, startingHealth);
    }

    private IEnumerator Invulnerability() 
    {
        invulnerable = true;

        // hasar almaz olduðu sürece player ile enemy layer çarpýþamaz
        Physics2D.IgnoreLayerCollision(10, 11, true);

        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
        }

        Physics2D.IgnoreLayerCollision(10, 11, false);
        invulnerable = false;
    }

    // ölen düþmaný sahneden kaldýrmak için 
    // Yeni Hali
    private void Deactivate()
    {
        // Eðer bu bir OYUNCU ise yok etme, sadece kapat (Respawn olacak çünkü)
        if (gameObject.CompareTag("Player"))
        {
            gameObject.SetActive(false);
        }
        // Eðer DÜÞMAN ise yok et (Geri gelmesin)
        else
        {
            Destroy(gameObject);
        }
    }

    // respawn
    // respawn
    public void Respawn()
    {
        dead = false;
        AddHealth(startingHealth);

        // Animasyonlarý sýfýrla
        anim.ResetTrigger("die");
        anim.Play("Idle");

        // --- ÝÞTE EKSÝK OLAN PARÇA BU ---
        // Ölürken kapattýðýmýz hareket scriptini tekrar AÇIYORUZ.
        if (GetComponent<PlayerMovement>() != null)
            GetComponent<PlayerMovement>().enabled = true;

        // Eðer collider'ý kapattýysan onu da açman gerekebilir
        GetComponent<Collider2D>().enabled = true;

        // Eðer yerçekimini kapattýysan veya Rigidbody ayarlarýyla oynadýysan onlarý da resetle
        // GetComponent<Rigidbody2D>().velocity = Vector2.zero;
    }
}
