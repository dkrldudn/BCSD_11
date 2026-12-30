using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    private float speed = 20f;
    private float leftBound = -15f;

    private PlayerController playerControllerScript;

    void Start()
    {
        // playerController 참조
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void Update()
    {
        //게임이 진행 중일 때만 왼쪽으로 이동
        if(!playerControllerScript.gameOver)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);
        }

        // 화면 밖으로 넘어간 장애물 삭제
        if(transform.position.x < leftBound && CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
