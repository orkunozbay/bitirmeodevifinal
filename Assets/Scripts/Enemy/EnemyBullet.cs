using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 7f;
    public float lifeTime = 3f;

    void Start()
    {
        
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        
        if (hitInfo.CompareTag("Enemy")) return;

        
        if (hitInfo.CompareTag("Player"))
        {
         
        
            Destroy(gameObject);
        }
        
        else if (hitInfo.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}