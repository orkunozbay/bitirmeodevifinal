using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float ziplatmaGucu = 15f;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>(); 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           
            if (anim != null) 
            {
                anim.SetTrigger("Jump"); 
            }

            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = new Vector2(rb.velocity.x, 0);
                rb.AddForce(Vector2.up * ziplatmaGucu, ForceMode2D.Impulse);
            }
        }
    }
}