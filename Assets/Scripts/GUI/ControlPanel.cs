using AxisController;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
//using UnityEditor.IMGUI.Controls;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityVolumeRendering;
using System;
public class ControlPanel : MonoBehaviour
{
    public GameObject displayBtn;
    public Button closeButton;
    public Slider isosurfaceSlider;
    public Slider lightIntensitySlider;
    public Slider thresholdSlider;
    public Slider opacitySlider;
    public Slider timeRangeSlider;
    public Toggle renderModeToogle;
    public TClipper tClipper;
    public Slider clippingPlaneSlider; // new one
    public Toggle ManipulationToggle; // enable basic 3D manipulation

    private VolumeControllerObject volControllerObj;
    private AxisContainer axisContainer;
    private TMP_InputField opacityText;
    private TMP_InputField thresholdText;
    private TMP_InputField isosurfaceText;
    private TMP_InputField lightIntensityText;
    private TMP_InputField timeText; // new one
    private TMP_InputField clippingText;

    private GameObject volumeController;
    private VolumeRenderedObject[] volumeObjects;

    private float threshold;
    private float opacity;
    private float isosurfaceVal;
    private float lightIntensity;
    private bool isMouseInside = true;

    // reposition
    public Transform sceneAll;       // ��������Ҫ�Ų�������
    public Camera mainCam;           // �����
    public float distance = 2.0f;    // ��������ľ���
    public float arcAngle = 90.0f;   // ��Բ�Ƕȷ�Χ
    public float heightOffset = 0.0f; // �߶�ƫ��
    public float moveDuration = 0.5f; // ƽ���ƶ�ʱ��
    [Header("Original States")]
    public bool storeOriginalStates = true;

    // 存储原始状态的变量
    private Vector3[] originalPositions;
    private Quaternion[] originalRotations;
    private Vector3[] originalScales;
    private Vector3 originalCameraPosition;
    private Quaternion originalCameraRotation;
    private bool originalStatesStored = false;
    // Start is called before the first frame update
    void Start()
    {
        volControllerObj = FindObjectOfType<VolumeControllerObject>();
        opacityText = opacitySlider.GetComponentInChildren<TMP_InputField>();
        thresholdText = thresholdSlider.GetComponentInChildren<TMP_InputField>();
        isosurfaceText = isosurfaceSlider.GetComponentInChildren<TMP_InputField>();
        lightIntensityText = lightIntensitySlider.GetComponentInChildren<TMP_InputField>();
        timeText = timeRangeSlider.GetComponentInChildren<TMP_InputField>();
        clippingText = clippingPlaneSlider.GetComponentInChildren<TMP_InputField>();

        tClipper = FindObjectOfType<TClipper>();
        axisContainer = FindObjectOfType<AxisContainer>();

        // resetAll();

        // Don't force render mode on startup - let the objects keep their saved state
        // OnSetRenderMode(false);

        gameObject.SetActive(false);
        if (storeOriginalStates)
        {
            StoreOriginalStates();
        }
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(OnCloseButtonClicked);
        }
        
