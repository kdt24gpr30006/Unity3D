using UnityEngine;
using UnityEngine.InputSystem; // 新Input System用

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    private Animator anim;

    // パラメーター名をハッシュ値で持つことで処理を高速化
    private readonly int moveSpeedHash = Animator.StringToHash("MoveSpeed"); // AnimatorのFloatパラメーター用
    private readonly int isDashHash = Animator.StringToHash("IsDash");     // AnimatorのBoolパラメーター用

    [SerializeField]
    private float walkSpeed = 5f; // 歩き速度 (通常速度)
    [SerializeField]
    private float dashSpeed = 8f; // 走り速度 (ダッシュ速度)
    [SerializeField]
    private float rotSpeed = 200f; // 回転速度

    [SerializeField]
    private float jumpForce = 7f; // ジャンプ力
    private float groundCheckDistance = 0.2f; // 地面チェックのRay距離

    [SerializeField]
    private Transform cameraTransform; // カメラのTransform（方向合わせ用）

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        Move();
        Jump();
    }

    private void Move()
    {
        // 入力状態取得
        float moveX = 0f;
        float moveZ = 0f;

        // WASDキー入力の取得
        if (Keyboard.current.wKey.isPressed) moveZ += 1f;
        if (Keyboard.current.sKey.isPressed) moveZ -= 1f;
        if (Keyboard.current.dKey.isPressed) moveX += 1f;
        if (Keyboard.current.aKey.isPressed) moveX -= 1f;

        // 斜め移動を早くしないように
        Vector3 inputDir = new Vector3(moveX, 0f, moveZ).normalized;

        // 何らかの移動キーを押しているか
        bool isMoving = inputDir.magnitude > 0.1f;

        // 移動速度の切り替え

        // 左Shiftキーが押されているか
        bool isDashing = Keyboard.current.leftShiftKey.isPressed;

        // 移動キーが押されていて、かつShiftキーが押されていれば dashSpeed を採用
        float targetSpeed = isMoving && isDashing ? dashSpeed : walkSpeed;

        // 移動キーが押されていなければ速度は0にする
        float effectiveSpeed = isMoving ? targetSpeed : 0f;

        // 移動ベクトルの計算

        // カメラの前方向（上下の傾きを無視）
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        // カメラの右方向
        Vector3 cameraRight = cameraTransform.right;

        // カメラ基準での移動ベクトル
        Vector3 moveDir = (cameraForward * moveZ + cameraRight * moveX).normalized * effectiveSpeed;

        // Rigidbodyによる移動

        // XZ方向の速度を更新（Y軸の落下速度はそのまま維持）
        rb.linearVelocity = new Vector3(moveDir.x, rb.linearVelocity.y, moveDir.z);

        // キャラクターの回転

        // 移動している時だけ向きを変える
        if (moveDir.magnitude > 0f)
        {
            // 移動ベクトル方向を目標の回転とする
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            // なめらかな回転に
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRot, rotSpeed * Time.deltaTime);
        }

        // アニメーション制御

        // 移動スピードを取得
        float finalMoveMagnitude = new Vector3(moveDir.x, 0f, moveDir.z).magnitude;

        // 取得した値をAnimatorに送る
        anim.SetFloat(moveSpeedHash, finalMoveMagnitude);

        // 2. ダッシュ状態をAnimatorに送る (移動中でかつShiftが押されている場合のみTrue)
        // 停止時は必ずFalseにする
        anim.SetBool(isDashHash, isMoving && isDashing);
    }

    // 地面との接地判定
    private bool IsGrounded()
    {
        // キャラクターの中心から地面に向けてRayを飛ばして判定
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    // ジャンプ処理
    private void Jump()
    {
        // 地上と判定された状態でSpaceキーが押された瞬間のみジャンプ
        if (IsGrounded() && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // 瞬間的な力をY軸上向きに加える
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}