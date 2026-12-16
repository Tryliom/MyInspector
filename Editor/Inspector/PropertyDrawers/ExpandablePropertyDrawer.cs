using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace MyInspector.Editor
{
    [CustomPropertyDrawer(typeof(ExpandableAttribute))]
    public class ExpandablePropertyDrawer : PropertyDrawerBase
    {
        // The serialized object of the scriptable object is kept: MyListDrawer caches the heights per serialized object,
        // creating a new one on each GUI call would compute every height again (and allocate)
        private SerializedObject _serializedObject;
        private readonly List<SerializedProperty> _children = new ();

        protected override float GetPropertyHeight_Internal(SerializedProperty property, GUIContent label)
        {
            if (property.objectReferenceValue == null)
            {
                return GetPropertyHeight(property);
            }

            var propertyType = PropertyUtility.GetPropertyType(property);

            if (!typeof(ScriptableObject).IsAssignableFrom(propertyType))
            {
                return GetPropertyHeight(property) + GetHelpBoxHeight();
            }

            var scriptableObject = property.objectReferenceValue as ScriptableObject;

            if (scriptableObject == null || !property.isExpanded)
            {
                return GetPropertyHeight(property);
            }

            var totalHeight = EditorGUIUtility.singleLineHeight;

            foreach (var child in GetChildren(scriptableObject))
            {
                if (PropertyUtility.IsVisible(child))
                {
                    totalHeight += GetPropertyHeight(child);
                }
            }

            return totalHeight + EditorGUIUtility.standardVerticalSpacing;
        }

        protected override void OnGUI_Internal(Rect rect, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(rect, label, property);

            if (property.objectReferenceValue == null)
            {
                EditorGUI.PropertyField(rect, property, label, false);
            }
            else
            {
                var propertyType = PropertyUtility.GetPropertyType(property);

                if (typeof(ScriptableObject).IsAssignableFrom(propertyType))
                {
                    var scriptableObject = property.objectReferenceValue as ScriptableObject;

                    if (scriptableObject == null)
                    {
                        EditorGUI.PropertyField(rect, property, label, false);
                    }
                    else
                    {
                        // Draw a foldout
                        var foldoutRect = new Rect(rect.x, rect.y, EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);

                        property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, toggleOnLabelClick: true);

                        // Draw the scriptable object field
                        var propertyRect = new Rect(rect.x + EditorGUIUtility.labelWidth + 2.0f, rect.y,
                            rect.width - EditorGUIUtility.labelWidth - 2.0f, EditorGUIUtility.singleLineHeight);

                        EditorGUI.PropertyField(propertyRect, property, GUIContent.none, false);

                        // Draw the child properties
                        if (property.isExpanded)
                        {
                            DrawChildProperties(rect, scriptableObject);
                        }
                    }
                }
                else
                {
                    var message = $"{typeof(ExpandableAttribute).Name} can only be used on scriptable objects";

                    DrawDefaultPropertyAndHelpBox(rect, property, message, MessageType.Warning);
                }
            }

            property.serializedObject.ApplyModifiedProperties();
            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Visible children of the scriptable object (m_Script excluded), cached with its serialized object.
        /// </summary>
        private List<SerializedProperty> GetChildren(ScriptableObject scriptableObject)
        {
            if (_serializedObject != null && _serializedObject.targetObject == scriptableObject)
            {
                return _children;
            }

            _serializedObject?.Dispose();
            _serializedObject = new SerializedObject(scriptableObject);
            _children.Clear();

            var iterator = _serializedObject.GetIterator();

            if (iterator.NextVisible(true))
            {
                do
                {
                    if (!iterator.name.Equals("m_Script", System.StringComparison.Ordinal))
                    {
                        _children.Add(iterator.Copy());
                    }
                }
                while (iterator.NextVisible(false));
            }

            return _children;
        }

        private void DrawChildProperties(Rect rect, ScriptableObject scriptableObject)
        {
            var expandableAttribute = (ExpandableAttribute)attribute;

            using (new EditorGUI.DisabledScope(expandableAttribute.IsReadonly))
            {
                var boxRect = new Rect(0.0f, rect.y + EditorGUIUtility.singleLineHeight, rect.width * 2.0f, rect.height - EditorGUIUtility.singleLineHeight);

                GUI.Box(boxRect, GUIContent.none);

                using (new EditorGUI.IndentLevelScope())
                {
                    var children = GetChildren(scriptableObject);
                    var yOffset = EditorGUIUtility.singleLineHeight;

                    _serializedObject.Update();

                    foreach (var child in children)
                    {
                        if (!PropertyUtility.IsVisible(child))
                        {
                            continue;
                        }

                        var childHeight = GetPropertyHeight(child);
                        var childRect = new Rect(rect.x, rect.y + yOffset, rect.width, childHeight);

                        MyEditorGUI.PropertyField(childRect, child, true);

                        yOffset += childHeight;
                    }

                    _serializedObject.ApplyModifiedProperties();
                }
            }
        }
    }
}
