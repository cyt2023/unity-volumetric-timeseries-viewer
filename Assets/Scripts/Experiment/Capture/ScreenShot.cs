using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenShot : MonoBehaviour
{
    [Header("UI 元素")]
    public Button screenshotButton;
    
    private Transform cameraTransform;

    void Start()
    {
        // 获取主摄像机
        cameraTransform = Camera.main.transform;
        
        // 绑定按钮点击事件
        if (screenshotButton != null)
        {
            screenshotButton.onClick.AddListener(OnScreenshotButtonClicked);
        }
        else
        {
            Debug.LogError("[ScreenShot] screenshotButton 未赋值！");
        }
    }

    /// <summary>
    /// 截图按钮点击事件
    /// </summary>
    public void OnScreenshotButtonClicked()
    {
        Debug.Log("[ScreenShot] 截图按钮被点击");
        
        // 等待一帧确保渲染完成，然后截图
        StartCoroutine(CaptureScreenshotNextFrame());
    }

    private IEnumerator CaptureScreenshotNextFrame()
    {
        yield return new WaitForEndOfFrame();
        
        bool screenshotSuccess = false;
        
        try
        {
            // ✅ 你的截图上传代码
            int logCounter = ManipulationEventUtility.LogEvent(
                "click_screenshot",
                "screenshot_taken",
                cameraTransform: cameraTransform,
                captureScreenshotAlways: true);
            Debug.Log($"[ScreenShot] 截图完成，LogCounter: {logCounter}");
            screenshotSuccess = true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[ScreenShot] 截图失败: {e.Message}");
            screenshotSuccess = false;
        }
        
        // ✅ 按钮变色反馈
        if (screenshotButton != null)
        {
            StartCoroutine(ButtonColorFeedback(screenshotSuccess));
        }
    }

    /// <summary>
    /// 按钮变色反馈
    /// </summary>
    private IEnumerator ButtonColorFeedback(bool success)
    {
        Color originalColor = screenshotButton.image.color;
        Color feedbackColor = success ? Color.green : Color.red;
        
        // 变色
        screenshotButton.image.color = feedbackColor;
        
        // 保持0.5秒
        yield return new WaitForSeconds(0.5f);
        
        // 恢复原色
        screenshotButton.image.color = originalColor;
    }

    private void OnDestroy()
    {
        if (screenshotButton != null)
        {
            screenshotButton.onClick.RemoveListener(OnScreenshotButtonClicked);
        }
    }
}
