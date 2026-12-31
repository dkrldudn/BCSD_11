using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotationSpeed = 720f;

    private Rigidbody playerRb;
    private Animator playerAnim;
    private Vector3 moveDirection;

    void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null)
        {
            moveDirection = Vector3.zero;
            playerAnim.SetBool("IsWalking", false);
            return;
        }

        float x = 0;
        float z = 0;

        if (Keyboard.current.wKey.isPressed) z += 1;
        if (Keyboard.current.sKey.isPressed) z -= 1;
        if (Keyboard.current.aKey.isPressed) x -= 1;
        if (Keyboard.current.dKey.isPressed) x += 1;

        moveDirection = new Vector3(x, 0, z).normalized;

        // 걷기 애니메이션 실행 여부
        playerAnim.SetBool("IsWalking",
            moveDirection.sqrMagnitude > 0);
    }

    void FixedUpdate()
    {
        // 플레이어 이동
        playerRb.linearVelocity = new Vector3(
            moveDirection.x * moveSpeed,
            playerRb.linearVelocity.y,
            moveDirection.z * moveSpeed
        );

        // 이동 방향으로 캐릭터 회전
        if (moveDirection.sqrMagnitude > 0)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            playerRb.MoveRotation(
                Quaternion.RotateTowards(
                    playerRb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }
}