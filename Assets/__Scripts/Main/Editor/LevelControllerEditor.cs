using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelController))]
public class LevelControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var controller = (LevelController)target;

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
            EditorGUILayout.Toggle("Is Started", controller.IsStarted);

            var handlers = controller.GetDetectedHandlers();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Detected Handlers ({handlers.Count})", EditorStyles.boldLabel);
            foreach (var handler in handlers)
            {
                var component = (MonoBehaviour)handler;
                EditorGUILayout.ObjectField(handler.GetType().Name, component, typeof(MonoBehaviour), true);
            }
        }

        EditorGUILayout.Space();
        DrawPropertiesExcluding(serializedObject, "m_Script");
        serializedObject.ApplyModifiedProperties();
    }
}
