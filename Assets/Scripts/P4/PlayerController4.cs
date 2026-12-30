using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController4 : MonoBehaviour
{
    public float playerSpeed = 5f;

    private Rigidbody playerRb;
    private GameObject focalPoint;
    private InputSystem_Actions controls;

    //파워업 관련 변수
    public bool hasPowerup = false;
    public float powerupStrength = 15f;
    public GameObject powerupIndicator;

    private Coroutine powerupCoroutine;

    void Awake()
    {
        controls = new InputSystem_Actions();

        playerRb = GetComponent<Rigidbody>();

        focalPoint = GameObject.Find("Focal Point");
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void FixedUpdate()
    {
        // 이동 입력값 가져오기
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();

        // 전후 입력값 저장
        float forwardInput = moveInput.y;

        // 카메라 기준 방향으로 힘 적용
        playerRb.AddForce(
            focalPoint.transform.forward * playerSpeed * forwardInput
        );
    }

    void Update()
    {
        //파워업 표시가 플레이어를 따라다니도록 설정
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        //파워업 아이템 획득
        if(other.CompareTag("Powerup"))
        {
            hasPowerup = true;

            Destroy(other.gameObject);

            powerupIndicator.SetActive(true);

            //기존 파워업 타이머가 있다면 중지
            if(powerupCoroutine != null)
            {
                StopCoroutine(powerupCoroutine);
            }

            //파워업 지속 시간 시작
            powerupCoroutine = StartCoroutine(PowerupCountdownRoutine());
        }        
    }

    private void OnCollisionEnter(Collision collision)
    {
        //파워업 활성화 상태에서 적과 충돌
        if(collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();

            //플레이어로부터 멀어지는 방향 계산
            Vector3 awayFromPlayer = (collision.transform.position - transform.position).normalized;

            //적에게 순간적인 힘 적용
            enemyRb.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);

            Debug.Log("Powerup Knockback!");
        }       
    }

    IEnumerator PowerupCountdownRoutine()
    {
        //7초 대기
        yield return new WaitForSeconds(7f);

        //파워업 종료
        hasPowerup = false;
        powerupIndicator.SetActive(false);

        powerupCoroutine = null;
    }

    void OnDestroy()
    {
        controls.Dispose();
    }
}