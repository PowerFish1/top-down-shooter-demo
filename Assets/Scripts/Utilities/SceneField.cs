using UnityEngine;

namespace Powerfish.Utilities
{
#if UNITY_EDITOR
    using UnityEditor;
#endif

    // A serializable class to represent a scene field in Unity
    [System.Serializable]
    public class SceneField
    {
        // Reference to the scene asset in the editor
        [SerializeField]
        private Object m_SceneAsset;

        // Stores the name of the scene as a string
        [SerializeField]
        private string m_SceneName = "";

        // Public property to access the scene name
        public string SceneName
        {
            get { return m_SceneName; }
        }

        // Allows implicit conversion of SceneField to string, returning the scene name
        public static implicit operator string(SceneField sceneField)
        {
            return sceneField.SceneName;
        }
    }

#if UNITY_EDITOR
    // Custom property drawer for the SceneField class to enhance its appearance in the Unity Editor
    [CustomPropertyDrawer(typeof(SceneField))]
    public class SceneFieldPropertyDrawer : PropertyDrawer
    {
        // Overrides the OnGUI method to define how the property is drawn in the Inspector
        public override void OnGUI(Rect _position, SerializedProperty _property, GUIContent _label)
        {
            // Begin drawing the property
            EditorGUI.BeginProperty(_position, GUIContent.none, _property);

            // Find the serialized properties for the scene asset and scene name
            SerializedProperty sceneAsset = _property.FindPropertyRelative("m_SceneAsset");
            SerializedProperty sceneName = _property.FindPropertyRelative("m_SceneName");

            // Draw the label and object field for the scene asset
            _position = EditorGUI.PrefixLabel(_position, GUIUtility.GetControlID(FocusType.Passive), _label);
            if (sceneAsset != null)
            {
                // Allow the user to assign a SceneAsset in the Inspector
                sceneAsset.objectReferenceValue = EditorGUI.ObjectField(_position, sceneAsset.objectReferenceValue, typeof(SceneAsset), false);

                // Update the scene name if a valid SceneAsset is assigned
                if (sceneAsset.objectReferenceValue != null)
                {
                    sceneName.stringValue = (sceneAsset.objectReferenceValue as SceneAsset).name;
                }
            }

            // End drawing the property
            EditorGUI.EndProperty();
        }
    }
#endif
}