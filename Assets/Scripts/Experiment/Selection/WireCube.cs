using UnityEngine;
using System.Collections;

public class WireCube : MonoBehaviour
{
    public Material lineMaterial;
    public float lineWidth = 0.05f;
    public Color startColor = Color.yellow;
    public Color endColor = Color.yellow;

    private LineRenderer lineRenderer;
    private Coroutine followRoutine;

    void Awake()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 16;
        lineRenderer.loop = false;
        lineRenderer.useWorldSpace = true;
        lineRenderer.widthMultiplier = lineWidth;

        if (lineMaterial != null)
            lineRenderer.material = lineMaterial;
        else
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));

        lineRenderer.startColor = startColor;
        lineRenderer.endColor = endColor;
        lineRenderer.enabled = false;
    }

    /// <summary>
    /// 开始绘制并跟随一个 BoxCollider，持续 showSeconds 秒
    /// </summary>
    public void ShowFor(BoxCollider box, float showSeconds = 5f)
    {
        if (followRoutine != null) StopCoroutine(followRoutine);
        lineRenderer.enabled = true;
        followRoutine = StartCoroutine(FollowForSeconds(box, showSeconds));
    }

    private IEnumerator FollowForSeconds(BoxCollider box, float seconds)
    {
        float t = 0f;
        while (t < seconds && box != null && box.enabled && box.gameObject.activeInHierarchy)
        {
            UpdateFromBox(box);
            yield return null;                 // 等下一帧
            t += Time.deltaTime;
        }

        lineRenderer.enabled = false;
        followRoutine = null;
    }

    private void UpdateFromBox(BoxCollider box)
    {
        // 用局部 center/size 计算 8 个角点（世界空间，支持旋转/缩放）
        Transform tr = box.transform;
        Vector3 c = box.center;
        Vector3 e = box.size * 0.5f;

        // 8 个角（局部坐标）
        Vector3 LBF = c + new Vector3(-e.x, -e.y, e.z); // Left  Bottom Front
        Vector3 RBF = c + new Vector3(e.x, -e.y, e.z); // Right Bottom Front
        Vector3 RTF = c + new Vector3(e.x, e.y, e.z); // Right Top    Front
        Vector3 LTF = c + new Vector3(-e.x, e.y, e.z); // Left  Top    Front
        Vector3 LBB = c + new Vector3(-e.x, -e.y, -e.z); // Left  Bottom Back
        Vector3 RBB = c + new Vector3(e.x, -e.y, -e.z); // Right Bottom Back
        Vector3 RTB = c + new Vector3(e.x, e.y, -e.z); // Right Top    Back
        Vector3 LTB = c + new Vector3(-e.x, e.y, -e.z); // Left  Top    Back

        // 转到世界坐标
        LBF = tr.TransformPoint(LBF);
        RBF = tr.TransformPoint(RBF);
        RTF = tr.TransformPoint(RTF);
        LTF = tr.TransformPoint(LTF);
        LBB = tr.TransformPoint(LBB);
        RBB = tr.TransformPoint(RBB);
        RTB = tr.TransformPoint(RTB);
        LTB = tr.TransformPoint(LTB);

        // 16 个线段路径点（与你原先顺序一致，围一圈＋连边）
        Vector3[] p = new Vector3[16] {
            LBF, RBF, RTF, LTF, LBF,
            RBF, RBB, RTB, RTF,
            LTF, LTB, RTB,
            LTB, LBB, RBB, RBF
        };

        lineRenderer.positionCount = p.Length;
        lineRenderer.SetPositions(p);
    }
}
