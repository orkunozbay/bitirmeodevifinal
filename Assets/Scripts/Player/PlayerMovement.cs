using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Parameters")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;

    [Header("Dash Settings")]
    [SerializeField] private float dashPower = 24f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Effects")]
    [SerializeField] private GameObject dustEffect; // Toz Prefabı
    [SerializeField] private Transform feetPos;     // Ayak Pozisyonu

    [Header("Layers")]
    [SerializeField] private LayerMask groundLayer;

    [Header("Sounds")]
    [SerializeField] private AudioClip jumpSound;

    // Referanslar
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float horizontalInput;

    // Dash Durumları
    private bool canDash = true;
    private bool isDashing;
    private float dashDirection;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        // DASH MODU
        if (isDashing)
        {
            body.velocity = new Vector2(dashDirection * dashPower, 0f);
            anim.SetBool("grounded", true);
            anim.SetBool("run", false);
            return;
        }

        // INPUTLAR
        if (Input.GetMouseButtonDown(1) && canDash)
        {
            StartCoroutine(Dash());
        }

        horizontalInput = Input.GetAxis("Horizontal");

        // HAREKET
        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

        // KARAKTER DÖNME (FLIP)
        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        // ANIMATOR
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", isGrounded());

        if (Input.GetKeyDown(KeyCode.Space))
            Jump();
    }

    private void Jump()
    {
        if (isGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, jumpPower);
        }
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        float originalGravity = body.gravityScale;
        body.gravityScale = 0f;
        dashDirection = transform.localScale.x;

        // 1. Animasyonu Oynat
        anim.SetTrigger("dash");

        // 2. Toz Efektini Çıkart (YÖN DÜZELTMELİ)
        if (dustEffect != null)
        {
            Vector3 spawnPos = (feetPos != null) ? feetPos.position : transform.position;

            // Tozu yarat ve yakala
            GameObject dustObj = Instantiate(dustEffect, spawnPos, Quaternion.identity);

            // Eğer karakter SOLA bakıyorsa tozu da çevir
            if (transform.localScale.x < 0)
            {
                Vector3 dustScale = dustObj.transform.localScale;
                dustScale.x *= -1; // X'i tersine çevir
                dustObj.transform.localScale = dustScale;
            }
        }

        yield return new WaitForSeconds(dashTime);

        body.gravityScale = originalGravity;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    public bool canAttack()
    {
        return Mathf.Abs(horizontalInput) < 0.01f && !isDashing;
    }
}