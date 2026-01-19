using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform posA, posB; 
    public float speed = 3f;
    Vector3 targetPos;

   
    private GameObject player;
    private Vector3 lastPlatformPos;

    void Start()
    {
        posA.parent = null;
        posB.parent = null;
        targetPos = posB.position;
        lastPlatformPos = transform.position;
   

        // Hata kontrolü 
        if (posA == null || posB == null)
        {
            
            this.enabled = false;
        }
    }

    void Update()
    {
        // Platform Hareketi 
        if (Vector2.Distance(transform.position, posA.position) < 0.1f) targetPos = posB.position;


        if (Vector2.Distance(transform.position, posB.position) < 0.1f) targetPos = posA.position;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
    }

    // LateUpdate: Her þey hareket ettikten SONRA çalýþýr
    void LateUpdate()
    {
        // Oyuncuyu Taþýma 
        if (player != null)
        {
            // Platform bu karede ne kadar yer deðiþtirdi
            Vector3 moveAmount = transform.position - lastPlatformPos;

            // Oyuncuyu da o kadar it
            player.transform.position += moveAmount;
        }

        // Þimdiki pozisyonu kaydet 
        lastPlatformPos = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.gameObject; // Player child oldu
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = null; 
        }
    }

   
    private void OnDrawGizmos()
    {
        if (posA != null && posB != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(posA.position, posB.position);
        }
    }
}