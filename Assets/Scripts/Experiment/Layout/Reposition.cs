using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityVolumeRendering;
public class Reposition : MonoBehaviour
{
    [Header("UI Elements")]
    public Button repositionButton;     // Reposition 按钮

    [Header("Objects Settings")]
    public Transform parentObject;      // 要操作的父物体
    public Transform cameraTransform;   // 摄像机
    public float moveDuration = 1.0f;   // 动画时间

    [Header("Cross Script References")]
    public AutoPlaySlider autoPlaySlider;  // 用于停止 AutoPlay
    public GameObject timeTextGroup;
    public SteppedArrangement steppedArrangement; // ✅ 引用 SteppedArrangement
    public RangeSlider timeRangeSlider; // ✅ 时间范围滑块

    // 快照状态
    private Vector3[] snapshotObjectPositions;
    private Quaternion[] snapshotObjectRotations;
    private bool[] snapshotObjectActiveStates;
    private Vector3 snapshotCameraPosition;
    private Quaternion snapshotCameraRotation;
    private float snapshotCameraSize;
    private bool hasSnapshot = false;
    private string snapshotModeName = "";

    private Camera cameraComponent;

    void Start()
    {
        if (repositionButton != null)
        {
            repositionButton.onClick.AddListener(OnRepositionClicked);
        }
        
        if (cameraTransform != null)
        {
            cameraComponent = cameraTransform.GetComponent<Camera>();
        }
        
        // 自动查找引用
        if (steppedArrangement == null)
        {
            steppedArrangement = FindObjectOfType<SteppedArrangement>();
        }
        
        if (timeRangeSlider == null)
        {
            timeRangeSlider = FindObjectOfType<RangeSlider>();
        }
        
        if (autoPlaySlider == null)
        {
            autoPlaySlider = FindObjectOfType<AutoPlaySlider>();
        }
    }

    /// <summary>
    /// 记录当前状态作为快照（由 MainMenu 调用）
    /// </summary>
    public void RecordCurrentStateAsSnapshot(string modeName = "")
    {
        if (parentObject == null || cameraTransform == null)
        {
            Debug.LogWarning("[Reposition] parentObject 或 cameraTransform 为空，无法记录快照");
            return;
        }

        int childCount = parentObject.childCount;
        snapshotObjectPositions = new Vector3[childCount];
        snapshotObjectRotations = new Quaternion[childCount];
        snapshotObjectActiveStates = new bool[childCount];

        // 记录所有物体的当前状态
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            snapshotObjectPositions[i] = child.position;
            snapshotObjectRotations[i] = child.rotation;
            snapshotObjectActiveStates[i] = child.gameObject.activeInHierarchy;
        }

        // 记录摄像机当前状态
        snapshotCameraPosition = cameraTransform.position;
        snapshotCameraRotation = cameraTransform.rotation;
        if (cameraComponent != null)
        {
            snapshotCameraSize = cameraComponent.orthographicSize;
        }

