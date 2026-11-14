namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides constants for working with Bootstrap visibility and display utility CSS classes.
        /// </summary>
        /// <remarks>
        /// Use the members of this class to control element visibility and accessibility behavior.
        /// These utilities include standard visibility toggles, visually hidden helpers for screen readers,
        /// and transitional classes such as fade.
        /// 
        /// These are commonly used for accessibility, conditional rendering, and UI transitions.
        /// 
        /// This class is static and cannot be instantiated.
        /// </remarks>
        public static class Visibility
        {
            /// <summary>Returns <c>visible</c>.</summary>
            public const string Visible = "visible";
            /// <summary>Returns <c>invisible</c>.</summary>
            public const string Invisible = "invisible";
            /// <summary>Returns <c>visually-hidden</c>.</summary>
            public const string VisuallyHidden = "visually-hidden";
            /// <summary>Returns <c>visually-hidden-focusable</c>.</summary>
            public const string VisuallyHiddenFocusable = "visually-hidden-focusable";
            /// <summary>Returns <c>fade</c>.</summary>
            public const string Fade = "fade";
        }
    }
}