        // Connect the render mode toggle
        if (renderModeToogle != null)
        {
            renderModeToogle.onValueChanged.AddListener((value) => OnSetRenderMode(value));
        }
    }
    void StoreOriginalStates()
    {
        if (sceneAll == null || mainCam == null) return;
        originalCameraPosition = mainCam.transform.position;
        originalCameraRotation = mainCam.transform.rotation;
        int childCount = volControllerObj.transform.childCount;
        originalPositions = new Vector3[childCount];
        originalRotations = new Quaternion[childCount];
        originalScales = new Vector3[childCount];

        for (int i = 0; i < childCount; i++)
        {
            Transform child = volControllerObj.transform.GetChild(i);
            originalPositions[i] = child.position;
            originalRotations[i] = child.rotation;
            originalScales[i] = child.localScale;
        }
        originalStatesStored = true;
    }
    // Update is called once per frame
    /*void Update()
    {
        if (!isMouseInside && Input.GetMouseButtonDown(0))
        {
            gameObject.SetActive(false);
            displayBtn.SetActive(true);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isMouseInside = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMouseInside = false;
        //RuntimeTransferFunctionEditor.ShowWindow(volControllerObj);
    }
*/
    public void OnCloseButtonClicked()
    {
        gameObject.SetActive(false);
        displayBtn.SetActive(true);
    }
    public void SetOpacity(float value)
    {
        volControllerObj.SetOpacity(value);
        opacity = value;

        opacityText.text = Mathf.Floor(value * 100).ToString();
        opacitySlider.SetValueWithoutNotify(value);
    }

    public void SetThreshold(float value)
    {
        Vector2 visibilityWindow = volControllerObj.GetVisibilityWindow();
        visibilityWindow.x = value;
        volControllerObj.SetVisibilityWindow(visibilityWindow);
        threshold = value;

        thresholdText.text = Mathf.Floor(value * 500).ToString();
        thresholdSlider.SetValueWithoutNotify(value);
    }

    public void SetIsosurfaceVal(float value)
    {
        Debug.Log("SetIsosurfaceVal: " + value);
        isosurfaceVal = value;

        // 1. 记录原始 active 状态
        volumeController = GameObject.Find("VolumeController");
        int childCount = volumeController.transform.childCount;
        bool[] originalActiveStates = new bool[childCount];
        for (int i = 0; i < childCount; i++)
        {
            Transform child = volumeController.transform.GetChild(i);
            originalActiveStates[i] = child.gameObject.activeSelf;
            child.gameObject.SetActive(true); // 临时激活
        }

        // 2. 更新等值面
        volControllerObj.SetIsosurfaceValue(value);
        isosurfaceSlider.SetValueWithoutNotify(value);
        isosurfaceText.text = Mathf.Floor(value * 11).ToString();
        OnSetRenderMode(true); // 自动设置为Isosurface Rendering
        ManipulationEventUtility.LogEvent("slide_isosurface", value.ToString(), cameraTransform: mainCam.transform);
        // 3. 强制更新所有材质属性
        volControllerObj.UpdateMaterialProperties();

        // 4. 恢复原始 active 状态
        for (int i = 0; i < childCount; i++)
        {
            Transform child = volumeController.transform.GetChild(i);
            child.gameObject.SetActive(originalActiveStates[i]);
        }

        StartCoroutine(VerifyMaterialProperties(value));
    }
