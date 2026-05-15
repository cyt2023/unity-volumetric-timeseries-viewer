using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
public class AutoPlaySlider : MonoBehaviour
{
    [Header("UI Elements")]
    public Button autoPlayButton;       // �� Inspector ����ק AutoPlay ��ť
    public Button pauseButton;          // ���� Pause ��ť
    public RangeSlider timeRangeSlider; // ����ʱ�䷶Χ

    [Header("Objects Settings")]
    public Transform parentObject;      // ��Ҫ�����ʾ�ĸ�����
    public float interval = 0.5f;       // ÿ��������ʾ�ļ������
    public bool loop = true;            // �Ƿ�ѭ������

    [Header("Position Management")]
    public bool resetToOriginalPositions = true;  // 是否重置到原始位置
    [Header("TimeText Controll")]
    public bool hideTimeTextDuringAnimation = true;

    public GameObject timeTextGroup;
    private Coroutine playRoutine;
    private bool isPaused = false;      // �Ƿ���ͣ
    private int currentIndex = -1;      // ��ǰ��ʾ������
    private Vector3[] originalPositions;
    private Quaternion[] originalRotations;
    private bool positionsStored = false;

    void Start()
    {
        if (autoPlayButton != null)
            autoPlayButton.onClick.AddListener(OnAutoPlayClicked);

        if (pauseButton != null)
            pauseButton.onClick.AddListener(OnPauseClicked);
        StoreOriginalPositions();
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
        for(int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            Transform timeText = child.Find("TimeText");
            if (timeText != null)
            {
                timeText.gameObject.SetActive(visible);
            }
        }
    }
    public void StopAutoPlay()
    {
        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
            playRoutine = null;
        }
        // ֹͣʱ�����ֵ�ǰ��ʾ���Ǹ� object����������
        SetTimeTextGroupVisibility(false);
        currentIndex = -1;
        isPaused = false;
    }
    public bool IsPlaying()
    {
        return playRoutine != null && !isPaused;
    }
    void StoreOriginalPositions()
    {
        if (parentObject == null) return;

        int childCount = parentObject.childCount;
        originalPositions = new Vector3[childCount];
        originalRotations = new Quaternion[childCount];

        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            originalPositions[i] = child.position;
            originalRotations[i] = child.rotation;
        }
        positionsStored = true;
    }
    void ResetToOriginalPositions()
    {
        if (parentObject == null || !positionsStored) return;

        int childCount = parentObject.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            child.position = originalPositions[i];
            child.rotation = originalRotations[i];
        }
    }
    void RepositionObjectsForAnimation()
    {
        int childCount = parentObject.childCount;
        if (childCount == 0) return;

        // ✅ 定义一个固定的世界坐标位置用于动画播放
        Vector3 animationPosition = new Vector3(0, 0, 0); // 你可以调整这个位置
        
        // ✅ 将所有物体移动到这个统一位置并隐藏
        for (int i = 0; i < childCount; i++)
        {
            Transform child = parentObject.GetChild(i);
            

           // child.position = animationPosition;
            

           // child.rotation = Quaternion.identity;
            
            child.gameObject.SetActive(false);
        }
        
        Debug.Log($"[AutoPlaySlider] Objects repositioned to fixed animation position (all hidden)");
    }

    public void OnAutoPlayClicked()
    {
        if (parentObject == null || timeRangeSlider == null)
        {
            Debug.LogWarning("ȱ�� parentObject �� timeRangeSlider��");
            return;
        }

        // ͣ��֮ǰ��Э��
        if (playRoutine != null)
            StopCoroutine(playRoutine);

        // ✅ 不移动物体位置，只准备动画状态
        RepositionObjectsForAnimation();
        
        if (hideTimeTextDuringAnimation)
        {
            SetTimeTextVisibility(false);
        }
        SetTimeTextGroupVisibility(true);
        isPaused = false;
        ManipulationEventUtility.LogEvent("click_animation", "true");
        playRoutine = StartCoroutine(PlayObjectsInRange());
    }
    void OnPauseClicked()
    {
        if (playRoutine == null) return;
        isPaused = !isPaused; // 切换暂停状态
        string activeObjectId = GetCurrentActiveObjectId();
        //Debug.Log("Pause state: " + isPaused);
        string eventName = isPaused ? "click_pause" : "click_play";
        string actionValue = GetCurrentActiveObjectId();
        ManipulationEventUtility.LogEvent(eventName, actionValue);
        if (isPaused)
        {
            // ��ͣʱ�����ֵ�ǰ��ʾ���Ǹ� object����������
            int childCount = parentObject.childCount;
            for (int i = 0; i < childCount; i++)
            {
                parentObject.GetChild(i).gameObject.SetActive(i == currentIndex);
            }
    
        }
        else
        {
            if (hideTimeTextDuringAnimation)
            {
                SetTimeTextVisibility(false);
            }
            SetTimeTextGroupVisibility(true);
        }
    }
    private string GetCurrentActiveObjectId()
{
    if (parentObject == null || currentIndex < 0)
    {
        return "";
    }

    if (currentIndex < parentObject.childCount)
    {
        GameObject currentObj = parentObject.GetChild(currentIndex).gameObject;
        
        // ✅ 尝试多种Text组件类型
        TextMeshProUGUI textMeshProUGUI = currentObj.GetComponentInChildren<TextMeshProUGUI>(true);
        if (textMeshProUGUI != null && !string.IsNullOrEmpty(textMeshProUGUI.text))
        {
            return textMeshProUGUI.text.Trim();
        }
        TextMeshPro textMeshPro = currentObj.GetComponentInChildren<TextMeshPro>(true);
        if (textMeshPro != null && !string.IsNullOrEmpty(textMeshPro.text))
        {
            return textMeshPro.text.Trim();
        }
        
        
        // 3. 尝试普通Text
        Text normalText = currentObj.GetComponentInChildren<Text>(true);
        if (normalText != null && !string.IsNullOrEmpty(normalText.text))
        {
            return normalText.text.Trim();
        }
        
        // 4. 如果都没有，返回物体名称
        Debug.Log($"[AutoPlaySlider] 物体 {currentObj.name} 没有找到任何Text组件，使用物体名称");
        return currentObj.name;
    }
    
    return "";
}

    IEnumerator PlayObjectsInRange()
    {
        int childCount = parentObject.childCount;
        if (childCount == 0) yield break;

        float v1 = timeRangeSlider.GetClamp01Value1();
        float v2 = timeRangeSlider.GetClamp01Value2();

        Debug.Log($"[AutoPlaySlider] TimeRangeSlider values: v1={v1}, v2={v2}");
        Debug.Log($"[AutoPlaySlider] Child count: {childCount}");

        int startIndex = Mathf.FloorToInt(v1 * childCount);
        int endIndex = Mathf.CeilToInt(v2 * childCount);

        startIndex = Mathf.Clamp(startIndex, 0, childCount - 1);
        endIndex = Mathf.Clamp(endIndex, 0, childCount);

        Debug.Log($"[AutoPlaySlider] startIndex={startIndex}, endIndex={endIndex}");

        int activeCount = endIndex - startIndex;
        if (activeCount <= 0)
        {
            SetTimeTextGroupVisibility(false);
            yield break;
        }

        do
        {
            for (int i = 0; i < activeCount; i++)
            {
                while (isPaused) yield return null;

                currentIndex = startIndex + i;
                Debug.Log($"[AutoPlaySlider] 当前显示物体索引: {currentIndex}");

                // 隐藏所有物体
                for (int j = 0; j < childCount; j++)
                {
                    parentObject.GetChild(j).gameObject.SetActive(false);
                }

                // 显示当前物体
                if (currentIndex >= 0 && currentIndex < childCount)
                {
                    parentObject.GetChild(currentIndex).gameObject.SetActive(true);
                    Debug.Log($"[AutoPlaySlider] 激活物体 {currentIndex}");
                }
                else
                {
                    Debug.LogError($"[AutoPlaySlider] 索引越界: {currentIndex}, childCount: {childCount}");
                }

                yield return new WaitForSeconds(interval);
            }

        } while (loop);

        SetTimeTextGroupVisibility(false);
        playRoutine = null;

    }
    public void UpdateStoredPositions()
    {
        StoreOriginalPositions();
    }

    /// <summary>
    /// 内部启动方法 - 不记录日志（供 Reposition 调用）
    /// </summary>
    public void StartAutoPlayInternal()
    {
        if (parentObject == null || timeRangeSlider == null)
        {
            Debug.LogWarning("缺少 parentObject 或 timeRangeSlider！");
            return;
        }

        // 停止之前的协程
        if (playRoutine != null)
            StopCoroutine(playRoutine);

        // 准备动画状态（不记录日志）
        RepositionObjectsForAnimation();
        
        if (hideTimeTextDuringAnimation)
        {
            SetTimeTextVisibility(false);
        }
        SetTimeTextGroupVisibility(true);
        isPaused = false;
        
        Debug.Log("[AutoPlaySlider] 内部启动 AutoPlay（不记录日志）");
        
        playRoutine = StartCoroutine(PlayObjectsInRange());
    }
}
