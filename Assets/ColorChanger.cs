using UnityEngine;
using UnityEngine.InputSystem;

public class ColorChanger : MonoBehaviour
{
    // ── 两种备选颜色 ──────────────────────────────────
    public Color colorA = Color.red;
    public Color colorB = Color.cyan;

    // 记录当前显示的是哪种颜色
    private bool isColorA = true;

    void Start()
    {
        // 游戏开始时，设置初始颜色为 colorA
        GetComponent<Renderer>().material.color = colorA;
    }

    void Update()
    {
        // 每帧检测：有没有按下空格键？
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // 切换标记
            isColorA = !isColorA;

            // 根据标记决定显示哪种颜色
            Color targetColor = isColorA ? colorA : colorB;

            // 应用到物体的材质
            GetComponent<Renderer>().material.color = targetColor;
        }
    }
}