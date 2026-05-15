using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SequentialShow : MonoBehaviour
{
    public GameObject rootObject;
    private GameObject[] objects;
    public float showTime = 5f;

    public Toggle showAllToggle; // 是否显示全部的选项
    private ControlPanel controlPanel; // slider control
    private int lastIndex = -1; // 记录上次显示的对象索引

    // Start is called before the first frame update
    void Start()
    {
        controlPanel = GameObject.FindObjectOfType<ControlPanel>();
        if (rootObject == null)
        {
            Debug.LogError("rootObject 没有指定！");
            return;
        }

        int childCount = rootObject.transform.childCount;
        objects = new GameObject[childCount];

        for (int i = 0; i < childCount; i++)
        {
            objects[i] = rootObject.transform.GetChild(i).gameObject;
        }

        // 一开始全部隐藏
        foreach (GameObject obj in objects)
        {
            obj.SetActive(false);
        }

    }

    // Update is called once per frame
    /*void Update()
    {
        if (controlPanel == null || objects == null || objects.Length == 0)
            return;

        // 如果Toggle被打勾，则显示全部物体
        if (showAllToggle != null && showAllToggle.isOn)
        {
            foreach(GameObject obj in objects)
            {
                obj.SetActive(true);
            }
            return; // 跳过slider控制
        }

        // Slider控制逻辑
        float sliderValue = controlPanel.getTimeSliderValue(); // 取slider值，假设范围是0~1

        // 根据slider值映射到对象索引，注意索引范围0~objects.Length-1
        int index = Mathf.FloorToInt(sliderValue * objects.Length);

        // 防止超出范围
        index = Mathf.Clamp(index, 0, objects.Length - 1);

        // 如果显示对象变化了
        if (index != lastIndex)
        {
            // 关闭上一个对象
            if (lastIndex >= 0 && lastIndex < objects.Length)
            {
                objects[lastIndex].SetActive(false);
            }
            // 显示当前对象
            objects[index].SetActive(true);

            lastIndex = index;
        }
    }*/
}
