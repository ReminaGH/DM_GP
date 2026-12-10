using GMPM.Interaction;
using UnityEditor;

namespace GMPM.EditorTools
{
    [CustomEditor(typeof(InteractLabel))]
    [CanEditMultipleObjects]
    public class InteractLabelEditor : Editor
    {
        private SerializedProperty verb;
        private SerializedProperty anchor;
        private SerializedProperty overrideLabel;
        private SerializedProperty label;

        private void OnEnable()
        {
            verb          = serializedObject.FindProperty("verb");
            anchor        = serializedObject.FindProperty("anchor");
            overrideLabel = serializedObject.FindProperty("overrideLabel");
            label         = serializedObject.FindProperty("label");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(anchor);
            EditorGUILayout.PropertyField(overrideLabel);

            if (overrideLabel.hasMultipleDifferentValues || overrideLabel.boolValue)
                EditorGUILayout.PropertyField(label);
            if (overrideLabel.hasMultipleDifferentValues || !overrideLabel.boolValue)
                EditorGUILayout.PropertyField(verb);

            serializedObject.ApplyModifiedProperties();
        }
    }
}
