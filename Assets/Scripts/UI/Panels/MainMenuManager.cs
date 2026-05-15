using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Main Menu UI")]
    public GameObject mainMenuPanel;
    public Button animationModeButton;
    public Button smallMultiplesModeButton;
    
    [Header("Sub Menu UI")]
    public GameObject animationUI;
    public GameObject smallMultiplesUI;
    
    [Header("Cross Script References")]
    public AutoPlaySlider autoPlaySlider;
    public ArrangeAroundCamera arrangeAroundCamera;
    public Reposition reposition;
    public Transform parentObject;

    public enum ViewMode
    {
        MainMenu,
        Animation,
        SmallMultiples
    }
    private ViewMode currentViewMode = ViewMode.MainMenu;

    void Start()
    {
        if (animationModeButton != null)
        {
            animationModeButton.onClick.AddListener(() => SwitchToAnimationMode());
        }
        if (smallMultiplesModeButton != null)
        {
            smallMultiplesModeButton.onClick.AddListener(() => SwitchToSmallMultiplesMode());
        }

        // 自动查找引用
        if (autoPlaySlider == null)
            autoPlaySlider = FindObjectOfType<AutoPlaySlider>();
        if (arrangeAroundCamera == null)
            arrangeAroundCamera = FindObjectOfType<ArrangeAroundCamera>();
        if (reposition == null)
            reposition = FindObjectOfType<Reposition>();

        ShowMainMenu();
        
        LoggingManager.Instance.StartLogging();
    }

    public void SwitchToAnimationMode()
    {
        Debug.Log("Switching to Animation Mode");
        currentViewMode = ViewMode.Animation;
        SetUIVisibility();
        StartCoroutine(InitializeAnimationMode());
    }

    public void SwitchToSmallMultiplesMode()
    {
        Debug.Log("Switching to Small Multiples Mode");
        currentViewMode = ViewMode.SmallMultiples;
        SetUIVisibility();
        StartCoroutine(InitializeSmallMultiplesMode());
    }

    void SetUIVisibility()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(currentViewMode == ViewMode.MainMenu);

        if (animationUI != null)
            animationUI.SetActive(currentViewMode == ViewMode.Animation);

        if (smallMultiplesUI != null)
            smallMultiplesUI.SetActive(currentViewMode == ViewMode.SmallMultiples);
    }

    void ShowMainMenu()
    {
        currentViewMode = ViewMode.MainMenu;
        SetUIVisibility();
    }

    IEnumerator InitializeAnimationMode()
    {
        yield return new WaitForSeconds(0.1f);

        // ✅ 先启动 AutoPlay 动画
        if (autoPlaySlider != null)
        {
            autoPlaySlider.StartAutoPlayInternal();  // ✅ 不记录日志
            Debug.Log("[MainMenu] AutoPlaySlider started");
        }

        // ✅ 等待一点时间让动画状态稳定
        yield return new WaitForSeconds(0.2f);

        // ✅ 然后记录 Animation 模式的状态作为 Reposition 基准
        if (reposition != null)
        {
            reposition.RecordCurrentStateAsSnapshot("Animation Mode");
            Debug.Log("[MainMenu] Animation 模式状态已记录到 Reposition");
        }
    }

    IEnumerator InitializeSmallMultiplesMode()
    {
        yield return new WaitForSeconds(0.1f);
        
        // ✅ 先执行 ArrangeAroundCamera
        if (arrangeAroundCamera != null)
        {
            yield return arrangeAroundCamera.ArrangeObjects();
            Debug.Log("[MainMenu] ArrangeAroundCamera completed");
        }

        // ✅ 等待排列完成后记录 Small Multiples 状态
        yield return new WaitForSeconds(0.1f);

        // ✅ 记录 Small Multiples 模式的状态作为 Reposition 基准
        if (reposition != null)
        {
            reposition.RecordCurrentStateAsSnapshot("Small Multiples Mode");
            Debug.Log("[MainMenu] Small Multiples 模式状态已记录到 Reposition");
        }
    }

    /// <summary>
    /// 公共方法：获取当前模式
    /// </summary>
    public ViewMode GetCurrentMode()
    {
        return currentViewMode;
    }

    /// <summary>
    /// 返回主菜单
    /// </summary>
    public void ReturnToMainMenu()
    {
        currentViewMode = ViewMode.MainMenu;
        SetUIVisibility();
        
        // ✅ 可选：清除 Reposition 的快照
        if (reposition != null)
        {
            reposition.ClearSnapshot();
        }
    }
}
