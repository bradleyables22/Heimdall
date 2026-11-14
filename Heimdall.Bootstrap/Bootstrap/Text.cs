namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides constants and helper methods for working with Bootstrap text and typography utility CSS classes.
        /// </summary>
        /// <remarks>
        /// Use the members of this class to control text presentation, including alignment, sizing,
        /// transformation, weight, wrapping, color, and decoration. These utilities enable consistent
        /// and dynamic composition of typography-related styles across UI components.
        /// 
        /// Helper methods allow strongly-typed selection of common text behaviors such as alignment,
        /// font size, weight, color variants, and responsive adjustments.
        /// 
        /// This class is static and cannot be instantiated.
        /// </remarks>
        public static class Text
        {
            // Alignment
            /// <summary>Returns <c>text-start</c>.</summary>
            public const string Start = "text-start";
            /// <summary>Returns <c>text-center</c>.</summary>
            public const string Center = "text-center";
            /// <summary>Returns <c>text-end</c>.</summary>
            public const string End = "text-end";

            /// <summary>Returns <c>fs-1</c>.</summary>
            public const string Fs1 = "fs-1";
            /// <summary>Returns <c>fs-2</c>.</summary>
            public const string Fs2 = "fs-2";
            /// <summary>Returns <c>fs-3</c>.</summary>
            public const string Fs3 = "fs-3";
            /// <summary>Returns <c>fs-4</c>.</summary>
            public const string Fs4 = "fs-4";
            /// <summary>Returns <c>fs-5</c>.</summary>
            public const string Fs5 = "fs-5";
            /// <summary>Returns <c>fs-6</c>.</summary>
            public const string Fs6 = "fs-6";

            /// <summary>
            /// Returns the CSS class string corresponding to the specified font size.
            /// </summary>
            /// <param name="size">The font size to apply. Must be a defined value of the FontSizeKind enumeration.</param>
            /// <returns>A string containing the Bootstrap font size utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified font size is not supported.
            /// </exception>
            public static string Size(FontSizeKind size) => size switch
            {
                FontSizeKind.Fs1 => Fs1,
                FontSizeKind.Fs2 => Fs2,
                FontSizeKind.Fs3 => Fs3,
                FontSizeKind.Fs4 => Fs4,
                FontSizeKind.Fs5 => Fs5,
                FontSizeKind.Fs6 => Fs6,
                _ => throw new ArgumentOutOfRangeException(nameof(size))
            };

            /// <summary>
            /// Returns the CSS class string for applying text alignment, optionally at a specific breakpoint.
            /// </summary>
            /// <param name="align">The text alignment to apply.</param>
            /// <param name="bp">The optional responsive breakpoint.</param>
            /// <returns>A string containing the Bootstrap text alignment utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified alignment is not supported.
            /// </exception>
            public static string Align(TextAlignKind align, Breakpoint bp = Breakpoint.None)
            {
                var t = align switch
                {
                    TextAlignKind.Start => "start",
                    TextAlignKind.Center => "center",
                    TextAlignKind.End => "end",
                    _ => throw new ArgumentOutOfRangeException(nameof(align))
                };

                return bp == Breakpoint.None
                    ? $"text-{t}"
                    : $"text-{Bp(bp)}-{t}";
            }

            // Wrapping / breaking
            /// <summary>Returns <c>text-wrap</c>.</summary>
            public const string Wrap = "text-wrap";
            /// <summary>Returns <c>text-nowrap</c>.</summary>
            public const string Nowrap = "text-nowrap";
            /// <summary>Returns <c>text-break</c>.</summary>
            public const string Break = "text-break";
            /// <summary>Returns <c>text-truncate</c>.</summary>
            public const string Truncate = "text-truncate";

            // Transform
            /// <summary>Returns <c>text-lowercase</c>.</summary>
            public const string Lowercase = "text-lowercase";
            /// <summary>Returns <c>text-uppercase</c>.</summary>
            public const string Uppercase = "text-uppercase";
            /// <summary>Returns <c>text-capitalize</c>.</summary>
            public const string Capitalize = "text-capitalize";

            /// <summary>
            /// Returns the CSS class string corresponding to the specified text transformation.
            /// </summary>
            /// <param name="t">The text transformation to apply.</param>
            /// <returns>A string containing the Bootstrap text transform utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified transformation is not supported.
            /// </exception>
            public static string Transform(TextTransformKind t) => t switch
            {
                TextTransformKind.Lowercase => Lowercase,
                TextTransformKind.Uppercase => Uppercase,
                TextTransformKind.Capitalize => Capitalize,
                _ => throw new ArgumentOutOfRangeException(nameof(t))
            };

            // Weight / style
            /// <summary>Returns <c>fw-light</c>.</summary>
            public const string FwLight = "fw-light";
            /// <summary>Returns <c>fw-lighter</c>.</summary>
            public const string FwLighter = "fw-lighter";
            /// <summary>Returns <c>fw-normal</c>.</summary>
            public const string FwNormal = "fw-normal";
            /// <summary>Returns <c>fw-medium</c>.</summary>
            public const string FwMedium = "fw-medium";
            /// <summary>Returns <c>fw-semibold</c>.</summary>
            public const string FwSemibold = "fw-semibold";
            /// <summary>Returns <c>fw-bold</c>.</summary>
            public const string FwBold = "fw-bold";
            /// <summary>Returns <c>fw-bolder</c>.</summary>
            public const string FwBolder = "fw-bolder";

            /// <summary>Returns <c>fst-italic</c>.</summary>
            public const string FstItalic = "fst-italic";
            /// <summary>Returns <c>fst-normal</c>.</summary>
            public const string FstNormal = "fst-normal";

            /// <summary>
            /// Returns the CSS class string corresponding to the specified font weight.
            /// </summary>
            /// <param name="w">The font weight to apply.</param>
            /// <returns>A string containing the Bootstrap font weight utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified font weight is not supported.
            /// </exception>
            public static string Weight(FontWeightKind w) => w switch
            {
                FontWeightKind.Light => FwLight,
                FontWeightKind.Lighter => FwLighter,
                FontWeightKind.Normal => FwNormal,
                FontWeightKind.Medium => FwMedium,
                FontWeightKind.Semibold => FwSemibold,
                FontWeightKind.Bold => FwBold,
                FontWeightKind.Bolder => FwBolder,
                _ => throw new ArgumentOutOfRangeException(nameof(w))
            };

            // Line-height
            /// <summary>Returns <c>lh-1</c>.</summary>
            public const string Lh1 = "lh-1";
            /// <summary>Returns <c>lh-sm</c>.</summary>
            public const string LhSm = "lh-sm";
            /// <summary>Returns <c>lh-base</c>.</summary>
            public const string LhBase = "lh-base";
            /// <summary>Returns <c>lh-lg</c>.</summary>
            public const string LhLg = "lh-lg";

            /// <summary>
            /// Returns the CSS class string corresponding to the specified line height.
            /// </summary>
            /// <param name="lh">The line height to apply.</param>
            /// <returns>A string containing the Bootstrap line-height utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified line height is not supported.
            /// </exception>
            public static string LineHeight(LineHeightKind lh) => lh switch
            {
                LineHeightKind.One => Lh1,
                LineHeightKind.Sm => LhSm,
                LineHeightKind.Base => LhBase,
                LineHeightKind.Lg => LhLg,
                _ => throw new ArgumentOutOfRangeException(nameof(lh))
            };

            // Misc typography
            /// <summary>Returns <c>lead</c>.</summary>
            public const string Lead = "lead";
            /// <summary>Returns <c>small</c>.</summary>
            public const string Small = "small";
            /// <summary>Returns <c>mark</c>.</summary>
            public const string Mark = "mark";
            /// <summary>Returns <c>font-monospace</c>.</summary>
            public const string Monospace = "font-monospace";

            // Colors
            /// <summary>Returns <c>text-muted</c>.</summary>
            public const string Muted = "text-muted";
            /// <summary>Returns <c>text-body</c>.</summary>
            public const string Body = "text-body";
            /// <summary>Returns <c>text-body-secondary</c>.</summary>
            public const string BodySecondary = "text-body-secondary";
            /// <summary>Returns <c>text-body-tertiary</c>.</summary>
            public const string BodyTertiary = "text-body-tertiary";
            /// <summary>Returns <c>text-body-emphasis</c>.</summary>
            public const string BodyEmphasis = "text-body-emphasis";
            /// <summary>Returns <c>text-reset</c>.</summary>
            public const string Reset = "text-reset";
            /// <summary>Returns <c>text-white</c>.</summary>
            public const string White = "text-white";
            /// <summary>Returns <c>text-black</c>.</summary>
            public const string Black = "text-black";
            /// <summary>Returns <c>text-black-50</c>.</summary>
            public const string Black50 = "text-black-50";
            /// <summary>Returns <c>text-white-50</c>.</summary>
            public const string White50 = "text-white-50";

            /// <summary>
            /// Returns the CSS class string corresponding to the specified text color.
            /// </summary>
            /// <param name="c">The color to apply.</param>
            /// <returns>A string containing the Bootstrap text color utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified color is not supported.
            /// </exception>
            public static string TxtColor(Color c) => c switch
            {
                Color.Primary => "text-primary",
                Color.Secondary => "text-secondary",
                Color.Success => "text-success",
                Color.Danger => "text-danger",
                Color.Warning => "text-warning",
                Color.Info => "text-info",
                Color.Light => "text-light",
                Color.Dark => "text-dark",
                Color.Body => Body,
                Color.BodySecondary => BodySecondary,
                Color.BodyTertiary => BodyTertiary,
                _ => throw new ArgumentOutOfRangeException(nameof(c))
            };

            /// <summary>
            /// Returns the CSS class string corresponding to the specified emphasis color.
            /// </summary>
            /// <param name="c">The color to apply as emphasis.</param>
            /// <returns>A string containing the Bootstrap emphasis text color class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified color is not supported for emphasis.
            /// </exception>
            public static string EmphasisColor(Color c) => c switch
            {
                Color.Primary => "text-primary-emphasis",
                Color.Secondary => "text-secondary-emphasis",
                Color.Success => "text-success-emphasis",
                Color.Danger => "text-danger-emphasis",
                Color.Warning => "text-warning-emphasis",
                Color.Info => "text-info-emphasis",
                Color.Light => "text-light-emphasis",
                Color.Dark => "text-dark-emphasis",
                _ => throw new ArgumentOutOfRangeException(nameof(c), $"Color '{c}' is not supported for text emphasis.")
            };

            // Opacity
            /// <summary>Returns <c>text-opacity-25</c>.</summary>
            public const string Opacity25 = "text-opacity-25";
            /// <summary>Returns <c>text-opacity-50</c>.</summary>
            public const string Opacity50 = "text-opacity-50";
            /// <summary>Returns <c>text-opacity-75</c>.</summary>
            public const string Opacity75 = "text-opacity-75";
            /// <summary>Returns <c>text-opacity-100</c>.</summary>
            public const string Opacity100 = "text-opacity-100";

            /// <summary>Opacity percentages supported by Bootstrap text utilities.</summary>
            public enum TextOpacity
        {
            /// <summary>Opacity25.</summary>
            Opacity25,
            /// <summary>Opacity50.</summary>
            Opacity50,
            /// <summary>Opacity75.</summary>
            Opacity75,
            /// <summary>Opacity100.</summary>
            Opacity100
        }

            /// <summary>
            /// Returns the CSS class string corresponding to the specified text opacity.
            /// </summary>
            /// <param name="o">The opacity level to apply.</param>
            /// <returns>A string containing the Bootstrap text opacity utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified opacity is not supported.
            /// </exception>
            public static string Opacity(TextOpacity o) => o switch
            {
                TextOpacity.Opacity25 => Opacity25,
                TextOpacity.Opacity50 => Opacity50,
                TextOpacity.Opacity75 => Opacity75,
                TextOpacity.Opacity100 => Opacity100,
                _ => throw new ArgumentOutOfRangeException(nameof(o))
            };

            // Decorations
            /// <summary>Returns <c>text-decoration-none</c>.</summary>
            public const string DecorationNone = "text-decoration-none";
            /// <summary>Returns <c>text-decoration-underline</c>.</summary>
            public const string DecorationUnderline = "text-decoration-underline";
            /// <summary>Returns <c>text-decoration-line-through</c>.</summary>
            public const string DecorationLineThrough = "text-decoration-line-through";

            // Links
            /// <summary>Returns <c>link-opacity-10</c>.</summary>
            public const string LinkOpacity10 = "link-opacity-10";
            /// <summary>Returns <c>link-opacity-25</c>.</summary>
            public const string LinkOpacity25 = "link-opacity-25";
            /// <summary>Returns <c>link-opacity-50</c>.</summary>
            public const string LinkOpacity50 = "link-opacity-50";
            /// <summary>Returns <c>link-opacity-75</c>.</summary>
            public const string LinkOpacity75 = "link-opacity-75";
            /// <summary>Returns <c>link-opacity-100</c>.</summary>
            public const string LinkOpacity100 = "link-opacity-100";

            /// <summary>Returns <c>link-underline</c>.</summary>
            public const string LinkUnderline = "link-underline";
            /// <summary>Returns <c>link-underline-opacity-0</c>.</summary>
            public const string LinkUnderlineOpacity0 = "link-underline-opacity-0";
            /// <summary>Returns <c>link-underline-opacity-10</c>.</summary>
            public const string LinkUnderlineOpacity10 = "link-underline-opacity-10";
            /// <summary>Returns <c>link-underline-opacity-25</c>.</summary>
            public const string LinkUnderlineOpacity25 = "link-underline-opacity-25";
            /// <summary>Returns <c>link-underline-opacity-50</c>.</summary>
            public const string LinkUnderlineOpacity50 = "link-underline-opacity-50";
            /// <summary>Returns <c>link-underline-opacity-75</c>.</summary>
            public const string LinkUnderlineOpacity75 = "link-underline-opacity-75";
            /// <summary>Returns <c>link-underline-opacity-100</c>.</summary>
            public const string LinkUnderlineOpacity100 = "link-underline-opacity-100";
            /// <summary>Returns <c>stretched-link</c>.</summary>
            public const string StretchedLink = "stretched-link";

            /// <summary>
            /// Returns the CSS class string corresponding to the specified link color.
            /// </summary>
            /// <param name="c">The color to apply to the link.</param>
            /// <returns>A string containing the Bootstrap link color utility class.</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            /// Thrown if the specified color is not supported for link styling.
            /// </exception>
            public static string LinkColor(Color c) => c switch
            {
                Color.Primary => "link-primary",
                Color.Secondary => "link-secondary",
                Color.Success => "link-success",
                Color.Danger => "link-danger",
                Color.Warning => "link-warning",
                Color.Info => "link-info",
                Color.Light => "link-light",
                Color.Dark => "link-dark",
                _ => throw new ArgumentOutOfRangeException(nameof(c), $"Color '{c}' is not supported for link color.")
            };
        }
    }
}
