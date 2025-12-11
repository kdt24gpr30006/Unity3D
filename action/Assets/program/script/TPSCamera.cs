using UnityEngine;
using UnityEngine.InputSystem;

public class TPSCamera : MonoBehaviour
{
    [SerializeField]
    private Transform target; // 追従対象のキャラクターのTransform
    [SerializeField]
    private Vector3 offset = new Vector3(0f, 1.5f, -5f); // キャラからの相対位置
    [SerializeField]
    private float rotationSpeed = 5f; // 水平回転の速度
    [SerializeField]
    private float verticalRotationSpeed = 2f; // 垂直回転の速度

    [SerializeField]
    private float zoomInMax = -3.0f; // ズームイン時の最短距離
    [SerializeField]
    private float zoomOutMax = -5.0f; // ズームアウト時の最長距離

    private float currentRotationX = 0f; // 垂直回転角
    private float currentRotationY = 0f; // 水平回転角

    void Update()
    {
        // マウス移動量の取得
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * 0.02f; // 軸入力に近づけるための補正
        float mouseY = mouseDelta.y * 0.02f;

        // 水平回転（Y軸）
        currentRotationY += mouseX * rotationSpeed;

        // 垂直回転（X軸）
        currentRotationX -= mouseY * verticalRotationSpeed;

        // 上下の向きを制限
        currentRotationX = Mathf.Clamp(currentRotationX, -30f, 60f);

        // マウスホイールの取得（上方向が+）
        float scroll = Mouse.current.scroll.ReadValue().y * 0.2f;
        offset.z = Mathf.Clamp(offset.z + scroll, zoomOutMax, zoomInMax);

        // 位置と回転を適用
        Quaternion rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0f);
        transform.position = target.position + rotation * offset;

        // 常にキャラクターの少し上を向く
        Vector3 lookPos = new Vector3(target.position.x, target.position.y + 1.0f, target.position.z);
        transform.LookAt(lookPos);
    }
}
