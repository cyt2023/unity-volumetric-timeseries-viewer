using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityVolumeRendering;
public class ClippingPlane : MonoBehaviour
{
    private VolumeControllerObject volumeController;
    private Vector2 lastXRange, lastYRange, lastZRange;
    private Transform cameraTransform => Camera.main.transform;
    public RangeSlider XPlane;
    public RangeSlider YPlane;
    public RangeSlider ZPlane;

    // Start is called before the first frame update
    void Start()
    {
        volumeController = GameObject.FindObjectOfType<VolumeControllerObject>();
        
        if (volumeController == null)
        {
            Debug.LogError("[ClippingPlane] 未找到 VolumeControllerObject！");
            return;
        }
        
        // 初始化上次的值
        lastXRange = new Vector2(XPlane.GetValue1(), XPlane.GetValue2());
        lastYRange = new Vector2(YPlane.GetValue1(), YPlane.GetValue2());
        lastZRange = new Vector2(ZPlane.GetValue1(), ZPlane.GetValue2());
        
        Debug.Log("[ClippingPlane] 初始化完成");
    }

    void Update()
    {
        if (volumeController == null) return;
        
        Vector2 xRange = new Vector2(XPlane.GetValue1(), XPlane.GetValue2());
        Vector2 yRange = new Vector2(YPlane.GetValue1(), YPlane.GetValue2());
        Vector2 zRange = new Vector2(ZPlane.GetValue1(), ZPlane.GetValue2());
        
        // ✅ 只在值真正变化时才更新
        bool hasChanged = false;
        
        if (xRange != lastXRange)
        {
            ManipulationEventUtility.LogEvent("slide_clippingX", xRange.ToString(), cameraTransform: cameraTransform);
            Debug.Log($"[ClippingPlane] X裁剪变化: {lastXRange} -> {xRange}");
            volumeController.SetClipedX(xRange);
            lastXRange = xRange;
            hasChanged = true;
        }
        
        if (yRange != lastYRange)
        {
            ManipulationEventUtility.LogEvent("slide_clippingY", yRange.ToString(), cameraTransform: cameraTransform);
            Debug.Log($"[ClippingPlane] Y裁剪变化: {lastYRange} -> {yRange}");
            volumeController.SetClipedY(yRange);
            lastYRange = yRange;
            hasChanged = true;
        }
        
        if (zRange != lastZRange)
        {
            ManipulationEventUtility.LogEvent("slide_clippingZ", zRange.ToString(), cameraTransform: cameraTransform);
            Debug.Log($"[ClippingPlane] Z裁剪变化: {lastZRange} -> {zRange}");
            volumeController.SetClipedHeight(zRange);
            lastZRange = zRange;
            hasChanged = true;
        }
        
        if (hasChanged)
        {
            Debug.Log("[ClippingPlane] 裁剪参数已更新");
        }
    }
}