IEnumerator VerifyMaterialProperties(float expectedValue)
{
    yield return null; // 等待一帧
    
    volumeController = GameObject.Find("VolumeController");
    for (int i = 0; i < volumeController.transform.childCount; i++)
    {
        Transform child = volumeController.transform.GetChild(i);
        //if (!child.gameObject.activeSelf) continue;
        
        VolumeRenderedObject vro = child.GetComponent<VolumeRenderedObject>();
        if (vro != null && vro.meshRenderer != null)
        {
            Material mat = vro.meshRenderer.sharedMaterial;
            if (mat != null)
            {
                bool modeSurf = mat.IsKeywordEnabled("MODE_SURF");
                bool modeDvr = mat.IsKeywordEnabled("MODE_DVR");
                float isosurfaceVal = mat.GetFloat("_IsosurfaceVal");
                
                Debug.Log($"物体 {i} - MODE_SURF: {modeSurf}, MODE_DVR: {modeDvr}, _IsosurfaceVal: {isosurfaceVal}");
                
                if (!modeSurf || modeDvr || Mathf.Abs(isosurfaceVal - expectedValue) > 0.01f)
                {
                    Debug.Log($"物体 {i} 的材质属性不正确！");
                    
                    // ✅ 强制设置正确的材质属性
                    mat.DisableKeyword("MODE_DVR");
                    mat.DisableKeyword("MODE_MIP");
                    mat.EnableKeyword("MODE_SURF");
                    mat.SetFloat("_IsosurfaceVal", expectedValue);
                    Debug.Log($"已强制修正物体 {i} 的材质属性");
                }
            }
        }
    }
}
    public void SetLightIntensity(float value)
    {
        lightIntensity = value;
        volControllerObj.SetLightIntensity(value);

        lightIntensitySlider.SetValueWithoutNotify(value);
        lightIntensityText.text = value.ToString();

    }

    public void SetTimeRange(float value)
    {
        // tClipper.setClipWindowByFloat(value);

        // new one
        timeText.text = Mathf.Floor(value * 7 + 9).ToString();
        timeRangeSlider.SetValueWithoutNotify(value);
    }

    //  ��Ҫһ��˫��󶨣��ж�timeRange��ǰ��ֵ
    public void updateTimeRangeSlide(float value)
    {
        timeRangeSlider.value = value;
    }

    public float getTimeSliderValue()
    {
        return timeRangeSlider.value;
    }

    //  ����TimeRangeSlider����ֵ
    public void updateTimeRangeMinMaxVal(float min, float max)
    {
        timeRangeSlider.minValue = min;
        timeRangeSlider.maxValue = max;
    }

    public void SetClippingPlane(float value)
    {
        // 
        clippingText.text = Mathf.Floor(value * 4).ToString();
        clippingPlaneSlider.SetValueWithoutNotify(value);
    }

    public float GetClippingPlaneSliderValue()
    {
        return clippingPlaneSlider.value;
    }

    public void OnInputOpacityChanged(string value)
    {
        float opacity = float.Parse(value) / 100;
        opacity = Mathf.Clamp(opacity, 0, 1);
        SetOpacity(opacity);
    }

    public void OnInputThresholdChanged(string value)
    {
        float threshold = float.Parse(value) / 500;
        threshold = Mathf.Clamp(threshold, 0, 1);
        SetThreshold(threshold);
    }

    public void OnInputLightIntensityChanged(string value)
    {
        float lightIntensity = float.Parse(value);
        lightIntensity = Mathf.Clamp(lightIntensity, 0, 1);
        SetLightIntensity(lightIntensity);
    }

    public void OnInputIsosurfaceValChanged(string value)
    {
        float isosurfaceVal = float.Parse(value) / 500;
        isosurfaceVal = Mathf.Clamp(isosurfaceVal, 0, 1);
        SetIsosurfaceVal(isosurfaceVal);
    }

    public bool Get3DManipulation()
    {
        //Debug.Log("Get3DManipulation: " + ManipulationToggle.isOn);
        bool isOn = ManipulationToggle.isOn;
        string actionValue = isOn ? "single_object" : "all_objects"; // ✅ 明确表示操作模式

        Debug.Log($"[ControlPanel] 3D Manipulation 模式切换: {actionValue}");
        ManipulationEventUtility.LogEvent("toggle_3Dmanipulation", actionValue, cameraTransform: mainCam.transform);
        
        return isOn;
    }

    /*public void OnSetRenderMode()
    {
        UnityVolumeRendering.RenderMode oldRenderMode = volControllerObj.GetRenderMode();
        Debug.Log(oldRenderMode);
        UnityVolumeRendering.RenderMode newRenderMode = oldRenderMode == UnityVolumeRendering.RenderMode.DirectVolumeRendering ?
                                                                        UnityVolumeRendering.RenderMode.IsosurfaceRendering
                                                                        : UnityVolumeRendering.RenderMode.DirectVolumeRendering;
        volControllerObj.SetRenderMode(newRenderMode);
        SetOpacity(opacity);
        SetThreshold(threshold);
    }*/

    public void OnSetRenderMode(bool isSurfaceRendering)
    {
    volumeController = GameObject.Find("VolumeController");
    volumeObjects = volumeController.GetComponentsInChildren<VolumeRenderedObject>(true);
    Debug.Log($"找到 {volumeObjects.Length} 个 VolumeRenderedObject (包含 inactive)");
        if (volControllerObj != null)
    {
        if (isSurfaceRendering)
        {
            volControllerObj.SetRenderMode(UnityVolumeRendering.RenderMode.IsosurfaceRendering);
            Debug.Log("VolumeControllerObject 设置为 IsosurfaceRendering");
        }
        else
        {
            volControllerObj.SetRenderMode(UnityVolumeRendering.RenderMode.DirectVolumeRendering);
            Debug.Log("VolumeControllerObject 设置为 DirectVolumeRendering");
        }
    }
    foreach (var obj in volumeObjects)
    {
            if (isSurfaceRendering)
            {
                obj.SetRenderMode(UnityVolumeRendering.RenderMode.IsosurfaceRendering);
                Debug.Log("Set to IsosurfaceRendering");
        }
            else
            {
                obj.SetRenderMode(UnityVolumeRendering.RenderMode.DirectVolumeRendering);
            }
    }
    }

    public void resetAll()
    {
        //tClipper.resetAll();
        volControllerObj.SetHighlightPosition(new Vector2(0.5f, 0.5f));
        volControllerObj.SetHighlightRadius(1.0f);
        if (volControllerObj.GetRenderMode() == UnityVolumeRendering.RenderMode.DirectVolumeRendering)
        {
            Debug.Log(1111);
            OnSetRenderMode(false); // modified
            renderModeToogle.SetIsOnWithoutNotify(false);
        }
        SetOpacity(0.5f);
        SetThreshold(0.35f);
        SetLightIntensity(0.5f);
        SetIsosurfaceVal(0.5f);

        // axisContainer.resetAxis();
    }

    public void RepositionObjects()
    {
        StartCoroutine(RepositionObjectsSmooth());
    }
    IEnumerator RepositionObjectsSmooth()
    {
        if (!originalStatesStored)
            yield break;
        Debug.Log("RepositionObjectsSmooth");
        var AutoPlaySlider = FindObjectOfType<AutoPlaySlider>();
        if (AutoPlaySlider != null)
        {
            AutoPlaySlider.StopAutoPlay();
        }
        int childCount = volControllerObj.transform.childCount;
        Vector3[] currentPositions = new Vector3[childCount];
        Quaternion[] currentRotations = new Quaternion[childCount];
        Vector3[] currentScales = new Vector3[childCount];
        for (int i = 0; i < childCount; i++)
        {
            Transform child = volControllerObj.transform.GetChild(i);
            currentPositions[i] = child.position;
            currentRotations[i] = child.rotation;
            currentScales[i] = child.localScale;
        }
        Vector3 currentCameraPosition = Camera.main.transform.position;
        Quaternion currentCameraRotation = Camera.main.transform.rotation;
        for (int i = 0; i < childCount; i++)
        {
            volControllerObj.transform.GetChild(i).gameObject.SetActive(true);
        }
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);

            // 平滑移动物体到原始状态
            for (int i = 0; i < childCount; i++)
            {
                if (i < originalPositions.Length)
                {
                    Transform child = volControllerObj.transform.GetChild(i);
                    child.position = Vector3.Lerp(currentPositions[i], originalPositions[i], t);
                    child.rotation = Quaternion.Slerp(currentRotations[i], originalRotations[i], t);
                    child.localScale = Vector3.Lerp(currentScales[i], originalScales[i], t);
                }
            }

            // 平滑移动摄像机到原始状态
            Camera.main.transform.position = Vector3.Lerp(currentCameraPosition, originalCameraPosition, t);
            Camera.main.transform.rotation = Quaternion.Slerp(currentCameraRotation, originalCameraRotation, t);

            yield return null;
        }
        // 5. 确保最终状态完全正确
        for (int i = 0; i < childCount; i++)
        {
            if (i < originalPositions.Length)
            {
                Transform child = volControllerObj.transform.GetChild(i);
                child.position = originalPositions[i];
                child.rotation = originalRotations[i];
                child.localScale = originalScales[i];
            }
        }

        Camera.main.transform.position = originalCameraPosition;
        Camera.main.transform.rotation = originalCameraRotation;
        Debug.Log("[ControlPanel] 重置到原始状态完成");
    }
}
