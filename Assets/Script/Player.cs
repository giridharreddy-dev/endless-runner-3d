using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    private Animator playerAnimator;
    private CapsuleCollider capsuleCollider;

    private float originalColliderHeight;
    private float originalColliderRadius;
    private Vector3 originalColliderCenter;
    private bool isRolling;
    private bool hasEnded;
    private Coroutine rollCoroutine;

    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float rollDuration = 0.8f;
    [SerializeField] private float laneSwitchCooldown = 0.12f;

    private float lastLaneSwitchTime = -10f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip rollSound;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip moveSound;
    [SerializeField] private AudioClip bamSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip winSound;

    int Score = 0;
    public Text scoreText;

    public bool HasEnded
    {
        get { return hasEnded; }
    }

    void Start()
    {
        Time.timeScale = 1f;
        Input.simulateMouseWithTouches = false;
        rb = GetComponent<Rigidbody>();
        playerAnimator = GetComponent<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        if (capsuleCollider != null)
        {
            originalColliderHeight = capsuleCollider.height;
            originalColliderRadius = capsuleCollider.radius;
            originalColliderCenter = capsuleCollider.center;
        }

        jumpSound = SoundManager.LoadClip(jumpSound, "Audio/jump");
        rollSound = SoundManager.LoadClip(rollSound, "Audio/roll");
        coinSound = SoundManager.LoadClip(coinSound, "Audio/coin");
        moveSound = SoundManager.LoadClip(moveSound, "Audio/move");
        bamSound = SoundManager.LoadClip(bamSound, "Audio/bam");
        gameOverSound = SoundManager.LoadClip(gameOverSound, "Audio/gameover");
        winSound = SoundManager.LoadClip(winSound, "Audio/win");

        if (scoreText != null)
        {
            scoreText.text = "Score: " + Score;
        }
    }

    void OnDestroy()
    {
        if (Time.timeScale <= 0f && !SceneTransition.IsTransitioning)
        {
            Time.timeScale = 1f;
        }
    }

    void Update()
    {
        if (hasEnded || Time.timeScale <= 0f)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            MoveRight();
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            MoveLeft();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Roll();
        }
    }

    public void MoveLeft()
    {
        if (hasEnded || Time.timeScale <= 0f)
        {
            return;
        }
        MoveLane(-1);
    }

    public void MoveRight()
    {
        if (hasEnded || Time.timeScale <= 0f)
        {
            return;
        }
        MoveLane(1);
    }

    public void Jump()
    {
        if (hasEnded || Time.timeScale <= 0f || rb == null)
        {
            return;
        }

        bool isGrounded = Mathf.Abs(rb.velocity.y) < 0.05f && transform.position.y < 0.35f;
        if (!isGrounded)
        {
            return;
        }

        CancelRollIfActive();
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("jump");
        }
        SoundManager.Play(jumpSound);
    }

    public void Roll()
    {
        if (hasEnded || Time.timeScale <= 0f || isRolling || rb == null)
        {
            return;
        }

        bool isGrounded = Mathf.Abs(rb.velocity.y) < 0.05f && transform.position.y < 0.35f;
        if (!isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, Mathf.Min(rb.velocity.y, -10f), rb.velocity.z);
        }

        rollCoroutine = StartCoroutine(RollRoutine());
    }

    private void MoveLane(int direction)
    {
        if (Time.unscaledTime - lastLaneSwitchTime < laneSwitchCooldown)
        {
            return;
        }

        float targetX = Mathf.Clamp(Mathf.Round(transform.position.x / 2f) * 2f + direction * 2f, -2f, 2f);
        if (!Mathf.Approximately(targetX, transform.position.x))
        {
            lastLaneSwitchTime = Time.unscaledTime;
            transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
            SoundManager.Play(moveSound, 0.7f);
        }
    }

    private IEnumerator RollRoutine()
    {
        isRolling = true;
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("roll");
        }
        SoundManager.Play(rollSound);
        ApplyRollCollider();

        yield return new WaitForSeconds(rollDuration);

        RestoreCollider();
        rollCoroutine = null;
    }

    private void CancelRollIfActive()
    {
        if (!isRolling)
        {
            return;
        }

        if (rollCoroutine != null)
        {
            StopCoroutine(rollCoroutine);
            rollCoroutine = null;
        }
        RestoreCollider();
    }

    private void ApplyRollCollider()
    {
        if (capsuleCollider == null)
        {
            return;
        }

        float rollHeight = originalColliderHeight * 0.5f;
        float rollRadius = originalColliderRadius * 0.55f;
        float originalBottom = originalColliderCenter.y - originalColliderHeight * 0.5f;

        capsuleCollider.radius = rollRadius;
        capsuleCollider.height = rollHeight;
        capsuleCollider.center = new Vector3(
            originalColliderCenter.x,
            originalBottom + rollHeight * 0.5f,
            originalColliderCenter.z
        );
    }

    private void RestoreCollider()
    {
        isRolling = false;
        if (capsuleCollider == null)
        {
            return;
        }

        capsuleCollider.radius = originalColliderRadius;
        capsuleCollider.height = originalColliderHeight;
        capsuleCollider.center = originalColliderCenter;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasEnded || other == null)
        {
            return;
        }

        if (other.CompareTag("Coin"))
        {
            other.enabled = false;
            Score += 1;
            if (scoreText != null)
            {
                scoreText.text = "Score: " + Score;
            }
            Destroy(other.gameObject);

            if (Score >= 25)
            {
                hasEnded = true;
                SoundManager.Play(winSound);
                SceneTransition.Load("win", 0.11f);
            }
            else
            {
                SoundManager.Play(coinSound);
            }
        }
        else if (other.CompareTag("Obstacle"))
        {
            TriggerGameOver();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!hasEnded && collision != null && collision.gameObject != null && collision.gameObject.CompareTag("Obstacle"))
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        if (hasEnded)
        {
            return;
        }
        hasEnded = true;
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        SoundManager.Play(bamSound);
        CameraShake.ShakeMain(0.24f, 0.58f, 7.0f);
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.14f);
        if (SceneTransition.IsTransitioning)
        {
            Time.timeScale = 1f;
            yield break;
        }
        SceneTransition.Load("gameover", 0.11f, delegate
        {
            Time.timeScale = 1f;
            SoundManager.Play(gameOverSound);
        });
    }
}
