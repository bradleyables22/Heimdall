namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides Bootstrap navbar-related CSS class names and helper methods for building responsive navigation bars.
        /// </summary>
        /// <remarks>This static class centralizes commonly used Bootstrap navbar structure, styling, and behavior
        /// class names. It also provides helper methods for generating responsive expansion classes, enabling consistent
        /// and flexible navbar implementations across UI components.</remarks>
        public static class Navbar
        {
            /// <summary>Returns <c>navbar-nav-scroll</c>.</summary>
            public const string NavScroll = "navbar-nav-scroll";

            /// <summary>Returns <c>navbar</c>.</summary>
            public const string Base = "navbar";
            /// <summary>Returns <c>navbar-brand</c>.</summary>
            public const string Brand = "navbar-brand";
            /// <summary>Returns <c>navbar-toggler</c>.</summary>
            public const string Toggler = "navbar-toggler";
            /// <summary>Returns <c>navbar-toggler-icon</c>.</summary>
            public const string TogglerIcon = "navbar-toggler-icon";
            /// <summary>Returns <c>navbar-nav</c>.</summary>
            public const string Nav = "navbar-nav";
            /// <summary>Returns <c>navbar-text</c>.</summary>
            public const string Text = "navbar-text";
            /// <summary>Returns <c>navbar-collapse</c>.</summary>
            public const string Collapse = "navbar-collapse";

            /// <summary>
            /// Returns the CSS class name for controlling navbar expansion at the specified breakpoint.
            /// </summary>
            /// <remarks>Use this method to generate responsive navbar expansion classes such as
            /// <c>navbar-expand</c> or <c>navbar-expand-lg</c>, typically for controlling when the navbar switches
            /// between collapsed and expanded states.</remarks>
            /// <param name="bp">The breakpoint at which the navbar should expand.</param>
            /// <returns>A string containing the CSS class name representing the navbar expansion behavior.</returns>
            public static string Expand(Breakpoint bp)
            {
                if (bp == Breakpoint.None) return "navbar-expand";
                return $"navbar-expand-{Bp(bp)}";
            }

            /// <summary>Legacy <c>navbar-light</c> token retained for compatibility; it has no selector in Bootstrap 5.3.</summary>
            /// <remarks>Use data-bs-theme="light" (Attributes.Theme and Attributes.ThemeValues.Light) instead.</remarks>
            public const string Light = "navbar-light";
            /// <summary>Legacy <c>navbar-dark</c> token retained for compatibility.</summary>
            /// <remarks>Prefer data-bs-theme="dark" (Attributes.Theme and Attributes.ThemeValues.Dark) in Bootstrap 5.3.</remarks>
            public const string Dark = "navbar-dark";
        }
    }
}
