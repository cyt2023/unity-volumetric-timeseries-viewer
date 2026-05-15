using UnityEngine;

public class MouseHitLines : MonoBehaviour
{
    public LineRenderer lineRenderer1;
    public LineRenderer lineRenderer2;
    public LineRenderer lineRenderer3;

    Camera cam;

    void Start()
    {
        cam = Camera.main;

        // 确保 LineRenderer 初始是关闭的
        HideAllLines();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 鼠标左键点击
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                BoxCollider box = hit.collider as BoxCollider;
                if (box != null)
                {
                    Transform obj = box.transform;

                    // 本地坐标下的击中点
                    Vector3 localHit = obj.InverseTransformPoint(hit.point);

                    // BoxCollider 的边界
                    Vector3 halfSize = box.size * 0.5f;
                    Vector3 boxSmall = box.center - halfSize;

                    // 沿 x/y/z 方向的投影点
                    Vector3 linePointx = obj.TransformPoint(new Vector3(boxSmall.x, localHit.y, localHit.z));
                    Vector3 linePointy = obj.TransformPoint(new Vector3(localHit.x, boxSmall.y, localHit.z));
                    Vector3 linePointz = obj.TransformPoint(new Vector3(localHit.x, localHit.y, boxSmall.z));

                    // 绘制三条线
                    DrawLine(lineRenderer1, hit.point, linePointx);
                    DrawLine(lineRenderer2, hit.point, linePointy);
                    DrawLine(lineRenderer3, hit.point, linePointz);
                }
            }
            else
            {
                // 点击到空白 → 隐藏所有线
                HideAllLines();
            }
        }
    }

    void DrawLine(LineRenderer lr, Vector3 start, Vector3 end)
    {
        lr.enabled = true;
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
    }

    void HideAllLines()
    {
        lineRenderer1.enabled = false;
        lineRenderer2.enabled = false;
        lineRenderer3.enabled = false;
    }
}