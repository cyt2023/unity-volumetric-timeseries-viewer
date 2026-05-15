using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class threeDManipulation : MonoBehaviour
{
    private ControlPanel controlPanel;
    private Transform selectedObject;
    public float showBoxTime = 2.0f; // 盒子显示时长
    public TextMeshProUGUI hint; // 3D manipulation hint

    public Button frontBtn;
    public Button backBtn;
    public Button leftBtn;
    public Button rightBtn;

    public float scale_c = 1.02f; // scale的系数
    public float rotate_c = 1f; // rotate的系数

    // Start is called before the first frame update
    void Start()
    {
        controlPanel = GameObject.FindObjectOfType<ControlPanel>();

        if (hint != null)
        {
            hint.gameObject.SetActive(false);
        }

        // 绑定按钮事件
        frontBtn.onClick.AddListener(() => OnFrontPressed());
        backBtn.onClick.AddListener(() => OnBackPressed());
        leftBtn.onClick.AddListener(() => OnLeftPressed());
        rightBtn.onClick.AddListener(() => OnRightPressed());
    }

    void OnFrontPressed()
    {
        if (selectedObject == null) return;
        selectedObject.localScale *= scale_c;
    }

    void OnBackPressed()
    {
        if (selectedObject == null) return;
        selectedObject.localScale /= scale_c;

        if (selectedObject.localScale.x < 0.01f)
            selectedObject.localScale = Vector3.one * 0.01f;
    }

    void OnLeftPressed()
    {
        if (selectedObject == null) return;
        selectedObject.Rotate(Vector3.up, -rotate_c * Time.deltaTime, Space.Self);
    }

    void OnRightPressed()
    {
        if (selectedObject == null) return;
        selectedObject.Rotate(Vector3.up, rotate_c * Time.deltaTime, Space.Self);
    }

    // Update is called once per frame
    void Update()
    {
        if (controlPanel.Get3DManipulation())
            hint.gameObject.SetActive(true);     

        if (Input.GetMouseButtonDown(0) && controlPanel.Get3DManipulation())  // 按下鼠标左键
        {
            // 从屏幕鼠标位置发射一条射线
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                selectedObject = hit.collider.transform;

                BoxCollider box = selectedObject.GetComponent<BoxCollider>();
                if (box != null)
                {
                    // 找到场景里的 WireCubeObject
                    var wireCube = GameObject.Find("Cube").GetComponent<WireCube>();
                    wireCube.gameObject.SetActive(true);
                    wireCube.ShowFor(box, showBoxTime);
                }
            }
        }
    }
}
