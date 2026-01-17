using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 _moveDirection;
    private float groundCheckDistance = 1.1f;

    [Header("References")]
    public Rigidbody rb;
    public InputActionReference move;
    public InputActionReference jump;

    [Header("Score")]
    public int score;
    public TextMeshProUGUI scoreText;
    
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float constantSpeed = 20f;
    public float jumpForce = 5f;

    [Header("Audio")]
    public AudioClip scoreAudioClip;
    public AudioClip jumpAudioClip;
    public AudioClip dieAudioClip;
    public AudioClip missAudioClip;
    public AudioClip backgroundMusicAudioClip;


    

    // Start is called just once (before the first execution of Update), after the MonoBehaviour is created
    void Start()
    {
            AudioManager.instance.PlaySFX(backgroundMusicAudioClip);
    }

    // Update is called once per frame
    void Update()
    {
        _moveDirection = move.action.ReadValue<Vector2>();
        constantSpeed += Time.deltaTime * 1.5f;
    }

    // For movement - FixedUpdate is called at a fixed interval and is independent of frame rate
    private void FixedUpdate()
    {
        // Player's local axes
        Vector3 playerForward = transform.forward;
        playerForward.y = 0; // flatten to XZ plane
        playerForward.Normalize();

        Vector3 playerRight = transform.right;
        playerRight.y = 0;
        playerRight.Normalize();

        // Map input to movement
        float horizontal = _moveDirection.y; // A/D
        float vertical = _moveDirection.x; // W/S

        Vector3 move = playerForward * horizontal + playerRight * vertical;
        Vector3 autoForward = playerForward * constantSpeed;

        // Apply movement while keeping Y velocity
        rb.linearVelocity = new Vector3(move.x * moveSpeed + autoForward.x, rb.linearVelocity.y, move.z * moveSpeed + autoForward.z);
    }

    // For incrementing score when passing obstacles
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Obstacle")
        {
            AudioManager.instance.PlaySFX(scoreAudioClip);
            score ++;
            scoreText.text = score.ToString();
            Destroy(other.gameObject, 2f);
        }
        else if(other.gameObject.tag == "Bullet")
        {
            AudioManager.instance.PlaySFX(missAudioClip);
            Destroy(other.gameObject, 2f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Obstacle")
        {
            constantSpeed = 0;
            AudioManager.instance.PlaySFX(dieAudioClip);
            Invoke("GameRestart", dieAudioClip.length);
        }
        else if(collision.gameObject.tag == "Bullet")
        {
            constantSpeed = -2f;
            AudioManager.instance.PlaySFX(dieAudioClip);
            Invoke("GameRestart", dieAudioClip.length);
        }
        
        
    }

    private void GameRestart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void Jump()
    {
        if (IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        Jump();
        AudioManager.instance.PlaySFX(jumpAudioClip);
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    private void OnEnable()
    {
        jump.action.Enable();
        jump.action.performed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        jump.action.performed -= OnJumpPerformed;
        jump.action.Disable();
    }
}

