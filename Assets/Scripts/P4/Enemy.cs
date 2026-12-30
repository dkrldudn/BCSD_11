using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody enemyRb;
    private GameObject player;

    public float speed = 3f;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    void FixedUpdate()
    {
        // 플레이어 방향으로 이동
        Vector3 lookDirection =
            (player.transform.position - transform.position).normalized;

        enemyRb.AddForce(lookDirection * speed);
    }

    void Update()
    {
        // 경기장 아래로 떨어지면 적 제거
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }
}
