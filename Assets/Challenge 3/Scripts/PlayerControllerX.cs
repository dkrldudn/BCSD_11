using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public bool gameOver;

    public float floatForce;
    private float gravityModifier = 1.5f;
    private Rigidbody playerRb;

    public InputAction floatAction;

    public ParticleSystem explosionParticle;
    public ParticleSystem fireworksParticle;

    private AudioSource playerAudio;
    public AudioClip moneySound;
    public AudioClip explodeSound;

    public float maxHeight = 15f;

    public float bounceForce = 5f;
    public AudioClip bounceSound;


    // Start is called before the first frame update
    void Start()
    {
        Physics.gravity *= gravityModifier;
        playerRb = GetComponent<Rigidbody>();
        playerAudio = GetComponent<AudioSource>();
        floatAction.Enable();

        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * 5, ForceMode.Impulse);

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(!gameOver)
        {
            //최대 높이보다 낮을 때만 상승
            if(floatAction.IsPressed() && playerRb.position.y < maxHeight)
            {
                playerRb.AddForce(Vector3.up * floatForce);
            }

            //최대 높이를 넘어가면 위치와 상승 속도 제한
            if(playerRb.position.y >= maxHeight)
            {
                playerRb.position = new Vector3(playerRb.position.x, maxHeight, playerRb.position.z);

                Vector3 velocity = playerRb.linearVelocity;

                if(velocity.y > 0)
                {
                    velocity.y = 0;
                    playerRb.linearVelocity = velocity;
                }
            }
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb"))
        {
            explosionParticle.Play();
            playerAudio.PlayOneShot(explodeSound, 1.0f);
            gameOver = true;
            Debug.Log("Game Over!");
            Destroy(other.gameObject);
        } 

        // if player collides with money, fireworks
        else if (other.gameObject.CompareTag("Money"))
        {
            fireworksParticle.Play();
            playerAudio.PlayOneShot(moneySound, 1.0f);
            Destroy(other.gameObject);

        }

        else if(other.gameObject.CompareTag("Ground") && !gameOver)
        {
            //하강 속도 초기화
            Vector3 velocity = playerRb.linearVelocity;
            velocity.y = 0;
            playerRb.linearVelocity = velocity;

            //위쪽으로 튕겨 오르기
            playerRb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);

            //효과음 재생
            playerAudio.PlayOneShot(bounceSound, 1.0f);
        }

    }

}
