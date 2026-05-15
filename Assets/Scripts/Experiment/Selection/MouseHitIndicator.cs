using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
public class MouseHitIndicator : MonoBehaviour
{
    [Header("Indicator Settings")]
    public GameObject indicatorPrefab; // 指示器预制体
    public float offsetY = -2f;
    public float indicatorScale = 0.5f;
    
    [Header("SteppedArrangement Mode Settings")]
    public float rightOffset = 3f;  // ✅ 指示器在物体右侧的距离

    private GameObject currentIndicator;
    private Transform selectedObject;
    private Camera mainCamera;
    public AutoPlaySlider autoPlaySlider;

    void Start()
    {
        mainCamera = Camera.main;
        if(autoPlaySlider == null)
        {
            autoPlaySlider = GameObject.FindObjectOfType<AutoPlaySlider>();
        }
    }

    void Update()
    {
        // ✅ Animation 模式下直接禁用指示器
        if (IsInAutoPlayMode())
        {
            if (selectedObject != null)
            {
                DeselectObject();
            }
            return; // ✅ Animation 模式下直接返回，不处理鼠标点击
        }

        // ✅ 非 Animation 模式下处理鼠标点击
        if (Input.GetMouseButtonDown(0) && !IsPointerOverUI())
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                BoxCollider box = hit.collider as BoxCollider;
                if (box != null)
                {
                    SelectObject(box.transform);
                }
            }
            else
            {
                DeselectObject();
            }
        }

        UpdateIndicatorPosition();
    }

    bool IsPointerOverUI()
    {
        return EventSystem.current.IsPointerOverGameObject();
    }

    bool IsInAutoPlayMode()
    {
        if(autoPlaySlider == null) return false;
        return autoPlaySlider.IsPlaying();
    }

    void SelectObject(Transform obj)
    {
        if (selectedObject == obj && currentIndicator != null && currentIndicator.activeInHierarchy)
        {
            return; // 已经选中且指示器已激活
        }
        selectedObject = obj;
        ShowIndicator();
        //TextMeshProUGUI hint = GetComponentInChildren<TextMeshProUGUI>();
        ManipulationEventUtility.LogEvent("click_select", GetTextFromSelectedObject(selectedObject));

        Debug.Log("Selected Object: " + selectedObject.name);
    }
    private string GetTextFromSelectedObject(Transform selectedObj)
{
    if (selectedObj == null) return "";
    
    // 首先尝试查找TextMeshProUGUI（UI文字）
    TextMeshProUGUI uiText = selectedObj.GetComponentInChildren<TextMeshProUGUI>();
    if (uiText != null && !string.IsNullOrEmpty(uiText.text))
    {
        return uiText.text.Trim();
    }
    
    // 然后尝试查找TextMeshPro（3D文字）
    TextMeshPro worldText = selectedObj.GetComponentInChildren<TextMeshPro>();
    if (worldText != null && !string.IsNullOrEmpty(worldText.text))
    {
        return worldText.text.Trim();
    }
    
    // 最后尝试查找普通Text组件
    Text normalText = selectedObj.GetComponentInChildren<Text>();
    if (normalText != null && !string.IsNullOrEmpty(normalText.text))
    {
        return normalText.text.Trim();
    }
    
    // 如果都没找到，返回物体名称作为备选
    return selectedObj.name;
}

    void DeselectObject()
    {
        selectedObject = null;
        HideIndicator();
        Debug.Log("Deselected Object");
    }

    void ShowIndicator()
    {
        if (selectedObject == null || indicatorPrefab == null) return;
        if (currentIndicator == null)
        {
            currentIndicator = Instantiate(indicatorPrefab);
            currentIndicator.name = "SelectionIndicator";
        }
        currentIndicator.SetActive(true);
        currentIndicator.transform.localScale = Vector3.one * indicatorScale;
        UpdateIndicatorPosition();
    }

    void HideIndicator()
    {
        if (currentIndicator != null)
        {
            currentIndicator.SetActive(false);
        }
    }

    void UpdateIndicatorPosition()
    {
        if (selectedObject == null || currentIndicator == null || !currentIndicator.activeInHierarchy)
        {
            return;
        }

        Bounds bounds = GetObjectBounds(selectedObject);
        
        // ✅ 简单粗暴：直接放到物体右边
        Vector3 rightPosition = new Vector3(
            bounds.max.x + rightOffset,  // 物体右边
            bounds.center.y,             // 物体中心高度
            bounds.center.z              // 物体中心深度
        );
        
        currentIndicator.transform.position = rightPosition;

        // ✅ 直接使用正确的固定旋转
        currentIndicator.transform.rotation = Quaternion.Euler(0, 0, 0);
        
        // ✅ 删除或注释掉之前的复杂计算
        /*
        if (selectedObject != null)
        {
            Vector3 lookDirection = (bounds.center - rightPosition).normalized;
            Quaternion lookRotation = Quaternion.LookRotation(lookDirection);
            
            Vector3 eulerAngles = lookRotation.eulerAngles;
            eulerAngles.x -= 90f;
            eulerAngles.y += 180f;
            currentIndicator.transform.rotation = Quaternion.Euler(eulerAngles);
        }
        */
    }

    Bounds GetObjectBounds(Transform obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            return renderer.bounds;
        }
        BoxCollider boxCollider = obj.GetComponent<BoxCollider>();
        if (boxCollider != null)
        {
            Bounds bounds = new Bounds(obj.TransformPoint(boxCollider.center), Vector3.zero);
            bounds.size = Vector3.Scale(boxCollider.size, obj.lossyScale);
            return bounds;
        }
        // 默认边界
        return new Bounds(obj.position, Vector3.one);
    }

    public Transform GetSelectedObject()
    {
        return selectedObject;
    }

    void OnDestroy()
    {
        if (currentIndicator != null)
        {
            DestroyImmediate(currentIndicator);
        }
    }

    public void SetSelectedObject(Transform obj)
    {
        if(IsInAutoPlayMode())
        {
            DeselectObject();
            return;
        }
        if (obj != null)
        {
            SelectObject(obj);
        }
        else
        {
            DeselectObject();
        }
    }
}
