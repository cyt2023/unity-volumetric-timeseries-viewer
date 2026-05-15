using UnityEngine;

public class LinkedObjectController : MonoBehaviour
{
    [Header("Linked Object Settings")]
    public GameObject linkedObject;  // 要同时控制的物体
    public bool syncMode = true;     // true = 同步，false = 反向

    void OnEnable()
    {
        // 当此物体被激活时
        if (linkedObject != null)
        {
            linkedObject.SetActive(syncMode);
            //Debug.Log($"[LinkedController] {gameObject.name} enabled, setting {linkedObject.name} to {syncMode}");
        }
    }

    void OnDisable()
    {
        // 当此物体被关闭时
        if (linkedObject != null)
        {
            linkedObject.SetActive(!syncMode);
            //Debug.Log($"[LinkedController] {gameObject.name} disabled, setting {linkedObject.name} to {!syncMode}");
        }
    }
}