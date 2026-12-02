using System;
using UnityEngine;

/** Hides the label of the field. On a serializable class, its children are drawn inline without foldout. */
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class HideLabelAttribute : PropertyAttribute
{
}

/** Draws the children of a serializable class inline, without foldout. */
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class InlinePropertyAttribute : PropertyAttribute
{
	/** When false, the children are drawn at the same indentation as the field itself. */
	public bool Indent = true;

	public InlinePropertyAttribute()
	{
	}

	public InlinePropertyAttribute(bool indent)
	{
		Indent = indent;
	}

	/** True when the inline children of <paramref name="attribute"/> must be indented (also when the attribute is missing). */
	public static bool ShouldIndent(InlinePropertyAttribute attribute)
	{
		return attribute == null || attribute.Indent;
	}
}

/** Draws an enum (or flags enum) as a row of toggle buttons. */
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class EnumToggleButtonsAttribute : PropertyAttribute
{
}
