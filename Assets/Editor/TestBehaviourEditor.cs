using UnityEditor;
using UnityEngine;
using System.Reflection;

[CustomEditor(typeof(TestBehaviour), true)]
public class TestBehaviourEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "Run Start is disabled in Play Mode.",
                MessageType.Info
            );
            return;
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Run Start"))
        {
            InvokeStart(target);
        }
    }

    private void InvokeStart(Object targetObject)
    {
        MethodInfo startMethod = targetObject
            .GetType()
            .GetMethod(
                "Start",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
            );

        if (startMethod == null)
        {
            Debug.LogWarning(
                $"{targetObject.name} has no Start() method to run."
            );
            return;
        }

        startMethod.Invoke(targetObject, null);
    }
}
