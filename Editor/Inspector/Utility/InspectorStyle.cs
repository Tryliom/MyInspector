using UnityEditor;
using UnityEngine;

namespace MyInspector.Editor
{
    /// <summary>
    /// Single source of truth for colors, indentation, paddings and sizes used by the Inspector drawers.
    /// Edit values here only: drawers must reference this class and never hard-code style values.
    /// </summary>
    public static class InspectorStyle
    {
        // ---- Colors ----
        private static readonly Color HeaderBackgroundPro = new Color(0.26f, 0.26f, 0.26f);
        private static readonly Color HeaderBackgroundPersonal = new Color(0.72f, 0.72f, 0.72f);
        private static readonly Color ContentBackgroundPro = new Color(0.19f, 0.19f, 0.19f);
        private static readonly Color ContentBackgroundPersonal = new Color(0.78f, 0.78f, 0.78f);
        private static readonly Color TableBorderPro = new Color(0.13f, 0.13f, 0.13f, 1f);
        private static readonly Color TableBorderPersonal = new Color(0.45f, 0.45f, 0.45f, 1f);
        private static readonly Color NestedBorderPro = new Color(0.14f, 0.14f, 0.14f);
        private static readonly Color NestedBorderPersonal = new Color(0.4f, 0.4f, 0.4f);
        private static readonly Color ColumnHeaderPro = new Color(0.22f, 0.22f, 0.22f);
        private static readonly Color ColumnHeaderPersonal = new Color(0.78f, 0.78f, 0.78f);

        /// <summary>Background of box / list / table headers.</summary>
        public static Color HeaderBackground => EditorGUIUtility.isProSkin ? HeaderBackgroundPro : HeaderBackgroundPersonal;

        /// <summary>Background of box / foldout content.</summary>
        public static Color ContentBackground => EditorGUIUtility.isProSkin ? ContentBackgroundPro : ContentBackgroundPersonal;

        /// <summary>Border of tables.</summary>
        public static Color TableBorder => EditorGUIUtility.isProSkin ? TableBorderPro : TableBorderPersonal;

        /// <summary>Border of nested tables.</summary>
        public static Color NestedBorder => EditorGUIUtility.isProSkin ? NestedBorderPro : NestedBorderPersonal;

        /// <summary>Background of table column headers.</summary>
        public static Color ColumnHeaderBackground => EditorGUIUtility.isProSkin ? ColumnHeaderPro : ColumnHeaderPersonal;

        public static readonly Color ListHeaderTint = new Color(0f, 0f, 0f, 0.2f);
        public static readonly Color Border = new Color(0.14f, 0.14f, 0.14f, 1f);
        public static readonly Color EvenRow = new Color(1f, 1f, 1f, 0.04f);
        public static readonly Color OddRow = new Color(0f, 0f, 0f, 0.09f);
        public static readonly Color HorizontalLine = new Color(0.5f, 0.5f, 0.5f, 0.6f);
        public static readonly Color ProgressBarBackground = new Color(0.13f, 0.13f, 0.13f);
        public static readonly Color ProgressBarLabel = Color.white;
        public static readonly Color CountLabel = Color.gray;
        public static readonly Color SearchPlaceholder = Color.gray;
        public static readonly Color DragInsertionLine = Color.white;
        /// <summary>Tint drawn over the header of a foldout whose [FoldoutLabel] reports errors.</summary>
        public static readonly Color FoldoutErrorTint = new Color(0.85f, 0.15f, 0.15f, 0.35f);

        // ---- Indentation ----
        public const float IndentLength = 0f;
        public const float HorizontalSpacing = 2f;
        public const float ListElementIndent = 32f;
        public const float ListContainerIndent = 14f;
        public const float FoldoutBodyIndentLeft = 16f;
        public const float FoldoutBodyIndentRight = 4f;

        // ---- Tab groups (also used by PatternDescriptionDrawer) ----
        public const float TabBoxPaddingLeft = 18f;
        public const float TabBoxPaddingRight = 6f;
        public const float TabBoxPaddingVertical = 6f;
        public const float TabBoxHiddenTopHeight = 3f;

