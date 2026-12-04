using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace MyInspector.Editor
{
    /// <summary>
    /// Drop-in replacement of <see cref="EditorGUI.Popup(Rect, int, string[])"/> and <see cref="EditorGUI.EnumPopup(Rect, Enum)"/>:
    /// the list opens with a search field and a scrollable list of limited height.
    /// </summary>
    public static class SearchablePopup
    {
        /// <summary>Names and values of an enum type, in declaration order, built once per type.</summary>
        private sealed class EnumData
        {
            public string[] Names;
            public long[] Values;
            public Enum[] Boxed;
            public bool Flags;
        }

        private const string ChangedCommand = "MySearchablePopupChanged";

        private static readonly int ControlHint = "MySearchablePopup".GetHashCode();
        private static readonly Dictionary<Type, EnumData> EnumCache = new();
        private static readonly GUIContent ButtonContent = new();
        private static readonly GUIContent LabelContent = new();

        // Choice made in the dropdown, returned by the control which opened it (same id and rect) on the command event it sends
        private static int _pendingControl;
        private static Rect _pendingRect;
        private static string[] _pendingOptions;
        private static int _pendingIndex = -1;
        private static Texture2D _selectedIcon;

        // ---------- Index popups ----------

        public static int Popup(Rect rect, string label, int selectedIndex, string[] displayedOptions)
        {
            LabelContent.text = label;

            return Popup(EditorGUI.PrefixLabel(rect, LabelContent), selectedIndex, displayedOptions, label);
        }

        public static int Popup(Rect rect, GUIContent label, int selectedIndex, string[] displayedOptions)
        {
            return Popup(EditorGUI.PrefixLabel(rect, label), selectedIndex, displayedOptions, label?.text);
        }

        /// <summary>
        /// Popup without label: returns the index chosen in the searchable dropdown, else <paramref name="selectedIndex"/>.
        /// </summary>
        public static int Popup(Rect rect, int selectedIndex, string[] displayedOptions, string title = null)
        {
            var controlId = GUIUtility.GetControlID(ControlHint, FocusType.Keyboard, rect);
            var current = Event.current;

            // The options must be the same array: another control can get the same id and rect after a layout change
            if (_pendingControl == controlId && _pendingRect == rect && _pendingOptions == displayedOptions
                && _pendingIndex >= 0 && _pendingIndex < displayedOptions.Length)
            {
                selectedIndex = _pendingIndex;
                _pendingControl = 0;
                _pendingOptions = null;
                _pendingIndex = -1;
                GUI.changed = true;

                if (current.type == EventType.ExecuteCommand && current.commandName == ChangedCommand)
                {
                    current.Use();
                }
            }

            switch (current.type)
            {
                case EventType.MouseDown:
                    if (current.button == 0 && rect.Contains(current.mousePosition) && GUI.enabled)
                    {
                        GUIUtility.keyboardControl = controlId;
                        Open(rect, controlId, selectedIndex, displayedOptions, title);
                        current.Use();
                    }

                    break;
                case EventType.KeyDown:
                    if (GUIUtility.keyboardControl == controlId && GUI.enabled && IsOpenKey(current.keyCode))
                    {
                        Open(rect, controlId, selectedIndex, displayedOptions, title);
                        current.Use();
                    }

                    break;
                case EventType.Repaint:
                    ButtonContent.text = EditorGUI.showMixedValue
                        ? InspectorStyle.SearchablePopupMixedValue
                        : selectedIndex >= 0 && selectedIndex < displayedOptions.Length ? displayedOptions[selectedIndex] : "";
                    EditorStyles.popup.Draw(rect, ButtonContent, controlId, false, rect.Contains(current.mousePosition));

                    break;
            }

            return selectedIndex;
        }

        // ---------- Enum popups ----------

        public static Enum EnumPopup(Rect rect, string label, Enum value)
        {
            LabelContent.text = label;

            return EnumPopup(EditorGUI.PrefixLabel(rect, LabelContent), value);
        }

        public static Enum EnumPopup(Rect rect, GUIContent label, Enum value)
        {
            return EnumPopup(EditorGUI.PrefixLabel(rect, label), value);
        }

        /// <summary>
        /// Enum popup without label. Flags enums keep the default mask field.
        /// </summary>
        public static Enum EnumPopup(Rect rect, Enum value)
        {
            var type = value.GetType();
            var data = GetEnumData(type);

            if (data.Flags)
            {
                return EditorGUI.EnumFlagsField(rect, value);
            }

            var index = IndexOf(data, Convert.ToInt64(value));
            var newIndex = Popup(rect, index, data.Names, ObjectNames.NicifyVariableName(type.Name));

            return newIndex != index && newIndex >= 0 ? data.Boxed[newIndex] : value;
        }

        /// <summary>
        /// Enum field of a serialized property, with its label, prefab override and multi-editing support.
        /// </summary>
        public static void EnumField(Rect rect, SerializedProperty property, GUIContent label, Type enumType)
        {
            label = EditorGUI.BeginProperty(rect, label, property);

            var fieldRect = EditorGUI.PrefixLabel(rect, label);

            if (enumType == null || !enumType.IsEnum)
            {
                var names = property.enumDisplayNames;

                EditorGUI.BeginChangeCheck();

                var newIndex = Popup(fieldRect, property.enumValueIndex, names, label.text);

                if (EditorGUI.EndChangeCheck())
                {
                    property.enumValueIndex = newIndex;
                }

                EditorGUI.EndProperty();

                return;
            }

            var data = GetEnumData(enumType);

            EditorGUI.BeginChangeCheck();

            if (data.Flags)
            {
                var flags = EditorGUI.EnumFlagsField(fieldRect, (Enum) Enum.ToObject(enumType, property.longValue));

                if (EditorGUI.EndChangeCheck())
                {
                    property.longValue = Convert.ToInt64(flags);
                }
            }
            else
            {
                var index = IndexOf(data, property.longValue);
                var newIndex = Popup(fieldRect, index, data.Names, ObjectNames.NicifyVariableName(enumType.Name));

                if (EditorGUI.EndChangeCheck() && newIndex >= 0 && newIndex < data.Values.Length)
                {
                    property.longValue = data.Values[newIndex];
                }
            }

            EditorGUI.EndProperty();
        }

        // ---------- Internals ----------

        private static bool IsOpenKey(KeyCode key)
        {
            return key == KeyCode.Space || key == KeyCode.Return || key == KeyCode.KeypadEnter;
        }

        private static void Open(Rect rect, int controlId, int selectedIndex, string[] options, string title)
        {
            var window = EditorWindow.mouseOverWindow ?? EditorWindow.focusedWindow;
            var dropdown = new Dropdown(title, options, selectedIndex, rect.width, index =>
            {
                _pendingControl = controlId;
                _pendingRect = rect;
                _pendingOptions = options;
                _pendingIndex = index;

                if (window)
                {
                    window.SendEvent(EditorGUIUtility.CommandEvent(ChangedCommand));
                    window.Repaint();
                }
            });

            dropdown.Show(rect);
        }

        private static int IndexOf(EnumData data, long value)
        {
            for (var i = 0; i < data.Values.Length; i++)
            {
                if (data.Values[i] == value)
                {
                    return i;
                }
            }

            return -1;
        }

        private static EnumData GetEnumData(Type type)
        {
            if (EnumCache.TryGetValue(type, out var data))
            {
                return data;
            }

            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Static);

            data = new EnumData
            {
                Names = new string[fields.Length],
                Values = new long[fields.Length],
                Boxed = new Enum[fields.Length],
                Flags = type.IsDefined(typeof(FlagsAttribute), false)
            };

            for (var i = 0; i < fields.Length; i++)
            {
                var field = fields[i];
                var inspectorName = field.GetCustomAttribute<InspectorNameAttribute>();
                var boxed = (Enum) field.GetValue(null);

                data.Names[i] = inspectorName != null ? inspectorName.displayName : ObjectNames.NicifyVariableName(field.Name);
                data.Boxed[i] = boxed;
                data.Values[i] = Convert.ToInt64(boxed);
            }

            EnumCache[type] = data;

            return data;
        }

        /// <summary>
        /// Dropdown with the built-in search field and keyboard navigation, sized to its content up to a max height.
        /// </summary>
        private sealed class Dropdown : AdvancedDropdown
        {
            // Internal in this Unity version: without it the window keeps its default (tall) max height
            private static readonly PropertyInfo MaximumSizeProperty =
                typeof(AdvancedDropdown).GetProperty("maximumSize", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            private readonly string _title;
            private readonly string[] _options;
            private readonly int _selectedIndex;
            private readonly Action<int> _onSelected;

            public Dropdown(string title, string[] options, int selectedIndex, float width, Action<int> onSelected)
                : base(new AdvancedDropdownState())
            {
                _title = string.IsNullOrEmpty(title) ? "Select" : title;
                _options = options;
                _selectedIndex = selectedIndex;
                _onSelected = onSelected;

                var height = Mathf.Min(InspectorStyle.SearchablePopupMaxHeight,
                    InspectorStyle.SearchablePopupHeaderHeight + options.Length * InspectorStyle.SearchablePopupRowHeight);
                var size = new Vector2(Mathf.Max(width, InspectorStyle.SearchablePopupMinWidth), height);

                minimumSize = size;
                MaximumSizeProperty?.SetValue(this, size);
            }

            protected override AdvancedDropdownItem BuildRoot()
            {
                var root = new AdvancedDropdownItem(_title);

                _selectedIcon ??= EditorGUIUtility.IconContent(InspectorStyle.SearchablePopupSelectedIcon).image as Texture2D;

                for (var i = 0; i < _options.Length; i++)
                {
                    var item = new IndexedItem(_options[i], i);

                    if (i == _selectedIndex)
                    {
                        item.icon = _selectedIcon;
                    }

                    root.AddChild(item);
                }

                return root;
            }

            // The dropdown overwrites AdvancedDropdownItem.id with its own ids, so the index is kept on the item itself
            protected override void ItemSelected(AdvancedDropdownItem item)
            {
                var index = item is IndexedItem indexed ? indexed.Index : Array.IndexOf(_options, item.name);

                if (index >= 0 && index < _options.Length)
                {
                    _onSelected?.Invoke(index);
                }
            }
        }

        private sealed class IndexedItem : AdvancedDropdownItem
        {
            public readonly int Index;

            public IndexedItem(string name, int index) : base(name)
            {
                Index = index;
            }
        }
    }
}
