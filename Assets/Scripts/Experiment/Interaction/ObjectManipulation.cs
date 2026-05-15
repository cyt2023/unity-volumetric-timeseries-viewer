using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class ObjectManipulation : MonoBehaviour
{
    [Header("UI Elements")]
    public ControlPanel controlPanel;
    public TextMeshProUGUI hint; // 3D manipulation hint

    [Header("Control Buttons")]
    public Button frontBtn;
    public Button backBtn;
    public Button leftBtn;
    public Button rightBtn;
    [Header("Manipulation Settings")]
    public float scale_c = 1.1f; // scale coefficient
    public float rotate_c = 30f; // rotate coefficient
    public GameObject parentobj;
    [Header("Selection System")]
    public MouseHitIndicator mouseHitIndicator;

    private Transform selectedObject;
    void Start()
    {
        if(controlPanel == null)
            controlPanel = GameObject.FindObjectOfType<ControlPanel>();
        if (hint != null)
        {
            hint.gameObject.SetActive(false);
        }
        if (mouseHitIndicator == null)
        {
            mouseHitIndicator = GameObject.FindObjectOfType<MouseHitIndicator>();
        }
        // Add button listeners
        frontBtn.onClick.AddListener(() => OnFrontPressed());
        backBtn.onClick.AddListener(() => OnBackPressed());
        leftBtn.onClick.AddListener(() => OnLeftPressed());
        rightBtn.onClick.AddListener(() => OnRightPressed());
    }
    void OnFrontPressed()
    {
        ManipulationEventUtility.LogEvent("click_larger", "true");
        // ✅ 在 autoplay 状态下或非3D操作模式下，缩放所有物体
        if (IsInAutoPlayMode() || !controlPanel.Get3DManipulation())
        {
            ScaleAllObjects(scale_c);
            Debug.Log("[ObjectManipulation] Scaled all objects up (AutoPlay mode or All mode)");
        }
        else
        {
            Transform selectedObject = GetSelectedObject();
            if (selectedObject == null) return;
            selectedObject.localScale *= scale_c;
            Debug.Log("[ObjectManipulation] Scaled selected object up");
        }
    }
    void OnBackPressed()
    {
        ManipulationEventUtility.LogEvent("click_smaller", "true");
        // ✅ 在 autoplay 状态下或非3D操作模式下，缩放所有物体
        if (IsInAutoPlayMode() || !controlPanel.Get3DManipulation())
        {
            ScaleAllObjects(1f / scale_c);
            Debug.Log("[ObjectManipulation] Scaled all objects down (AutoPlay mode or All mode)");
        }
        else
        {
            Transform selectedObject = GetSelectedObject();
            if (selectedObject == null) return;
            selectedObject.localScale /= scale_c;
            if (selectedObject.localScale.x < 0.01f)
                selectedObject.localScale = Vector3.one * 0.01f;
            Debug.Log("[ObjectManipulation] Scaled selected object down");
        }
    }
    void ScaleAllObjects(float scaleFactor)
    {
        if (controlPanel == null) return;
        if (parentobj == null) return;
        
        bool isAutoPlay = IsInAutoPlayMode();
        Debug.Log($"[ObjectManipulation] ScaleAllObjects - AutoPlay: {isAutoPlay}, scaleFactor: {scaleFactor}");
        
        foreach (Transform child in parentobj.transform)
        {
            // ✅ 在 autoplay 状态下，操作所有物体（包括隐藏的）
            if (isAutoPlay || child.gameObject.activeInHierarchy)
            {
                Vector3 oldScale = child.localScale;
                child.localScale *= scaleFactor;
                
                if (child.localScale.x < 0.01f)
                    child.localScale = Vector3.one * 0.01f;
                    
                Debug.Log($"[ObjectManipulation] 缩放物体 {child.name}: {oldScale} -> {child.localScale}");
            }
        }
    }
    void OnLeftPressed()
    {
        ManipulationEventUtility.LogEvent("click_left", "true");
        // ✅ 在 autoplay 状态下或非3D操作模式下，旋转所有物体
        if (IsInAutoPlayMode() || !controlPanel.Get3DManipulation())
        {
            RotateAllObjects(-rotate_c);
            Debug.Log("[ObjectManipulation] Rotated all objects left (AutoPlay mode or All mode)");
        }
        else
        {
            Transform selectedObject = GetSelectedObject();
            if (selectedObject == null) return;
            selectedObject.Rotate(Vector3.up, -rotate_c, Space.Self);
            Debug.Log("[ObjectManipulation] Rotated selected object left");
        }
    }

    void OnRightPressed()
    {
        ManipulationEventUtility.LogEvent("click_right", "true");
        bool is3DMode = controlPanel.Get3DManipulation();
        bool isAutoPlay = IsInAutoPlayMode();
        Debug.Log($"[ObjectManipulation] 3D Manipulation 模式: {is3DMode}, AutoPlay 状态: {isAutoPlay}");
        
        // ✅ 在 autoplay 状态下或非3D操作模式下，旋转所有物体
        if (IsInAutoPlayMode() || !controlPanel.Get3DManipulation())
        {
            RotateAllObjects(rotate_c);
            Debug.Log("[ObjectManipulation] Rotated all objects right (AutoPlay mode or All mode)");
        }
        else
        {
            Transform selectedObject = GetSelectedObject();
            if (selectedObject == null) return;
            selectedObject.Rotate(Vector3.up, rotate_c, Space.Self);
            Debug.Log("[ObjectManipulation] Rotated selected object right");
        }
    }
    void RotateAllObjects(float angles)
    {
        if (controlPanel == null) return;
        if (parentobj == null) return;
        
        bool isAutoPlay = IsInAutoPlayMode();
        Debug.Log($"[ObjectManipulation] RotateAllObjects - AutoPlay: {isAutoPlay}, angles: {angles}");
        
        foreach (Transform child in parentobj.transform)
        {
            // ✅ 在 autoplay 状态下，操作所有物体（包括隐藏的）
            if (isAutoPlay || child.gameObject.activeInHierarchy)
            {
                Vector3 oldRotation = child.eulerAngles;
                child.Rotate(Vector3.up, angles, Space.Self);
                Debug.Log($"[ObjectManipulation] 旋转物体 {child.name}: {oldRotation} -> {child.eulerAngles}");
            }
        }
    }
    void Update()
    {
        bool shouldShowHint = controlPanel.Get3DManipulation() && !IsInAutoPlayMode();
        if (shouldShowHint && !hint.gameObject.activeInHierarchy)
        {
            hint.gameObject.SetActive(true);
        }
        else if (!shouldShowHint && hint.gameObject.activeInHierarchy)
        {
            hint.gameObject.SetActive(false);
        }
    }
    bool IsInAutoPlayMode()
    {
        if (mouseHitIndicator == null || mouseHitIndicator.autoPlaySlider == null) return false;
        return mouseHitIndicator.autoPlaySlider.IsPlaying();
    }
    public Transform GetSelectedObject()
    {
        if (mouseHitIndicator == null) return null;
        return mouseHitIndicator.GetSelectedObject();
    }
    public bool HasSelectedObject()
    {
        return GetSelectedObject() != null;
    }
        public bool CanManipulate()
    {
        return controlPanel.Get3DManipulation() && 
               !IsInAutoPlayMode() && 
               HasSelectedObject();
    }
}
