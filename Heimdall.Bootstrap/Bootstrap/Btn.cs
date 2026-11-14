namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides predefined CSS class names and helper methods for Bootstrap-styled buttons.
        /// </summary>
        /// <remarks>This static class centralizes commonly used Bootstrap button class names, including
        /// solid and outline variants, sizes, and state-related classes. It also offers a helper method to generate the
        /// appropriate class name for a given color and style. Use these constants and methods to ensure consistency
        /// and reduce errors when applying Bootstrap button styles in your application.</remarks>
        public static class Btn
        {
            /// <summary>Returns <c>btn-group-sm</c>.</summary>
            public const string GroupSm = "btn-group-sm";
            /// <summary>Returns <c>btn-group-lg</c>.</summary>
            public const string GroupLg = "btn-group-lg";
            /// <summary>Returns <c>btn-check</c>.</summary>
            public const string Check = "btn-check";

            /// <summary>Returns <c>btn</c>.</summary>
            public const string Base = "btn";

            // Solid variants
            /// <summary>Returns <c>btn btn-primary</c>; includes the base class.</summary>
            public const string Primary = "btn btn-primary";
            /// <summary>Returns <c>btn btn-secondary</c>; includes the base class.</summary>
            public const string Secondary = "btn btn-secondary";
            /// <summary>Returns <c>btn btn-success</c>; includes the base class.</summary>
            public const string Success = "btn btn-success";
            /// <summary>Returns <c>btn btn-danger</c>; includes the base class.</summary>
            public const string Danger = "btn btn-danger";
            /// <summary>Returns <c>btn btn-warning</c>; includes the base class.</summary>
            public const string Warning = "btn btn-warning";
            /// <summary>Returns <c>btn btn-info</c>; includes the base class.</summary>
            public const string Info = "btn btn-info";
            /// <summary>Returns <c>btn btn-light</c>; includes the base class.</summary>
            public const string Light = "btn btn-light";
            /// <summary>Returns <c>btn btn-dark</c>; includes the base class.</summary>
            public const string Dark = "btn btn-dark";
            /// <summary>Returns <c>btn btn-link</c>; includes the base class.</summary>
            public const string Link = "btn btn-link";
            /// <summary>Legacy compound <c>btn btn-close</c> value retained for compatibility.</summary>
            /// <remarks>Use CloseButton.Base for Bootstrap's standalone close button without regular button styling.</remarks>
            public const string Close = "btn btn-close";

            // Outline variants
            /// <summary>Returns <c>btn btn-outline-primary</c>; includes the base class.</summary>
            public const string OutlinePrimary = "btn btn-outline-primary";
            /// <summary>Returns <c>btn btn-outline-secondary</c>; includes the base class.</summary>
            public const string OutlineSecondary = "btn btn-outline-secondary";
            /// <summary>Returns <c>btn btn-outline-success</c>; includes the base class.</summary>
            public const string OutlineSuccess = "btn btn-outline-success";
            /// <summary>Returns <c>btn btn-outline-danger</c>; includes the base class.</summary>
            public const string OutlineDanger = "btn btn-outline-danger";
            /// <summary>Returns <c>btn btn-outline-warning</c>; includes the base class.</summary>
            public const string OutlineWarning = "btn btn-outline-warning";
            /// <summary>Returns <c>btn btn-outline-info</c>; includes the base class.</summary>
            public const string OutlineInfo = "btn btn-outline-info";
            /// <summary>Returns <c>btn btn-outline-light</c>; includes the base class.</summary>
            public const string OutlineLight = "btn btn-outline-light";
            /// <summary>Returns <c>btn btn-outline-dark</c>; includes the base class.</summary>
            public const string OutlineDark = "btn btn-outline-dark";

            // Sizes
            /// <summary>Returns <c>btn-sm</c>.</summary>
            public const string Sm = "btn-sm";
            /// <summary>Returns <c>btn-lg</c>.</summary>
            public const string Lg = "btn-lg";

            // States / layouts
            /// <summary>Returns <c>disabled</c>.</summary>
            public const string Disabled = "disabled";
            /// <summary>Returns <c>active</c>.</summary>
            public const string Active = "active";
            /// <summary>Returns <c>btn-group</c>.</summary>
            public const string Group = "btn-group";
            /// <summary>Returns <c>btn-group-vertical</c>.</summary>
            public const string GroupVertical = "btn-group-vertical";
            /// <summary>Returns <c>btn-toolbar</c>.</summary>
            public const string Toolbar = "btn-toolbar";

            /// <summary>
            /// Returns the CSS class name for the specified button color variant, optionally as an outline style.
            /// </summary>
            /// <remarks>Use this method to obtain the appropriate CSS class for styling buttons based
            /// on color and outline preference. The returned class name can be applied directly to HTML elements to
            /// achieve the desired button appearance.</remarks>
            /// <param name="c">The button color variant for which to retrieve the CSS class name.</param>
            /// <param name="outline">true to return the outline style class name; otherwise, false to return the standard style. The default
            /// is false.</param>
            /// <returns>A string containing the CSS class name corresponding to the specified color and style.</returns>
            /// <exception cref="ArgumentOutOfRangeException">Thrown if c is not a supported Color value.</exception>
            public static string Variant(Color c, bool outline = false)
            {
                if (!outline)
                {
                    return c switch
                    {
                        Color.Primary => Primary,
                        Color.Secondary => Secondary,
                        Color.Success => Success,
                        Color.Danger => Danger,
                        Color.Warning => Warning,
                        Color.Info => Info,
                        Color.Light => Light,
                        Color.Dark => Dark,
                        _ => throw new ArgumentOutOfRangeException(nameof(c), $"Color '{c}' is not supported for button variant.")
                    };
                }

                return c switch
                {
                    Color.Primary => OutlinePrimary,
                    Color.Secondary => OutlineSecondary,
                    Color.Success => OutlineSuccess,
                    Color.Danger => OutlineDanger,
                    Color.Warning => OutlineWarning,
                    Color.Info => OutlineInfo,
                    Color.Light => OutlineLight,
                    Color.Dark => OutlineDark,
                    _ => throw new ArgumentOutOfRangeException(nameof(c), $"Color '{c}' is not supported for button outline variant.")
                };
            }
        }
    }
}
