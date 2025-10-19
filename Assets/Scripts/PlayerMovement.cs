using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // References
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private Renderer playerRenderer;
    AudioManager audioManager;

    // Serialized fields for customization
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private float dashSpeed = 5f;
    [SerializeField] private float dashTime = 0.2f;
    private bool isDashing;

    [SerializeField] private float invisibleTime = 2.5f;

    private Vector2 checkpoint;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerRenderer = GetComponent<Renderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        SaveCheckpoint();
    }

    private void Update()
    {
        if (!PauseMenu.isPaused)
        {
            Debug.Log("in player loop");
            if (isDashing)
            {
                return;
            }
            // Get input for horizontal movement
            float horizontalInput = Input.GetAxis("Horizontal");

            // Flip character by changing its rotation
            if (horizontalInput > 0.01f)
                transform.localRotation = Quaternion.Euler(0, 0, 0);    // Facing right
            else if (horizontalInput < -0.01f)
                transform.localRotation = Quaternion.Euler(0, 180, 0);  // Facing left


            // Apply horizontal velocity
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

            // Jump
            if (Input.GetKeyDown(KeyCode.Space) && (isGrounded()))
            {
                body.velocity = new Vector2(body.velocity.x, jumpForce);
                audioManager.PlaySFW(audioManager.Jump);
            }

            anim.SetBool("run", horizontalInput != 0);
            anim.SetBool("grounded", isGrounded());
            anim.SetBool("dashed", isDashing);
        }
    }

    public void DoubleJump()
    {
        // Double Jump
        if ((!isGrounded()))
        {
            audioManager.PlaySFW(audioManager.Jump);
            body.velocity = new Vector2(body.velocity.x, jumpForce);
        }
    }

    public void Dash()
    {
        audioManager.PlaySFW(audioManager.Dash);
        StartCoroutine(dash());
    }

    IEnumerator dash()
    {
        isDashing = true;
        ColliderManager.DisableCollidersByTag("DashPass");
        body.gravityScale = 0f;
        body.velocity = new Vector2(9 * dashSpeed, 0f);
        yield return new WaitForSeconds(dashTime);
        body.gravityScale = 10f;
        ColliderManager.EnableCollidersByTag("DashPass");
        isDashing = false;
    }

    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    public void SaveCheckpoint()
    {
        checkpoint = transform.position;
    }
    public void LoadCheckpoint()
    {
        anim.SetTrigger("revive");
        transform.position = checkpoint;
        body.velocity = new Vector2(0f,0f);
    }

    public void Invisible()
    {
        StartCoroutine(invisible());
    }
    IEnumerator invisible()
    {
        Color greyTransparent = new Color(0.5f, 0.5f, 0.5f, 0.5f); // RGB for grey, alpha 0.5 for transparency
        Color tempColor = playerRenderer.material.color;
        playerRenderer.material.color = greyTransparent;
        ColliderManager.DisableCollidersByTag("InvisiblePass");
        yield return new WaitForSeconds(invisibleTime);
        playerRenderer.material.color = tempColor;
        ColliderManager.EnableCollidersByTag("InvisiblePass");
    }

}