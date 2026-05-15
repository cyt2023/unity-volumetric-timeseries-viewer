using System;
using UnityEngine;

public static class ManipulationEventUtility
{
    private const int DefaultScreenshotInterval = 10;
    private const int ScreenshotJpegQuality = 20;

    public static int LogEvent(
        string eventName,
        string actionValue,
        string actionValueType = "",
        string targetObjId = "",
        string isSelected = "",
        string targetPosition = "",
        string targetRotation = "",
        string targetScale = "",
        Transform cameraTransform = null,
        bool captureScreenshotAlways = false,
        int screenshotInterval = DefaultScreenshotInterval)
    {
        int logCounter = GlobalLogCounter.Instance.GetNextLogCounter();
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");

        Transform activeCameraTransform = cameraTransform;
        if (activeCameraTransform == null && Camera.main != null)
        {
            activeCameraTransform = Camera.main.transform;
        }

        string cameraPosition = string.Empty;
        string cameraRotation = string.Empty;
        if (activeCameraTransform != null)
        {
            cameraPosition = (activeCameraTransform.position - CameraEventLogger.startCameraPostn).ToString();
            cameraRotation = activeCameraTransform.rotation.ToString();
        }

        string screenshot = string.Empty;
        if (captureScreenshotAlways || ShouldCaptureScreenshot(logCounter, screenshotInterval))
        {
            Texture2D texture = ScreenCapture.CaptureScreenshotAsTexture();
            if (texture != null)
            {
                screenshot = Convert.ToBase64String(texture.EncodeToJPG(ScreenshotJpegQuality));
                UnityEngine.Object.Destroy(texture);
            }
        }

        ManipulationEventArgs args = new ManipulationEventArgs(
            logCounter.ToString(),
            timestamp,
            eventName,
            actionValue,
            actionValueType,
            targetObjId,
            isSelected,
            targetPosition,
            targetRotation,
            targetScale,
            cameraPosition,
            cameraRotation,
            screenshot
        );

        LoggingManager.Instance.InvokeManipulationEvent(args);
        return logCounter;
    }

    private static bool ShouldCaptureScreenshot(int logCounter, int screenshotInterval)
    {
        return logCounter == 1 || (screenshotInterval > 0 && logCounter % screenshotInterval == 0);
    }
}
