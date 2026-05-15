using UnityEngine;
using UnityEngine.UI;
using TMPro;  // �� TMP ��Ҫ����
using UnityEngine.EventSystems;

public class RangeSlider : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform handle1;
    public RectTransform handle2;
    public RectTransform fill;
    public RectTransform background;
    public TMP_InputField inputField1; 
    public TMP_InputField inputField2;  

    [Header("Range Settings")]
    public float minValue = 0f;
    public float maxValue = 1f;
    //[Range(0f, 1f)] public float value1 = 0.0f;
    //[Range(0f, 1f)] public float value2 = 1.0f;
    private float value1 = 0.0f;
    private float value2 = 1.0f;

    private float backgroundWidth;

    private float lastValue1 = -1f;  
    private float lastValue2 = -1f;
    private bool isTimeRangeSlider = false; // 标记是否为 TimeRangeSlider

    void Start()
    {
        backgroundWidth = background.rect.width;

        value1 = minValue;
        value2 = maxValue;

        // ��ʼ��λ��
        UpdateHandlePositions();
        UpdateFill();
        UpdateInputFields();

        // ��������
        inputField1.onEndEdit.AddListener(OnInput1Changed);
        inputField2.onEndEdit.AddListener(OnInput2Changed);

        // ��handler������ק���
        AddDragHandler(handle1, true);
        AddDragHandler(handle2, false);

        // ✅ 检查当前对象是否为 TimeRangeSlider
        isTimeRangeSlider = gameObject.name == "TimeRangeSlider";
        
        // 初始化记录值
        lastValue1 = value1;
        lastValue2 = value2;
        
        Debug.Log($"[RangeSlider] {gameObject.name} 初始化，isTimeRangeSlider: {isTimeRangeSlider}");
    }

    void Update()
    {
        UpdateFill();
        UpdateInputFields();

        // ✅ 只有 TimeRangeSlider 才记录日志，且值发生变化时
        if (isTimeRangeSlider && (Mathf.Abs(value1 - lastValue1) > 0.001f || Mathf.Abs(value2 - lastValue2) > 0.001f))
        {
            LogTimeRangeSliderChange();
            lastValue1 = value1;
            lastValue2 = value2;
        }
    }

    void UpdateHandlePositions()
    {
        float pos1 = Mathf.Lerp(0, backgroundWidth, (value1 - minValue) / (maxValue - minValue));
        float pos2 = Mathf.Lerp(0, backgroundWidth, (value2 - minValue) / (maxValue - minValue));

        handle1.anchoredPosition = new Vector2(pos1, handle1.anchoredPosition.y);
        handle2.anchoredPosition = new Vector2(pos2, handle2.anchoredPosition.y);
    }

    void UpdateFill()
    {
        float x1 = Mathf.Min(handle1.anchoredPosition.x, handle2.anchoredPosition.x);
        float x2 = Mathf.Max(handle1.anchoredPosition.x, handle2.anchoredPosition.x);

        fill.anchoredPosition = new Vector2((x1 + x2) / 2f, fill.anchoredPosition.y);
        fill.sizeDelta = new Vector2(x2 - x1, fill.sizeDelta.y);
    }

    void UpdateInputFields()
    {
        inputField1.text = value1.ToString("F2");
        inputField2.text = value2.ToString("F2");
    }

    void OnInput1Changed(string text)
    {
        if (float.TryParse(text, out float newVal))
        {
            value1 = Mathf.Clamp(newVal, minValue, value2);
            UpdateHandlePositions();
        }
    }

    void OnInput2Changed(string text)
    {
        if (float.TryParse(text, out float newVal))
        {
            value2 = Mathf.Clamp(newVal, value1, maxValue);
            UpdateHandlePositions();
        }
    }

    // === ������֧������϶� ===
    void AddDragHandler(RectTransform handle, bool isHandle1)
    {
        EventTrigger trigger = handle.gameObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = handle.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry dragEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.Drag
        };

        dragEntry.callback.AddListener((data) =>
        {
            OnHandleDrag(handle, isHandle1, (PointerEventData)data);
        });

        trigger.triggers.Add(dragEntry);
    }

    void OnHandleDrag(RectTransform handle, bool isHandle1, PointerEventData data)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, data.position, data.pressEventCamera, out localPoint);

        // �������꣺��pivot�����ĵ����תΪ0~backgroundwidth
        float normalizedX = Mathf.Clamp01((localPoint.x + backgroundWidth * 0.5f) / backgroundWidth);

        // ���� value
        float newValue = Mathf.Lerp(minValue, maxValue, normalizedX);

        if (isHandle1)
        {
            value1 = Mathf.Clamp(newValue, minValue, value2); // ��֤ value1 �� value2
            Debug.Log($"[RangeSlider] 拖动 Handle1: value1={value1}"); // ✅ 添加调试
        }
        else
        {
            value2 = Mathf.Clamp(newValue, value1, maxValue); // ��֤ value2 �� value1
             Debug.Log($"[RangeSlider] 拖动 Handle2: value2={value2}"); // ✅ 添加调试
        }

        UpdateHandlePositions();
    }

    /// <summary>
    /// ✅ 记录 TimeRangeSlider 变化的日志
    /// </summary>
    void LogTimeRangeSliderChange()
    {
        // 记录两个值
        Vector2 values = new Vector2(value1, value2);
        string actionValue = values.ToString();

        int logCounter = ManipulationEventUtility.LogEvent(
            "slide_time",
            actionValue,
            actionValueType: "range_slider",
            targetObjId: "TimeRangeSlider");

        Debug.Log($"[RangeSlider] TimeRangeSlider 变化记录: {logCounter}, values: {actionValue}");
    }

    // ===============================
    // �ṩ���ⲿ���õ� API
    // ===============================

    public void SetValue1(float newVal)
    {
        value1 = Mathf.Clamp(newVal, minValue, value2);
        UpdateHandlePositions();
        UpdateFill();
        UpdateInputFields();
    }

    public void SetValue2(float newVal)
    {
        value2 = Mathf.Clamp(newVal, value1, maxValue);
        UpdateHandlePositions();
        UpdateFill();
        UpdateInputFields();
    }

    public void SetRange(float newVal1, float newVal2)
    {
        value1 = Mathf.Clamp(newVal1, minValue, newVal2);
        value2 = Mathf.Clamp(newVal2, value1, maxValue);
        UpdateHandlePositions();
        UpdateFill();
        UpdateInputFields();
    }

    public float GetValue1()
    {
        return value1;
    }

    public float GetValue2()
    {
        return value2;
    }

    public float GetRange()
    {
        return value2 - value1;
    }

    public float GetClamp01Value1()
    {
        float result = (value1 - minValue) / (maxValue - minValue);
        Debug.Log($"[RangeSlider] GetClamp01Value1: value1={value1}, minValue={minValue}, maxValue={maxValue}, result={result}");
        return result;
    }

    public float GetClamp01Value2()
    {
        float result = (value2 - minValue) / (maxValue - minValue);
        Debug.Log($"[RangeSlider] GetClamp01Value2: value2={value2}, minValue={minValue}, maxValue={maxValue}, result={result}");
        return result;
    }
}
