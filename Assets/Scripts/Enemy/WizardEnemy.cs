using UnityEngine;
using System.Collections;

public class WizardEnemy : MonoBehaviour
{
    [Header("Saldýrý Ayarlarý")]
    public float attackCooldown = 2f;

   
    public Vector2 boxSize = new Vector2(10f, 1.5f);

    [Header("Referanslar")]
    public Transform firePoint;
    public GameObject fireballPrefab;
    public LayerMask playerLayer; 

    [Header("Durum")]
    public float health = 50f;
    private bool isDead = false;
    private float cooldownTimer = 0f;

    private Transform player;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (isDead || player == null) return;

        cooldownTimer += Time.deltaTime;

       
        Collider2D hit = Physics2D.OverlapBox(transform.position, boxSize, 0, playerLayer);

   
        if (hit != null)
        {
          
            FlipTowardsPlayer();

         
            if (cooldownTimer >= attackCooldown)
            {
                anim.SetTrigger("attack");
                cooldownTimer = 0;
            }
        }
    }

    public void Shoot()
    {
        if (isDead) return;

        GameObject ball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);

        if (transform.localScale.x < 0)
        {
            ball.transform.Rotate(0, 180, 0);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        health -= amount;
        anim.SetTrigger("hurt");

        if (health <= 0) Die();
    }

    void Die()
    {
        isDead = true;
        anim.SetTrigger("die");
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(DeactivateAfterDeath());
    }

    IEnumerator DeactivateAfterDeath()
    {
        yield return new WaitForSeconds(1.5f);
        gameObject.SetActive(false);
    }

    void FlipTowardsPlayer()
    {
       
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

 
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        
        Gizmos.DrawWireCube(transform.position, boxSize);
    }
}