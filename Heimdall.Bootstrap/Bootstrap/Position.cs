namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides constants and helper methods for working with Bootstrap position utility CSS classes.
        /// </summary>
        /// <remarks>
        /// Use the members of this class to control element positioning and placement within a layout.
        /// This includes position types (e.g., static, relative, absolute), sticky helpers, directional
        /// placement utilities, and transform helpers for centering.
        /// 
        /// These utilities are commonly used when building overlays, tooltips, modals, and other
        /// layout-sensitive components.
        /// 
        /// This class is static and cannot be instantiated.
        /// </remarks>
        public static class Position
        {
            /// <summary>Returns <c>position-static</c>.</summary>
            public const string Static = "position-static";
            /// <summary>Returns <c>position-relative</c>.</summary>
            public const string Relative = "position-relative";
            /// <summary>Returns <c>position-absolute</c>.</summary>
            public const string Absolute = "position-absolute";
            /// <summary>Returns <c>position-fixed</c>.</summary>
            public const string Fixed = "position-fixed";
            /// <summary>Returns <c>position-sticky</c>.</summary>
            public const string Sticky = "position-sticky";
            /// <summary>Returns <c>sticky-top</c>.</summary>
            public const string StickyTop = "sticky-top";
            /// <summary>Returns <c>sticky-bottom</c>.</summary>
            public const string StickyBottom = "sticky-bottom";

            /// <summary>
            /// Returns the CSS class string corresponding to the specified position kind.
            /// </summary>
            /// <param name="kind">The position type to apply. Must be a defined value of the PositionKind enumeration.</param>
            /// <returns>A string containing the Bootstrap position utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified position kind is not supported.
            /// </exception>
            public static string Kind(PositionKind kind) => kind switch
            {
                PositionKind.Static => Static,
                PositionKind.Relative => Relative,
                PositionKind.Absolute => Absolute,
                PositionKind.Fixed => Fixed,
                PositionKind.Sticky => Sticky,
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };

            // Placement helpers
            /// <summary>Returns <c>top-0</c>.</summary>
            public const string Top0 = "top-0";
            /// <summary>Returns <c>top-50</c>.</summary>
            public const string Top50 = "top-50";
            /// <summary>Returns <c>top-100</c>.</summary>
            public const string Top100 = "top-100";
            /// <summary>Returns <c>bottom-0</c>.</summary>
            public const string Bottom0 = "bottom-0";
            /// <summary>Returns <c>bottom-50</c>.</summary>
            public const string Bottom50 = "bottom-50";
            /// <summary>Returns <c>bottom-100</c>.</summary>
            public const string Bottom100 = "bottom-100";
            /// <summary>Returns <c>start-0</c>.</summary>
            public const string Start0 = "start-0";
            /// <summary>Returns <c>start-50</c>.</summary>
            public const string Start50 = "start-50";
            /// <summary>Returns <c>start-100</c>.</summary>
            public const string Start100 = "start-100";
            /// <summary>Returns <c>end-0</c>.</summary>
            public const string End0 = "end-0";
            /// <summary>Returns <c>end-50</c>.</summary>
            public const string End50 = "end-50";
            /// <summary>Returns <c>end-100</c>.</summary>
            public const string End100 = "end-100";

            /// <summary>Returns <c>translate-middle</c>.</summary>
            public const string TranslateMiddle = "translate-middle";
            /// <summary>Returns <c>translate-middle-x</c>.</summary>
            public const string TranslateMiddleX = "translate-middle-x";
            /// <summary>Returns <c>translate-middle-y</c>.</summary>
            public const string TranslateMiddleY = "translate-middle-y";
        }
    }
}