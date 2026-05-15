using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class SteppedArrangement : MonoBehaviour
{
    public Transform parentObject;      // 物体的父节点
    public Transform cameraTransform;   // 摄像机（只用于获取位置和朝向）
    public Button arrangeButton;        // UI 按钮
    public float moveDuration = 1.0f;   // 动画时间
    public RangeSlider timeRangeSlider; // 设置时间范围
    
    [Header("Cross Script References")]
    public AutoPlaySlider autoPlaySlider;
    
    [Header("TimeText Control")]
    public bool hideTimeTextDuringAnimation = true;
    public GameObject timeTextGroup;
    
    [Header("Object Arrangement Settings")]
    [Tooltip("摄像机到物体的距离")]
    public float cameraDistance = 40f;          // 物体与摄像机的距离
    [Tooltip("物体排列的基础高度")]
    public float objectHeight = 0f;             // 物体基础高度
    [Tooltip("每行的物体数量")]
    public int objectsPerRow = 3;               // 每行物体数
    [Tooltip("物体横向间距")]
    public float columnSpacing = 8f;            // 列间距
    [Tooltip("物体纵向间距")]
    public float rowSpacing = 6f;               // 行间距
    [Tooltip("阶梯高度递增")]
    public float heightStep = 3f;               // 高度递增

    void Start()
    {
        if (arrangeButton != null)
        {
            arrangeButton.onClick.AddListener(() =>
            {
                StartCoroutine(ArrangeObjectsSmooth());
            });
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

        // 获取滑块范围并转为索引
        float v1 = timeRangeSlider.GetClamp01Value1();
        float v2 = timeRangeSlider.GetClamp01Value2();

        int startIndex = Mathf.FloorToInt(v1 * childCount);
        int endIndex = Mathf.CeilToInt(v2 * childCount);

        startIndex = Mathf.Clamp(startIndex, 0, childCount - 1);
        endIndex = Mathf.Clamp(endIndex, 0, childCount);

        int activeCount = endIndex - startIndex;
        if (activeCount <= 0) yield break;

        // 记录起始和目标位置
        Vector3[] startPositions = new Vector3[activeCount];
        Vector3[] targetPositions = new Vector3[activeCount];
        Quaternion[] startRotations = new Quaternion[activeCount];

        // 设置物体显示状态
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

        // 计算行数
        int totalRows = Mathf.CeilToInt((float)activeCount / objectsPerRow);

        // 物体排列在摄像机前方指定距离处
        Vector3 cameraPosition = cameraTransform.position;
        Vector3 cameraForward = cameraTransform.forward;

        // 在摄像机前方 cameraDistance 距离处建立网格中心
        Vector3 gridCenter = cameraPosition + cameraForward * cameraDistance;
        gridCenter.x -= (objectsPerRow - 1) * columnSpacing * 0.5f;
        gridCenter.y = objectHeight;
        gridCenter.z -= (totalRows - 1) * rowSpacing * 0.5f;

        Debug.Log($"=== SteppedArrangement 纯物体排列 ===");
        Debug.Log($"摄像机位置: {cameraPosition}");
        Debug.Log($"设定距离: {cameraDistance}");
        Debug.Log($"网格中心: {gridCenter}");

        // 计算所有物体的目标位置
        Vector3 objectsCenter = Vector3.zero;
        for (int i = 0; i < activeCount; i++)
        {
            Transform child = parentObject.GetChild(startIndex + i);
            startPositions[i] = child.position;
            startRotations[i] = child.rotation;

            int rowIndex = i / objectsPerRow;
            int columnIndex = i % objectsPerRow;

            Vector3 targetPos = gridCenter;
            targetPos.x += columnIndex * columnSpacing;
            targetPos.y += rowIndex * heightStep;
            targetPos.z += rowIndex * rowSpacing;

            targetPositions[i] = targetPos;
            objectsCenter += targetPos;
        }
        objectsCenter /= activeCount;

        // 计算物体朝向（朝向摄像机）
        Vector3 uniformLookDirection = (cameraPosition - objectsCenter).normalized;
        uniformLookDirection.y = 0;
        uniformLookDirection = uniformLookDirection.normalized;
        Quaternion uniformRotation = Quaternion.LookRotation(uniformLookDirection);

        Quaternion[] targetRotations = new Quaternion[activeCount];
        for (int i = 0; i < activeCount; i++)
        {
            targetRotations[i] = uniformRotation;
        }

        // ✅ 纯物体移动动画（无摄像机操作）
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);

            // 只移动物体
            for (int i = 0; i < activeCount; i++)
            {
                Transform child = parentObject.GetChild(startIndex + i);
                child.position = Vector3.Lerp(startPositions[i], targetPositions[i], t);
                child.rotation = Quaternion.Slerp(startRotations[i], targetRotations[i], t);
            }

            yield return null;
        }

        // 确保物体最终状态
        for (int i = 0; i < activeCount; i++)
        {
            Transform child = parentObject.GetChild(startIndex + i);
            child.position = targetPositions[i];
            child.rotation = targetRotations[i];
        }

        Debug.Log($"纯物体排列完成 - {totalRows}行 x {objectsPerRow}列");
        Debug.Log($"实际距离: {Vector3.Distance(cameraTransform.position, objectsCenter):F2}");
        ManipulationEventUtility.LogEvent("click_smallmultiples", "true", cameraTransform: cameraTransform);
    }
}
