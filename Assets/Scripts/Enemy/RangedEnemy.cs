using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    [Header("Ayarlar")]
    public float speed = 3f;           
    public float attackRange = 6f;     
    public float fireRate = 1.5f;      
    public Transform firePoint;       
    public GameObject bulletPrefab;    

    private Transform player;          // Oyuncunun yeri
    private float nextFireTime = 0f;   // Ateþ zamanlamasý için sayaç

    void Start()
    {
      
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
    }

    void Update()
    {
        
        if (player == null) return;

        // Oyuncuyla aradaki mesafeyi ölç
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Menzil dýþýndaysa oyuncuya doðru yürü
        if (distanceToPlayer > attackRange)
        {
            MoveTowardsPlayer();
        }
        // Menzil içindeyse dur ve ateþ et
        else
        {
            
            FlipTowardsPlayer();

           
            if (Time.time > nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate; 
            }
        }
    }

    void MoveTowardsPlayer()
    {
        
        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

      
        FlipTowardsPlayer();
    }

    void Shoot()
    {
        // Oyuncunun pozisyonu ile namlunun pozisyonu arasýndaki farký bul
        Vector3 direction = player.position - firePoint.position;

        // açýyý hesapla
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        // Mermiyi bu rotasyonla oluþtur. 
  
        Instantiate(bulletPrefab, firePoint.position, rotation);
    }

    void FlipTowardsPlayer()
    {
       
        if (player.position.x > transform.position.x && transform.localScale.x < 0)
        {
            Flip(); 
        }
        else if (player.position.x < transform.position.x && transform.localScale.x > 0)
        {
            Flip(); 
        }
    }

    void Flip()
    {
        Vector3 newScale = transform.localScale;
        newScale.x *= -1;
        transform.localScale = newScale;
    }

 
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}