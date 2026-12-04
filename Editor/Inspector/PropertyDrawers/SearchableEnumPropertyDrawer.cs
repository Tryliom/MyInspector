using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MyInspector.Editor
{
    /// <summary>
    /// Default drawer of every enum field (also in lists and dictionaries): a searchable popup with a scrollable list.
    /// Attribute drawers (EnumTitle, EnumToggleButtons...) still take precedence.
    /// </summary>
    [CustomPropertyDrawer(typeof(Enum), true)]
    public class SearchableEnumPropertyDrawer : PropertyDrawer
    {
        private static readonly Dictionary<FieldInfo, Type> EnumTypeCache = new();

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Enum)
            {
                EditorGUI.PropertyField(position, property, label, true);

                return;
            }

            SearchablePopup.EnumField(position, property, label, GetEnumType());
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        // The field type of an element of a list or array is the collection type: use its element type
        private Type GetEnumType()
        {
            if (fieldInfo == null)
            {
                return null;
            }

            if (EnumTypeCache.TryGetValue(fieldInfo, out var cached))
            {
                return cached;
            }

            var type = fieldInfo.FieldType;

            if (type.IsArray)
            {
                type = type.GetElementType();
            }
            else if (type.IsGenericType && type.GetGenericArguments().Length == 1)
            {
                type = type.GetGenericArguments()[0];
            }

            type = type != null ? Nullable.GetUnderlyingType(type) ?? type : null;

            var result = type != null && type.IsEnum ? type : null;

            EnumTypeCache[fieldInfo] = result;

            return result;
        }
    }
}
