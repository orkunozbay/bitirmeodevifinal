using UnityEngine;

public class wizardfireball : MonoBehaviour
{
    [Header("Mermi Ayarlarý")]
    public float speed = 10f;
    public float damage = 20f;
    public float lifetime = 4f;

    [Header("Efektler")]
    public GameObject explosionPrefab; 

    void Update()
    {
     
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        
        lifetime -= Time.deltaTime;
        if (lifetime <= 0)
        {
            Explode();
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        
        if (hitInfo.CompareTag("Enemy")) return;

        
        if (hitInfo.CompareTag("Player"))
        {
            Health playerHealth = hitInfo.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Explode();
        }

       
        else if (!hitInfo.isTrigger)
        {
            Explode();
        }
    }

    void Explode()
    {
        
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
       
        Destroy(gameObject);
    }
}