namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>Focus-ring helpers. Base is required alongside a color modifier.</summary>
        public static class FocusRing
        {
            /// <summary>Returns <c>focus-ring</c>.</summary>
            public const string Base = "focus-ring";
            /// <summary>Returns a focus-ring color modifier for one of the eight contextual theme colors. Combine with Base.</summary>
            public static string Variant(Color color) => "focus-ring-" + ThemeColor(color);
        }
    }
}