        hasSnapshot = true;
        snapshotModeName = modeName;
        Debug.Log($"[Reposition] 已记录 {modeName} 状态快照");
    }

    /// <summary>
    /// 按钮点击事件 - 根据模式类型执行不同操作
    /// </summary>
    void OnRepositionClicked()
    {
        if (!hasSnapshot)
        {
            Debug.LogWarning("[Reposition] 没有快照可以恢复，请先进入 Animation 或 Small Multiples 模式");
            return;
        }

        if (snapshotModeName.Contains("Small Multiples"))
        {
            // Small Multiples 模式：重新排列
            StartCoroutine(RepositionToSteppedArrangement());
        }
        else if (snapshotModeName.Contains("Animation"))
        {
            // ✅ Animation 模式：根据 TimeRange 重新播放动画
            StartCoroutine(RepositionToAnimationMode());
        }
        else
        {
            Debug.LogWarning($"[Reposition] 未知的模式: {snapshotModeName}");
        }
    }

    /// <summary>
    /// Animation 模式的重置 - 根据 TimeRange 重新播放动画
    /// </summary>
    IEnumerator RepositionToAnimationMode()
    {
        Debug.Log($"[Reposition] 重新开始 Animation 模式播放");
        SetTimeTextGroupVisibility(false);

        // 停止当前的 AutoPlay
        if (autoPlaySlider != null)
        {
            autoPlaySlider.StopAutoPlay();
        }

        if (parentObject == null)
        {
            Debug.LogError("[Reposition] parentObject 为空");
            yield break;
        }

        int childCount = parentObject.childCount;
        if (childCount == 0) yield break;

        // ✅ 获取当前 TimeRange 设置
        float v1 = timeRangeSlider != null ? timeRangeSlider.GetClamp01Value1() : 0f;
        float v2 = timeRangeSlider != null ? timeRangeSlider.GetClamp01Value2() : 1f;

        int startIndex = Mathf.FloorToInt(v1 * childCount);
        int endIndex = Mathf.CeilToInt(v2 * childCount);
        startIndex = Mathf.Clamp(startIndex, 0, childCount - 1);
        endIndex = Mathf.Clamp(endIndex, 0, childCount);

        Debug.Log($"[Reposition] Animation TimeRange: {startIndex} 到 {endIndex}，共 {endIndex - startIndex} 个物体");

        // ✅ 恢复摄像机到 Animation 模式的状态
        Vector3 currentCameraPosition = cameraTransform.position;
        Quaternion currentCameraRotation = cameraTransform.rotation;
        float currentCameraSize = cameraComponent != null ? cameraComponent.orthographicSize : 5f;

        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);

            cameraTransform.position = Vector3.Lerp(currentCameraPosition, snapshotCameraPosition, t);
            cameraTransform.rotation = Quaternion.Slerp(currentCameraRotation, snapshotCameraRotation, t);

            if (cameraComponent != null)
            {
                cameraComponent.orthographicSize = Mathf.Lerp(currentCameraSize, snapshotCameraSize, t);
            }

            yield return null;
        }

        // ✅ 确保摄像机完全恢复
        cameraTransform.position = snapshotCameraPosition;
        cameraTransform.rotation = snapshotCameraRotation;
        if (cameraComponent != null)
        {
            cameraComponent.orthographicSize = snapshotCameraSize;
        }

        // ✅ 将所有物体恢复到动画位置（但不显示）
        Vector3 animationPosition = new Vector3(0, 0, 0); // 动画播放的固定位置
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            child.position = animationPosition;
            child.rotation = Quaternion.identity;
            child.gameObject.SetActive(false); // 全部隐藏
        }

        // ✅ 等待一小段时间确保状态稳定
        yield return new WaitForSeconds(0.1f);

        // ✅ 重新启动 AutoPlay（会根据当前 TimeRange 播放）
        if (autoPlaySlider != null)
        {
            autoPlaySlider.StartAutoPlayInternal();  // ✅ 不记录日志
            Debug.Log($"[Reposition] Animation 模式重新启动 - 范围: {startIndex} 到 {endIndex}");
        }
        else
        {
            Debug.LogError("[Reposition] AutoPlaySlider 引用为空");
        }
        ManipulationEventUtility.LogEvent("click_reposition", "true", cameraTransform: cameraTransform);
    }

    /// <summary>
    /// 重新排列到阶梯型布局 - 保持摄像机重置功能
    /// </summary>
    IEnumerator RepositionToSteppedArrangement()
    {
        Debug.Log($"[Reposition] 开始重新排列到阶梯型布局");
        SetTimeTextGroupVisibility(false);

        // 停止 AutoPlay
        if (autoPlaySlider != null)
        {
            autoPlaySlider.StopAutoPlay();
        }

        if (parentObject == null || steppedArrangement == null)
        {
            Debug.LogError("[Reposition] parentObject 或 steppedArrangement 为空");
            yield break;
        }

        int childCount = parentObject.childCount;
        if (childCount == 0) yield break;

        // 获取当前 TimeRange 设置
        float v1 = timeRangeSlider != null ? timeRangeSlider.GetClamp01Value1() : 0f;
        float v2 = timeRangeSlider != null ? timeRangeSlider.GetClamp01Value2() : 1f;

        int startIndex = Mathf.FloorToInt(v1 * childCount);
        int endIndex = Mathf.CeilToInt(v2 * childCount);
        startIndex = Mathf.Clamp(startIndex, 0, childCount - 1);
        endIndex = Mathf.Clamp(endIndex, 0, childCount);

        int activeCount = endIndex - startIndex;

        Debug.Log($"[Reposition] 计算结果: startIndex={startIndex}, endIndex={endIndex}, activeCount={activeCount}");

        if (activeCount <= 0)
        {
            Debug.LogWarning("[Reposition] activeCount <= 0，没有物体需要显示");
            yield break;
        }

        // 设置物体显示状态
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            bool shouldShow = (i >= startIndex && i < endIndex);
            child.gameObject.SetActive(shouldShow);
        }

        // 智能布局：根据物体数量动态计算最佳行列布局
        var optimalLayout = CalculateOptimalLayout(activeCount);
        int dynamicObjectsPerRow = optimalLayout.columns;
        int dynamicTotalRows = optimalLayout.rows;

        Debug.Log($"[Reposition] 智能布局计算: {activeCount}个物体 → {dynamicTotalRows}行 x {dynamicObjectsPerRow}列");

        // 记录起始和目标位置
        Vector3[] startPositions = new Vector3[activeCount];
        Vector3[] targetPositions = new Vector3[activeCount];
        Quaternion[] startRotations = new Quaternion[activeCount];

        // 使用快照位置作为起始点
        int activeIndex = 0;
        for (int i = startIndex; i < endIndex; i++)
        {
            if (activeIndex < activeCount)
            {
                if (i < snapshotObjectPositions.Length)
                {
                    startPositions[activeIndex] = snapshotObjectPositions[i];
                    startRotations[activeIndex] = snapshotObjectRotations[i];
                }
                else
                {
                    Transform child = parentObject.GetChild(i);
                    startPositions[activeIndex] = child.position;
                    startRotations[activeIndex] = child.rotation;
                }
                activeIndex++;
            }
        }

        // 先将物体设置到起始位置
        activeIndex = 0;
        for (int i = startIndex; i < endIndex; i++)
        {
            Transform child = parentObject.GetChild(i);
            if (child.gameObject.activeInHierarchy && activeIndex < activeCount)
            {
                child.position = startPositions[activeIndex];
                child.rotation = startRotations[activeIndex];
                activeIndex++;
            }
        }

        // ✅ 物体排列在摄像机前方指定距离处
        Vector3 cameraPosition = cameraTransform.position;
        Vector3 cameraForward = cameraTransform.forward;

        // 在摄像机前方 cameraDistance 距离处建立网格中心
        Vector3 gridCenter = cameraPosition + cameraForward * steppedArrangement.cameraDistance;
        gridCenter.x -= (dynamicObjectsPerRow - 1) * steppedArrangement.columnSpacing * 0.5f;
        gridCenter.y = steppedArrangement.objectHeight;
        gridCenter.z -= (dynamicTotalRows - 1) * steppedArrangement.rowSpacing * 0.5f;

        // 计算所有物体的目标位置
        Vector3 objectsCenter = Vector3.zero;
        for (int i = 0; i < activeCount; i++)
        {
            int rowIndex = i / dynamicObjectsPerRow;
            int columnIndex = i % dynamicObjectsPerRow;

            Vector3 targetPos = gridCenter;
            targetPos.x += columnIndex * steppedArrangement.columnSpacing;
            targetPos.y += rowIndex * steppedArrangement.heightStep;
            targetPos.z += rowIndex * steppedArrangement.rowSpacing;

            targetPositions[i] = targetPos;
            objectsCenter += targetPos;
        }
        objectsCenter /= activeCount;

        // ✅ 记录当前摄像机状态
        Vector3 currentCameraPosition = cameraTransform.position;
        Quaternion currentCameraRotation = cameraTransform.rotation;

        // ✅ 计算目标摄像机位置（保持重置功能）
        Vector3 targetCameraPosition = objectsCenter + new Vector3(0f, 15f, -steppedArrangement.cameraDistance);
        Quaternion targetCameraRotation = Quaternion.LookRotation((objectsCenter - targetCameraPosition).normalized);

        // ✅ 处理摄像机组件（避免报错）
        Camera cameraComponent = cameraTransform.GetComponent<Camera>();
        float currentCameraSize = 20f; // 默认值
        float targetCameraSize = 30f;  // 目标值

        if (cameraComponent != null)
        {
            if (cameraComponent.orthographic)
            {
                currentCameraSize = cameraComponent.orthographicSize;
                targetCameraSize = 30f; // 正交摄像机视野
            }
            else
            {
                currentCameraSize = cameraComponent.fieldOfView;
                targetCameraSize = 60f; // 透视摄像机FOV
            }
        }

        Debug.Log($"=== Reposition 摄像机重置 ===");
        Debug.Log($"物体中心: {objectsCenter}");
        Debug.Log($"摄像机: {currentCameraPosition} → {targetCameraPosition}");
        Debug.Log($"视野: {currentCameraSize} → {targetCameraSize}");

        // 计算物体朝向
        Vector3 uniformLookDirection = (targetCameraPosition - objectsCenter).normalized;
        uniformLookDirection.y = 0;
        uniformLookDirection = uniformLookDirection.normalized;
        Quaternion uniformRotation = Quaternion.LookRotation(uniformLookDirection);

        Quaternion[] targetRotations = new Quaternion[activeCount];
        for (int i = 0; i < activeCount; i++)
        {
            targetRotations[i] = uniformRotation;
        }

        // ✅ 平滑动画（物体 + 摄像机）
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);

            // 移动物体
            activeIndex = 0;
            for (int i = startIndex; i < endIndex; i++)
            {
                Transform child = parentObject.GetChild(i);
                if (child.gameObject.activeInHierarchy && activeIndex < activeCount)
                {
                    child.position = Vector3.Lerp(startPositions[activeIndex], targetPositions[activeIndex], t);
                    child.rotation = Quaternion.Slerp(startRotations[activeIndex], targetRotations[activeIndex], t);
                    activeIndex++;
                }
            }

            // ✅ 移动摄像机（重置功能）
            cameraTransform.position = Vector3.Lerp(currentCameraPosition, targetCameraPosition, t);
            cameraTransform.rotation = Quaternion.Slerp(currentCameraRotation, targetCameraRotation, t);

            // ✅ 调整摄像机视野（避免报错）
            if (cameraComponent != null)
            {
                float currentSize = Mathf.Lerp(currentCameraSize, targetCameraSize, t);

                if (cameraComponent.orthographic)
                {
                    cameraComponent.orthographicSize = currentSize;
                }
                else
                {
                    cameraComponent.fieldOfView = currentSize;
                }
            }

            yield return null;
        }

        // ✅ 确保最终状态
        activeIndex = 0;
        for (int i = startIndex; i < endIndex; i++)
        {
            Transform child = parentObject.GetChild(i);
            if (child.gameObject.activeInHierarchy && activeIndex < activeCount)
            {
                child.position = targetPositions[activeIndex];
                child.rotation = targetRotations[activeIndex];
                activeIndex++;
            }
        }

        // ✅ 确保摄像机最终状态
        cameraTransform.position = targetCameraPosition;
        cameraTransform.rotation = targetCameraRotation;
        if (cameraComponent != null)
        {
            if (cameraComponent.orthographic)
            {
                cameraComponent.orthographicSize = targetCameraSize;
            }
            else
            {
                cameraComponent.fieldOfView = targetCameraSize;
            }
        }

        // 显示 TimeText
        SetTimeTextVisibilityForActiveObjects();

        Debug.Log($"[Reposition] 重置完成 - {dynamicTotalRows}行 x {dynamicObjectsPerRow}列，摄像机已重置");


        ManipulationEventUtility.LogEvent("click_reposition", "true", cameraTransform: cameraTransform);
    }

    /// <summary>
    /// ✅ 根据物体数量计算最佳行列布局
    /// </summary>
    (int rows, int columns) CalculateOptimalLayout(int totalObjects)
    {
        if (totalObjects <= 0) return (1, 1);
        
        // ✅ 计算接近正方形的布局
        int columns = Mathf.CeilToInt(Mathf.Sqrt(totalObjects));
        int rows = Mathf.CeilToInt((float)totalObjects / columns);
        
        // ✅ 调整为更合理的比例（避免过于细长）
        while (columns > rows * 2 && columns > 1)
        {
            columns--;
            rows = Mathf.CeilToInt((float)totalObjects / columns);
        }
        
        Debug.Log($"[Reposition] 物体数量: {totalObjects} → 最佳布局: {rows}行 x {columns}列");
        
        return (rows, columns);
    }

    /// <summary>
    /// 为激活的物体设置 TimeText 显示
    /// </summary>
    void SetTimeTextVisibilityForActiveObjects()
    {
        if (parentObject == null) return;

        int childCount = parentObject.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            if (child.gameObject.activeInHierarchy)
            {
                Transform timeText = child.Find("TimeText");
                if (timeText != null)
                {
                    timeText.gameObject.SetActive(true);
                }
            }
        }
        
        Debug.Log($"[Reposition] TimeText visibility set for active objects");
    }

    void SetTimeTextGroupVisibility(bool visible)
    {
        if (timeTextGroup == null) return;
        timeTextGroup.SetActive(visible);
    }

    /// <summary>
    /// 清除快照
    /// </summary>
    public void ClearSnapshot()
    {
        hasSnapshot = false;
        snapshotModeName = "";
        Debug.Log("[Reposition] 快照已清除");
    }

    /// <summary>
    /// 检查是否有快照
    /// </summary>
    public bool HasSnapshot()
    {
        return hasSnapshot;
    }

    /// <summary>
    /// 获取当前快照的模式名称
    /// </summary>
    public string GetSnapshotModeName()
    {
        return snapshotModeName;
    }
}
