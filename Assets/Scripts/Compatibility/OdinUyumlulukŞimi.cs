#if !ODIN_INSPECTOR
using System;

namespace Sirenix.OdinInspector
{
    [AttributeUsage(AttributeTargets.All)] public sealed class BoxGroupAttribute : Attribute { public BoxGroupAttribute(string g = "") { } }
    [AttributeUsage(AttributeTargets.All)] public sealed class FoldoutGroupAttribute : Attribute { public FoldoutGroupAttribute(string g = "") { } }
    [AttributeUsage(AttributeTargets.All)] public sealed class HorizontalGroupAttribute : Attribute { public HorizontalGroupAttribute(string g = "") { } }
    [AttributeUsage(AttributeTargets.All)] public sealed class RequiredAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] public sealed class ShowInInspectorAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] public sealed class ReadOnlyAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] public sealed class HideLabelAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] public sealed class ShowIfAttribute : Attribute { public ShowIfAttribute(string c) { } }
    [AttributeUsage(AttributeTargets.All)] public sealed class LabelWidthAttribute : Attribute { public LabelWidthAttribute(float w) { } }
    [AttributeUsage(AttributeTargets.All)] public sealed class LabelTextAttribute : Attribute { public LabelTextAttribute(string t) { } }
    [AttributeUsage(AttributeTargets.All)] public sealed class ToggleLeftAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] public sealed class MinAttribute : Attribute { public MinAttribute(float m) { } }
    [AttributeUsage(AttributeTargets.All)] public sealed class ProgressBarAttribute : Attribute { public ProgressBarAttribute(string min, string max, float r = 1, float g = 1, float b = 1) { } }
}
#endif
