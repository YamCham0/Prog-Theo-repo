using System.Collections;
using UnityEngine;

public abstract class CarBase : MonoBehaviour
{
    [SerializeField] private string carName; // Encapsulation: carName is now a serialized private field
    private int currentLaneIndex = 1; // Encapsulation: not exposed to child classes directly
    [SerializeField] protected float jumpForce = 5f; // Protected: allows access to child classes while encapsulating from outside
    protected bool isJumping = false;
    [SerializeField] private ParticleSystem explosionParticle;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip crashSound;
    [Header("Touch Controls")]
    [SerializeField, Range(0.02f, 0.25f)] private float swipeDistanceScreenFraction = 0.08f;
    private AudioSource playerSound;
    private ParticleSystem explosionParticleInstance;
    private Rigidbody carRigidbody;
    private Vector2 touchStartPosition;
    private bool isTrackingTouch;

    void Awake()
    {
        playerSound = GetComponent<AudioSource>();
        carRigidbody = GetComponent<Rigidbody>();
        explosionParticleInstance = Instantiate(explosionParticle, transform.position, Quaternion.identity);
        explosionParticleInstance.transform.SetParent(transform);
        explosionParticleInstance.gameObject.SetActive(false);
    }

    public virtual void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryJump();
        }
    }

    protected bool TryJump()
    {
        if (isJumping || !CanAcceptGameplayInput() || carRigidbody == null)
        {
            return false;
        }

        carRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isJumping = true;

        if (playerSound != null && jumpSound != null)
        {
            playerSound.PlayOneShot(jumpSound, 3);
        }

        return true;
    }

    public virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Track"))
        {
            isJumping = false;

        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {

            PlayCrashSound();
            TriggerGameOverEffects();
            TriggerGameOver();
        }
    }

    protected void PlayCrashSound()
    {

        if (playerSound != null && crashSound != null)
        {
            playerSound.PlayOneShot(crashSound, 5);
        }
    }

    protected void TriggerGameOverEffects()
    {
        explosionParticleInstance.transform.position = transform.position;
        explosionParticleInstance.gameObject.SetActive(true);
        explosionParticleInstance.Play();
    }

    protected virtual IEnumerator FlashCar()
    {

        for (int i = 0; i < 5; i++)
        {
            gameObject.SetActive(false);
            yield return new WaitForSeconds(0.1f);

            gameObject.SetActive(true);
            yield return new WaitForSeconds(0.1f);
        }

    }

    protected void TriggerGameOver()
    {

        int finalScore = PlayerDataHandler.Instance.PlayerScore;
        string player = PlayerDataHandler.Instance.PlayerName;


        GameStateManager.Instance?.GameOver(finalScore, player);
    }

    public virtual void SwitchLane(bool moveRight)
    {
        Vector3 targetPosition = transform.position;
        float[] lanePositions = { -1.3f, 0f, 1.3f };

        if (moveRight && currentLaneIndex < lanePositions.Length - 1)
        {
            currentLaneIndex++;
        }
        else if (!moveRight && currentLaneIndex > 0)
        {
            currentLaneIndex--;
        }

        targetPosition.x = lanePositions[currentLaneIndex];
        transform.position = targetPosition; // Inheritance: Child classes inherit this method and can override it
    }

    public virtual void Move()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            TrySwitchLane(false);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            TrySwitchLane(true);
        }
    }

    public void HandleTouchInput()
    {
        if (!CanAcceptGameplayInput() || Input.touchCount == 0)
        {
            return;
        }

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            isTrackingTouch = true;
            touchStartPosition = touch.position;
            return;
        }

        if (touch.phase == TouchPhase.Canceled)
        {
            isTrackingTouch = false;
            return;
        }

        if (touch.phase != TouchPhase.Ended || !isTrackingTouch)
        {
            return;
        }

        isTrackingTouch = false;
        Vector2 gesture = touch.position - touchStartPosition;
        float swipeThreshold = Mathf.Max(48f, Mathf.Min(Screen.width, Screen.height) * swipeDistanceScreenFraction);

        if (gesture.magnitude < swipeThreshold)
        {
            TryJump();
            return;
        }

        if (Mathf.Abs(gesture.x) > Mathf.Abs(gesture.y))
        {
            TrySwitchLane(gesture.x > 0f);
        }
        else if (gesture.y > swipeThreshold)
        {
            TryJump();
        }
    }

    protected virtual bool TrySwitchLane(bool moveRight)
    {
        if (!CanAcceptGameplayInput())
        {
            return false;
        }

        SwitchLane(moveRight);
        return true;
    }

    private bool CanAcceptGameplayInput()
    {
        return GameStateManager.Instance != null && !GameStateManager.Instance.isGameOver;
    }
}
