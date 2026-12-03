using System;

namespace MyInspector
{
    /// <summary>
    /// Class level attribute: name displayed for this type in the type selection menu of [SerializeReference] fields and lists.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
    public class TypeLabelAttribute : Attribute
    {
        public string Label { get; private set; }

        public TypeLabelAttribute(string label)
        {
            Label = label;
        }
    }
}
