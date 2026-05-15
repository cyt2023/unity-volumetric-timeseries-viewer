using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ArrangeAroundCamera : MonoBehaviour
{
    public Transform parentObject;      // 物体的父节点（保持不动）
    public Transform cameraTransform;   // 摄像机
    public float radius = 15f;          // 观察距离
    public float heightOffset = -5f;    // 高度偏移
    public Button arrangeButton;        // UI 按钮
    public float moveDuration = 1.0f;   // 动画时间
    public RangeSlider timeRangeSlider; // 设置时间范围
    
    [Header("Cross Script References")]
    public AutoPlaySlider autoPlaySlider;
    
    [Header("TimeText Control")]
    public bool hideTimeTextDuringAnimation = true;
    public GameObject timeTextGroup;
    
    [Header("Camera Control")]
    public float smallMultiplesCameraSize = 20f; // Small Multiples 模式的摄像机视野

    private Camera cameraComponent;

    void Start()
    {
        if (arrangeButton != null)
        {
            arrangeButton.onClick.AddListener(() =>
            {
                StartCoroutine(ArrangeObjectsSmooth());
            });
        }
        
        if (cameraTransform != null)
        {
            cameraComponent = cameraTransform.GetComponent<Camera>();
        }
    }

    void SetTimeTextGroupVisibility(bool visible)
    {
        if (timeTextGroup == null) return;
        timeTextGroup.SetActive(visible);
    }

    void SetTimeTextVisibility(bool visible)
    {
        if (parentObject == null) return;

        int childCount = parentObject.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            Transform timeText = child.Find("TimeText");
            if (timeText != null)
            {
                timeText.gameObject.SetActive(visible);
            }
        }
        
        Debug.Log($"[ArrangeAroundCamera] TimeText visibility set to: {visible}");
    }

    public Coroutine ArrangeObjects()
    {
        return StartCoroutine(ArrangeObjectsSmooth());
    }
    IEnumerator ArrangeObjectsSmooth()
    {
        SetTimeTextGroupVisibility(false);
        if (autoPlaySlider != null)
        {
            autoPlaySlider.StopAutoPlay();
        }
        
        int childCount = parentObject.childCount;
        if (childCount == 0) yield break;

        Debug.Log("GetValue1: " + timeRangeSlider.GetValue1() + "GetValue2: " + timeRangeSlider.GetValue2());
        
        // 获取滑块范围并转为索引
        float v1 = timeRangeSlider.GetClamp01Value1();
        float v2 = timeRangeSlider.GetClamp01Value2();

        int startIndex = Mathf.FloorToInt(v1 * childCount);
        int endIndex = Mathf.CeilToInt(v2 * childCount);

        startIndex = Mathf.Clamp(startIndex, 0, childCount - 1);
        endIndex = Mathf.Clamp(endIndex, 0, childCount);

        int activeCount = endIndex - startIndex;
        if (activeCount <= 0) yield break;

        // ✅ 记录起始和目标位置（用于动画）
        Vector3[] startPositions = new Vector3[activeCount];
        Vector3[] targetPositions = new Vector3[activeCount];

        // ✅ 设置物体显示状态
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            bool shouldShow = (i >= startIndex && i < endIndex);
            child.gameObject.SetActive(shouldShow);
        }
        
        if (hideTimeTextDuringAnimation)
        {
            SetTimeTextVisibility(true);
        }

        // ✅ 计算显示物体的中心位置（用作摄像机朝向的参考）
        Vector3 objectsCenter = Vector3.zero;
        
        // ✅ 记录当前位置并计算目标半圆排列位置
        for (int i = 0; i < activeCount; i++)
        {
            Transform child = parentObject.GetChild(startIndex + i);
            startPositions[i] = child.position;

            // ✅ 半圆角度分布
            float angle = (activeCount - 1 - i) * Mathf.PI / activeCount; // 反转索引
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
            offset.y = heightOffset;
            
            // ✅ 以当前摄像机位置为中心排列
            targetPositions[i] = cameraTransform.position + offset;
            objectsCenter += targetPositions[i];
        }
        objectsCenter /= activeCount;

        // ✅ 记录当前摄像机状态
        Vector3 currentCameraPosition = cameraTransform.position;
        Quaternion currentCameraRotation = cameraTransform.rotation;
        float currentCameraSize = cameraComponent != null ? cameraComponent.orthographicSize : 5f;

        // ✅ 计算目标摄像机位置：在物体中心上方和后方
        Vector3 targetCameraPosition = objectsCenter + new Vector3(0, 10f, -15f);
        Quaternion targetCameraRotation = Quaternion.LookRotation((objectsCenter - targetCameraPosition).normalized);
        float targetCameraSize = smallMultiplesCameraSize;

        // ✅ 平滑移动物体和摄像机
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);

            // ✅ 移动物体到半圆位置
            for (int i = 0; i < activeCount; i++)
            {
                Transform child = parentObject.GetChild(startIndex + i);
                child.position = Vector3.Lerp(startPositions[i], targetPositions[i], t);
                
            // ✅ 修改：让物体朝向半圆的圆心（摄像机位置）
                Vector3 circleCenter = cameraTransform.position;
                circleCenter.y = child.position.y; // 保持物体的Y高度，避免向上/向下倾斜
                child.LookAt(circleCenter);
                child.Rotate(0f, 180f, 0f, Space.Self); // 转180度面向圆心
            }

            // ✅ 移动摄像机
            cameraTransform.position = Vector3.Lerp(currentCameraPosition, targetCameraPosition, t);
            cameraTransform.rotation = Quaternion.Slerp(currentCameraRotation, targetCameraRotation, t);
            
            if (cameraComponent != null)
            {
                cameraComponent.orthographicSize = Mathf.Lerp(currentCameraSize, targetCameraSize, t);
            }

            yield return null;
        }

        Debug.Log("[ArrangeAroundCamera] Small Multiples 摄像机定位完成");
    }
}
