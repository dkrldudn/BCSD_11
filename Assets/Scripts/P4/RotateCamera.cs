using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCamera : MonoBehaviour
{
    public float rotationSpeed = 100f;

    private InputSystem_Actions controls;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void Update()
    {
        // 이동 입력값 가져오기
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();

        // 좌우 입력값 저장
        float horizontalInput = moveInput.x;

        // Focal Point를 Y축 기준으로 회전
        transform.Rotate(
            Vector3.up,
            horizontalInput * rotationSpeed * Time.deltaTime,
            Space.World
        );
    }

    void OnDestroy()
    {
        controls.Dispose();
    }
}