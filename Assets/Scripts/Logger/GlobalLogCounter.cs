using UnityEngine;

/// <summary>
/// 全局日志计数器 - 单例模式
/// 负责为所有日志事件提供唯一的递增计数器
/// </summary>
public class GlobalLogCounter : MonoBehaviour
{
    #region 单例模式
    private static GlobalLogCounter _instance;
    public static GlobalLogCounter Instance
    {
        get
        {
            if (_instance == null)
            {
                // 查找场景中是否已存在
                _instance = FindObjectOfType<GlobalLogCounter>();
                
                if (_instance == null)
                {
                    // 如果不存在，创建新的GameObject
                    GameObject go = new GameObject("GlobalLogCounter");
                    _instance = go.AddComponent<GlobalLogCounter>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }
    #endregion

    #region 计数器管理
    [Header("日志计数器设置")]
    [SerializeField] private int currentLogCounter = 0;
    [SerializeField] private bool resetOnNewSession = true;  // 新会话时是否重置计数器
    [SerializeField] private bool saveToPlayerPrefs = true; // 是否保存到本地
    
    private const string LOG_COUNTER_KEY = "GlobalLogCounter";
    #endregion

    #region Unity生命周期
    private void Awake()
    {
        // 确保单例唯一性
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        // 初始化计数器
        InitializeCounter();
        
        Debug.Log($"[GlobalLogCounter] 初始化完成，当前计数器: {currentLogCounter}");
    }
    
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && saveToPlayerPrefs)
        {
            SaveCounter();
        }
    }
    
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && saveToPlayerPrefs)
        {
            SaveCounter();
        }
    }
    
    private void OnDestroy()
    {
        if (saveToPlayerPrefs)
        {
            SaveCounter();
        }
    }
    #endregion

    #region 计数器操作
    /// <summary>
    /// 获取下一个日志计数器（自动递增）
    /// </summary>
    /// <returns>下一个日志计数器值</returns>
    public int GetNextLogCounter()
    {
        currentLogCounter++;
        
        if (saveToPlayerPrefs)
        {
            SaveCounter();
        }
        
        Debug.Log($"[GlobalLogCounter] 生成新的日志计数器: {currentLogCounter}");
        return currentLogCounter;
    }
    
    /// <summary>
    /// 获取当前日志计数器（不递增）
    /// </summary>
    /// <returns>当前日志计数器值</returns>
    public int GetCurrentLogCounter()
    {
        return currentLogCounter;
    }
    
    /// <summary>
    /// 手动设置日志计数器
    /// </summary>
    /// <param name="value">要设置的值</param>
    public void SetLogCounter(int value)
    {
        currentLogCounter = value;
        
        if (saveToPlayerPrefs)
        {
            SaveCounter();
        }
        
        Debug.Log($"[GlobalLogCounter] 手动设置计数器为: {currentLogCounter}");
    }
    
    /// <summary>
    /// 重置日志计数器
    /// </summary>
    public void ResetLogCounter()
    {
        currentLogCounter = 0;
        
        if (saveToPlayerPrefs)
        {
            SaveCounter();
        }
        
        Debug.Log("[GlobalLogCounter] 计数器已重置为 0");
    }
    #endregion

    #region 持久化管理
    /// <summary>
    /// 初始化计数器
    /// </summary>
    private void InitializeCounter()
    {
        if (resetOnNewSession)
        {
            // 新会话时重置
            currentLogCounter = 0;
            Debug.Log("[GlobalLogCounter] 新会话开始，计数器重置为 0");
        }
        else if (saveToPlayerPrefs && PlayerPrefs.HasKey(LOG_COUNTER_KEY))
        {
            // 从本地加载
            currentLogCounter = PlayerPrefs.GetInt(LOG_COUNTER_KEY, 0);
            Debug.Log($"[GlobalLogCounter] 从本地加载计数器: {currentLogCounter}");
        }
        else
        {
            // 默认从0开始
            currentLogCounter = 0;
            Debug.Log("[GlobalLogCounter] 使用默认计数器: 0");
        }
    }
    
    /// <summary>
    /// 保存计数器到本地
    /// </summary>
    private void SaveCounter()
    {
        if (saveToPlayerPrefs)
        {
            PlayerPrefs.SetInt(LOG_COUNTER_KEY, currentLogCounter);
            PlayerPrefs.Save();
        }
    }
    
    /// <summary>
    /// 清除本地保存的计数器
    /// </summary>
    public void ClearSavedCounter()
    {
        if (PlayerPrefs.HasKey(LOG_COUNTER_KEY))
        {
            PlayerPrefs.DeleteKey(LOG_COUNTER_KEY);
            PlayerPrefs.Save();
            Debug.Log("[GlobalLogCounter] 已清除本地保存的计数器");
        }
    }
    #endregion

    #region 会话管理
    /// <summary>
    /// 开始新会话
    /// </summary>
    public void StartNewSession()
    {
        if (resetOnNewSession)
        {
            ResetLogCounter();
        }
        Debug.Log("[GlobalLogCounter] 新会话已开始");
    }
    
    /// <summary>
    /// 结束当前会话
    /// </summary>
    public void EndCurrentSession()
    {
        if (saveToPlayerPrefs)
        {
            SaveCounter();
        }
        Debug.Log($"[GlobalLogCounter] 会话结束，最终计数器: {currentLogCounter}");
    }
    #endregion

    #region 调试和统计
    /// <summary>
    /// 获取格式化的日志计数器字符串
    /// </summary>
    /// <param name="digits">补零位数</param>
    /// <returns>格式化的计数器字符串</returns>
    public string GetFormattedLogCounter(int digits = 6)
    {
        return currentLogCounter.ToString($"D{digits}");
    }
    
    /// <summary>
    /// 打印当前状态
    /// </summary>
    [ContextMenu("打印计数器状态")]
    public void PrintCounterStatus()
    {
        Debug.Log($"=== GlobalLogCounter 状态 ===");
        Debug.Log($"当前计数器: {currentLogCounter}");
        Debug.Log($"格式化计数器: {GetFormattedLogCounter()}");
        Debug.Log($"新会话重置: {resetOnNewSession}");
        Debug.Log($"保存到本地: {saveToPlayerPrefs}");
    }
    #endregion
}