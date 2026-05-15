using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIClickDebugger : MonoBehaviour
{
    public GraphicRaycaster raycaster;   // 需要检测的 Canvas 上的 GraphicRaycaster
    public EventSystem eventSystem;      // 场景里的 EventSystem

    private PointerEventData pointerEventData;
    private List<RaycastResult> results;

    void Start()
    {
        if (raycaster == null)
            raycaster = FindObjectOfType<GraphicRaycaster>();

        if (eventSystem == null)
            eventSystem = FindObjectOfType<EventSystem>();

        results = new List<RaycastResult>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 左键点击
        {
            pointerEventData = new PointerEventData(eventSystem);
            pointerEventData.position = Input.mousePosition;

            results.Clear();
            raycaster.Raycast(pointerEventData, results);

            Debug.Log($"点击位置: {pointerEventData.position}, 命中对象数量: {results.Count}");

            foreach (RaycastResult result in results)
            {
                Debug.Log("命中对象: " + result.gameObject.name + " (Layer: " + LayerMask.LayerToName(result.gameObject.layer) + ")");
            }

            if (results.Count == 0)
            {
                Debug.Log("⚠️ 没有命中任何 UI 元素，可能被透明 Image 挡住或 RectTransform 区域错位。");
            }
        }
    }
}