        // ---- Lists, dictionaries, foldouts ----
        public const float ListHeaderHeight = 22f;
        public const float ListButtonWidth = 22f;
        public const float ListSpacing = 2f;
        public const float ListTopPadding = 5f;
        public const float ListInnerPadding = 4f;
        public const float ListHeaderPadding = 5f;
        public const float ListItemPadding = 3f;
        public const float ListBottomPadding = 2f;
        public const float ListBoxPadding = 3f;
        public const float FoldoutTopSpace = ListTopPadding;
        // Horizontal offset of the BoolTitle checkbox from the foldout header's left edge (the arrow sits just before it)
        public const float BoolTitleToggleOffset = 2f;
        // Width reserved for the foldout arrow before the BoolTitle checkbox in list/container headers
        public const float BoolTitleArrowWidth = 5f;
        // Margins around a UnityEvent drawn inside a container, since its drawer paints its box beyond the given rect
        public const float UnityEventTopMargin = 6f;
        public const float UnityEventLeftIndent = 14f;
        public const float FoldoutBottomSpace = ListBottomPadding;
        public const float ListCountWidth = 110f;
        public const float ListSearchWidth = 110f;
        public const float DictionaryMinColumnWidth = 40f;
        // Auto-sized dictionary key column (DictionaryDrawerSettings.KeyWidth = 0)
        public const float DictionaryKeyPadding = 6f;
        public const float DictionaryKeyMaxRatio = 0.6f;
        public const float DictionaryKeyFallbackWidth = 125f;
        public const float DictionaryKeyNumberWidth = 46f;
        public const float DictionaryKeyBoolWidth = 20f;
        public const float DictionaryKeyObjectExtraWidth = 36f;
        // Room left for the arrow of a value foldout (DictionaryDrawerSettings.FoldoutValues)
        public const float DictionaryValueFoldoutIndent = 12f;
        // Gap between the label (foldout) and the object field of an [Expandable] field
        public const float ExpandableFieldSpacing = 2f;
        // Space above a [Header] drawn by the inspector itself (Unity's header drawer uses half a line)
        public const float HeaderTopSpace = 9f;

        // ---- Searchable popups (enums and value selections) ----
        public const float SearchablePopupMinWidth = 180f;
        public const float SearchablePopupMaxHeight = 280f;
        // Height of a row of the dropdown and of its header (title + search field), used to fit short lists
        public const float SearchablePopupRowHeight = 20f;
        public const float SearchablePopupHeaderHeight = 54f;
        public const string SearchablePopupMixedValue = "—";
        public const string SearchablePopupSelectedIcon = "FilterSelectedOnly";

        // ---- Tables ----
        public const float TableRowButtonWidth = 22f;
        public const float TableRowPadding = 3f;
        public const float TableMinColumnWidth = 60f;
        public const float TableViewMargin = 40f;
        public const float TableFillMaxWidth = 100000f;
        public const float TableNestedLabelWidth = 70f;
        public const float TableCellSidePadding = 2f;
        public const float TableCellRightPadding = 8f;

        // ---- Other drawers ----
        public const float MinMaxSliderSpacing = 4f;
        public const float MinMaxSliderFieldWidth = 50f;
        public const float BrowseButtonWidth = 60f;
        public const float BoxHeaderHeight = 26f;
        public const float DisplayAsStringHorizontalMargin = 40f;

        /// <summary>Width of the one letter labels of a compact offset field (left, right, top, bottom on one line).</summary>
        public const float OffsetFieldLabelWidth = 12f;
        public const float OffsetFieldSpacing = 4f;

        /// <summary>Label width given to a drawer drawn without label that still reserves the label width (not 0: 0 means default).</summary>
        public const float CollapsedLabelWidth = 1f;

        // ---- Button arguments ----
        public const float ButtonParameterPadding = 4f;

        // ---- Title drawers ----
        public const float TitleLineHeight = 1f;
        public const float TitlePadding = 4f;
        public const float TitleBottomMargin = 2f;
        public const float TitleTopSpace = 8f;
        public const float TitleBottomSpace = 3f;
        public const float TitleRowHeight = 20f;
        public const float TitleSeparatorThickness = 1f;
        public static readonly Color TitleLine = HorizontalLine;
        public static readonly Color TitleSeparator = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        // ---- Number range drawers ----
        public const float RangeTypeWidth = 50f;
        public const float RangeModeWidth = 60f;
        public const float RangeConditionWidth = 80f;
        public const float RangeFieldWidth = 50f;

        /// <summary>Smallest width of a number field sized from its content.</summary>
        public const float RangeFieldMinWidth = 24f;

        /// <summary>Horizontal padding added to the measured text of a number field.</summary>
        public const float RangeFieldPadding = 8f;
        public const float RangeStepButtonWidth = 20f;
        public const float RangeSpacing = 4f;
        public const float RangePrefixPadding = 2f;
    }
}
