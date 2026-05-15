using UnityEngine;
using UnityEditor;

public class SetTransformDirectChildren : EditorWindow
{
    public GameObject rootObject;

    public Vector3 targetPosition = new Vector3(-0.46f, 1f, 1.6f);
    Vector3 targetRotation = Vector3.zero;
    Vector3 targetScale = new Vector3(6.9948f, 2.79792f, 6.9948f);

    [MenuItem("Tools/Set Fixed Transform (Direct Children Only)")]
    public static void ShowWindow()
    {
        GetWindow<SetTransformDirectChildren>("Set Direct Children Transform");
    }

    void OnGUI()
    {
        GUILayout.Label("Set Fixed Position, Rotation and Scale for Direct Children", EditorStyles.boldLabel);

        rootObject = (GameObject)EditorGUILayout.ObjectField("Root Object", rootObject, typeof(GameObject), true);

        EditorGUILayout.LabelField("Target Position", targetPosition.ToString());
        EditorGUILayout.LabelField("Target Rotation", targetRotation.ToString());
        EditorGUILayout.LabelField("Target Scale", targetScale.ToString());

        if (GUILayout.Button("Apply to Direct Children"))
        {
            if (rootObject != null)
            {
                ApplyTransformOnlyDirectChildren(rootObject.transform);
                Debug.Log("Transform applied to direct children of " + rootObject.name);
            }
            else
            {
                Debug.LogWarning("Please assign a root object.");
            }
        }
    }

    void ApplyTransformOnlyDirectChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            child.localPosition = targetPosition;
            child.localRotation = Quaternion.Euler(targetRotation);
            child.localScale = targetScale;
        }
    }
}