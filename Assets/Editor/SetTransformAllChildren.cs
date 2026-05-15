using UnityEngine;
using UnityEditor;

public class SetTransformAllChildren : EditorWindow
{
    public GameObject rootObject;

    Vector3 targetPosition = new Vector3(17.34f, 0.5f, -2.3f);
    Vector3 targetRotation = Vector3.zero;
    Vector3 targetScale = new Vector3(6.9948f, 2.79792f, 6.9948f);

    [MenuItem("Tools/Set Fixed Transform All Children")]
    public static void ShowWindow()
    {
        GetWindow<SetTransformAllChildren>("Set All Children Transform");
    }

    void OnGUI()
    {
        GUILayout.Label("Set Fixed Position, Rotation and Scale for All Children", EditorStyles.boldLabel);

        rootObject = (GameObject)EditorGUILayout.ObjectField("Root Object", rootObject, typeof(GameObject), true);

        EditorGUILayout.LabelField("Position", targetPosition.ToString());
        EditorGUILayout.LabelField("Rotation", targetRotation.ToString());
        EditorGUILayout.LabelField("Scale", targetScale.ToString());

        if (GUILayout.Button("Apply Fixed Transform to All Children"))
        {
            if (rootObject != null)
            {
                ApplyTransform(rootObject.transform);
                Debug.Log("Transform applied to " + rootObject.name + " and all children.");
            }
            else
            {
                Debug.LogWarning("Please assign a root object.");
            }
        }
    }

    void ApplyTransform(Transform t)
    {
        t.localPosition = targetPosition;
        t.localRotation = Quaternion.Euler(targetRotation);
        t.localScale = targetScale;

        foreach (Transform child in t)
        {
            ApplyTransform(child);
        }
    }
}
