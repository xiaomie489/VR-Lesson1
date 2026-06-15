using UnityEngine;

public class RotateOnTrigger : MonoBehaviour
{
    // 旋转速度（度/秒），可在 Inspector 中调整
    public float rotateSpeed = 90f;

    // 记录是否应该旋转
    private bool isRotating = false;

    // ── 每帧执行 ─────────────────────────────────────
    void Update()
    {
        if (isRotating)
        {
            // 绕 Y 轴旋转，Time.deltaTime 保证帧率无关
            transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
        }
    }

    // ── 玩家进入触发区 ────────────────────────────────
    void OnTriggerEnter(Collider other)
    {
        isRotating = true;
    }

    // ── 玩家离开触发区 ────────────────────────────────
    void OnTriggerExit(Collider other)
    {
        isRotating = false;
    }
}