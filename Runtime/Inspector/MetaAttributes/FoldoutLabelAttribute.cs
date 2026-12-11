using System;

namespace MyInspector
{
    /// <summary>
    /// Class level attribute: the header of the foldout drawn for an instance of this class shows the string
    /// returned by the given method or property (parameterless, may contain several lines).
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = true)]
    public class FoldoutLabelAttribute : Attribute
    {
        public string MemberName { get; private set; }

        /// <summary>
        /// Optional parameterless method or property returning the errors of the instance (several lines, null or empty when none).
        /// They are added under the label and the header is tinted in red.
        /// </summary>
        public string ErrorsMemberName { get; set; }

        public FoldoutLabelAttribute(string memberName)
        {
            MemberName = memberName;
        }
    }
}
