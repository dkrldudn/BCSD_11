using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    private AudioSource playerAudio;

    public InputAction jumpAction;

    public float jumpForce = 10f;
    public float gravityModifier = 2f;
    public bool isOnGround = true;
    public bool gameOver = false;

    //파티클
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;

    //효과음
    public AudioClip jumpSound;
    public AudioClip crashSound;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();

        jumpAction.Enable();

        Physics.gravity *= gravityModifier;
    }

    void Update()
    {
        // 지면에 있고 게임이 끝나지 않았을 때만 점프
        if(jumpAction.WasPressedThisFrame() && isOnGround && !gameOver)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;

            // 점프 애니메이션 실행
            playerAnim.SetTrigger("Jump_trig");

            //먼지 파티클 중지
            dirtParticle.Stop();

            //점프 효과음 재생
            playerAudio.PlayOneShot(jumpSound, 1.0f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {   
        //바닥에 착지하면 점프 가능
        if(collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;

            //게임이 진행 중이면 먼지 파티클 재생
            if(!gameOver)
            {
                dirtParticle.Play();
            }
        }

        //장애물과 처음 충돌하면 게임 종료
        else if(collision.gameObject.CompareTag("Obstacle") && !gameOver)
        {
            gameOver = true;

            //사망 애니메이션 실행
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);

            //폭발 파티클 재생
            explosionParticle.Play();

            //먼저 파티클 중지
            dirtParticle.Stop();

            //충돌 효과음 재생
            playerAudio.PlayOneShot(crashSound, 1.0f);

            Debug.Log("Game Over!");
        }
    }
}
