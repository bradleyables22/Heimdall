namespace Heimdall.Bootstrap
{
    /// <summary>Framework-independent class and attribute vocabulary for Bootstrap 5.3.</summary>
    public static partial class Bootstrap
    {
        /// <summary>
        /// Combines the specified CSS class tokens into a single space-delimited string with duplicate removal.
        /// </summary>
        /// <remarks>Use this method to safely compose CSS class strings while automatically removing duplicate
        /// tokens. This is useful when combining multiple helpers or conditional class fragments in UI components.</remarks>
        /// <param name="parts">An array of CSS class strings or fragments to combine.</param>
        /// <returns>A space-delimited string of unique CSS class tokens.</returns>
        public static string Css(params string?[] parts)
            => CssInternal(dedupe: true, parts);

        /// <summary>
        /// Combines the specified CSS class tokens into a single space-delimited string while preserving order and duplicates.
        /// </summary>
        /// <remarks>Preserves source order for deterministic output. Class attribute order and duplicate
        /// tokens do not change CSS specificity or override the stylesheet cascade.</remarks>
        /// <param name="parts">An array of CSS class strings or fragments to combine.</param>
        /// <returns>A space-delimited string of CSS class tokens in the order provided.</returns>
        public static string CssOrdered(params string?[] parts)
            => CssInternal(dedupe: false, parts);

        private static string CssInternal(bool dedupe, params string?[] parts)
        {
            if (parts is null || parts.Length == 0)
                return string.Empty;

            var ordered = new List<string>(64);

            if (!dedupe)
            {
                foreach (var p in parts)
                {
                    if (p is null || p.Length == 0) continue;

                    ordered.AddRange(
                        p.Split(ClassSeparators, StringSplitOptions.RemoveEmptyEntries));
                }

                return string.Join(" ", ordered);
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var p in parts)
            {
                if (p is null || p.Length == 0) continue;

                foreach (var t in p.Split(ClassSeparators, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (seen.Add(t))
                        ordered.Add(t);
                }
            }

            return string.Join(" ", ordered);
        }

        // HTML class tokens use ASCII whitespace, not every Unicode whitespace character.
        private static readonly char[] ClassSeparators = { ' ', '\t', '\n', '\r', '\f' };

        /// <summary>
        /// Returns the provided CSS class string without modification, trimming any surrounding whitespace.
        /// </summary>
        /// <remarks>Use this method when you already have a fully composed CSS class string and want to bypass
        /// any processing or normalization logic.</remarks>
        /// <param name="cssTokens">A preformatted CSS class string.</param>
        /// <returns>The trimmed CSS class string, or an empty string if null.</returns>
        public static string Raw(string cssTokens) => cssTokens?.Trim() ?? string.Empty;

        /// <summary>
        /// Represents responsive breakpoint sizes used in Bootstrap utility classes.
        /// </summary>
        /// <remarks>These values map to Bootstrap's responsive prefixes (e.g., <c>sm</c>, <c>md</c>, <c>lg</c>)
        /// and are used to apply styles conditionally based on viewport size.</remarks>
        public enum Breakpoint
        {
            /// <summary>None.</summary>
            None,
            /// <summary>Sm.</summary>
            Sm,
            /// <summary>Md.</summary>
            Md,
            /// <summary>Lg.</summary>
            Lg,
            /// <summary>Xl.</summary>
            Xl,
            /// <summary>Xxl.</summary>
            Xxl
        }

        /// <summary>
        /// Represents directional sides used in spacing, positioning, and border utilities.
        /// </summary>
        /// <remarks>These values correspond to Bootstrap directional modifiers such as
        /// top, bottom, start, end, and axis-based (x/y) utilities.</remarks>
        public enum Side
        {
            /// <summary>None.</summary>
            None,
            /// <summary>Top.</summary>
            Top,
            /// <summary>Bottom.</summary>
            Bottom,
            /// <summary>Start.</summary>
            Start,
            /// <summary>End.</summary>
            End,
            /// <summary>X.</summary>
            X,
            /// <summary>Y.</summary>
            Y
        }

        /// <summary>
        /// Represents display utility types for controlling element layout behavior.
        /// </summary>
        /// <remarks>Maps to Bootstrap display classes such as <c>d-flex</c>, <c>d-grid</c>, and <c>d-inline</c>.</remarks>
        public enum DisplayKind
        {
            /// <summary>None.</summary>
            None,
            /// <summary>Inline.</summary>
            Inline,
            /// <summary>Inline Block.</summary>
            InlineBlock,
            /// <summary>Block.</summary>
            Block,
            /// <summary>Grid.</summary>
            Grid,
            /// <summary>Inline Grid.</summary>
            InlineGrid,
            /// <summary>Flex.</summary>
            Flex,
            /// <summary>Inline Flex.</summary>
            InlineFlex,
            /// <summary>Table.</summary>
            Table,
            /// <summary>Table Row.</summary>
            TableRow,
            /// <summary>Table Cell.</summary>
            TableCell
        }

        /// <summary>
        /// Represents positioning modes for layout and element placement.
        /// </summary>
        /// <remarks>Maps to Bootstrap position utilities such as <c>position-relative</c> and <c>position-fixed</c>.</remarks>
        public enum PositionKind
        {
            /// <summary>Static.</summary>
            Static,
            /// <summary>Relative.</summary>
            Relative,
            /// <summary>Absolute.</summary>
            Absolute,
            /// <summary>Fixed.</summary>
            Fixed,
            /// <summary>Sticky.</summary>
            Sticky
        }

        /// <summary>
        /// Represents text alignment options.
        /// </summary>
        /// <remarks>Maps to Bootstrap text alignment utilities such as <c>text-start</c>, <c>text-center</c>, and <c>text-end</c>.</remarks>
        public enum TextAlignKind
        {
            /// <summary>Start.</summary>
            Start,
            /// <summary>Center.</summary>
            Center,
            /// <summary>End.</summary>
            End
        }

        /// <summary>
        /// Represents float positioning utilities.
        /// </summary>
        /// <remarks>Maps to Bootstrap float classes such as <c>float-start</c> and <c>float-end</c>.</remarks>
        public enum FloatKind
        {
            /// <summary>Start.</summary>
            Start,
            /// <summary>End.</summary>
            End,
            /// <summary>None.</summary>
            None
        }

        /// <summary>
        /// Represents overflow behavior for elements.
        /// </summary>
        /// <remarks>Maps to Bootstrap overflow utilities such as <c>overflow-auto</c> and <c>overflow-hidden</c>.</remarks>
        public enum OverflowKind
        {
            /// <summary>Auto.</summary>
            Auto,
            /// <summary>Hidden.</summary>
            Hidden,
            /// <summary>Visible.</summary>
            Visible,
            /// <summary>Scroll.</summary>
            Scroll
        }

        /// <summary>
        /// Represents alignment options for flexbox container items.
        /// </summary>
        /// <remarks>Maps to Bootstrap flex alignment utilities such as <c>align-items-center</c>.</remarks>
        public enum AlignItemsKind
        {
            /// <summary>Start.</summary>
            Start,
            /// <summary>End.</summary>
            End,
            /// <summary>Center.</summary>
            Center,
            /// <summary>Baseline.</summary>
            Baseline,
            /// <summary>Stretch.</summary>
            Stretch
        }

        /// <summary>
        /// Represents alignment options for individual flexbox items.
        /// </summary>
        /// <remarks>Maps to Bootstrap utilities such as <c>align-self-center</c>.</remarks>
        public enum AlignSelfKind
        {
            /// <summary>Auto.</summary>
            Auto,
            /// <summary>Start.</summary>
            Start,
            /// <summary>End.</summary>
            End,
            /// <summary>Center.</summary>
            Center,
            /// <summary>Baseline.</summary>
            Baseline,
            /// <summary>Stretch.</summary>
            Stretch
        }

        /// <summary>
        /// Represents justification options for flexbox content.
        /// </summary>
        /// <remarks>Maps to Bootstrap utilities such as <c>justify-content-between</c> and <c>justify-content-center</c>.</remarks>
        public enum JustifyContentKind
        {
            /// <summary>Start.</summary>
            Start,
            /// <summary>End.</summary>
            End,
            /// <summary>Center.</summary>
            Center,
            /// <summary>Between.</summary>
            Between,
            /// <summary>Around.</summary>
            Around,
            /// <summary>Evenly.</summary>
            Evenly
        }

        /// <summary>
        /// Represents flexbox direction options.
        /// </summary>
        /// <remarks>Maps to Bootstrap utilities such as <c>flex-row</c> and <c>flex-column</c>.</remarks>
        public enum FlexDirectionKind
        {
            /// <summary>Row.</summary>
            Row,
            /// <summary>Row Reverse.</summary>
            RowReverse,
            /// <summary>Column.</summary>
            Column,
            /// <summary>Column Reverse.</summary>
            ColumnReverse
        }

        /// <summary>
        /// Represents flexbox wrapping behavior.
        /// </summary>
        /// <remarks>Maps to Bootstrap utilities such as <c>flex-wrap</c> and <c>flex-nowrap</c>.</remarks>
        public enum FlexWrapKind
        {
            /// <summary>Wrap.</summary>
            Wrap,
            /// <summary>Nowrap.</summary>
            Nowrap,
            /// <summary>Wrap Reverse.</summary>
            WrapReverse
        }

        /// <summary>
        /// Represents text transformation options.
        /// </summary>
        /// <remarks>Maps to Bootstrap utilities such as <c>text-uppercase</c> and <c>text-capitalize</c>.</remarks>
        public enum TextTransformKind
        {
            /// <summary>Lowercase.</summary>
            Lowercase,
            /// <summary>Uppercase.</summary>
            Uppercase,
            /// <summary>Capitalize.</summary>
            Capitalize
        }

        /// <summary>
        /// Represents font weight options.
        /// </summary>
        /// <remarks>Maps to Bootstrap font weight utilities such as <c>fw-bold</c> and <c>fw-light</c>.</remarks>
        public enum FontWeightKind
        {
            /// <summary>Light.</summary>
            Light,
            /// <summary>Lighter.</summary>
            Lighter,
            /// <summary>Normal.</summary>
            Normal,
            /// <summary>Medium.</summary>
            Medium,
            /// <summary>Semibold.</summary>
            Semibold,
            /// <summary>Bold.</summary>
            Bold,
            /// <summary>Bolder.</summary>
            Bolder
        }

        /// <summary>
        /// Represents line height options.
        /// </summary>
        /// <remarks>Maps to Bootstrap line height utilities such as <c>lh-sm</c> and <c>lh-lg</c>.</remarks>
        public enum LineHeightKind
        {
            /// <summary>One.</summary>
            One,
            /// <summary>Sm.</summary>
            Sm,
            /// <summary>Base.</summary>
            Base,
            /// <summary>Lg.</summary>
            Lg
        }

        /// <summary>
        /// Represents border radius (rounded) styles.
        /// </summary>
        /// <remarks>Maps to Bootstrap rounding utilities such as <c>rounded</c>, <c>rounded-pill</c>, and <c>rounded-circle</c>.</remarks>
        public enum RoundedKind
        {
            /// <summary>None.</summary>
            None,
            /// <summary>Sm.</summary>
            Sm,
            /// <summary>Default.</summary>
            Default,
            /// <summary>Lg.</summary>
            Lg,
            /// <summary>Xl.</summary>
            Xl,
            /// <summary>Xxl.</summary>
            Xxl,
            /// <summary>Pill.</summary>
            Pill,
            /// <summary>Circle.</summary>
            Circle
        }

        /// <summary>
        /// Represents shadow styles for elements.
        /// </summary>
        /// <remarks>Maps to Bootstrap shadow utilities such as <c>shadow-sm</c> and <c>shadow-lg</c>.</remarks>
        public enum ShadowKind
        {
            /// <summary>None.</summary>
            None,
            /// <summary>Sm.</summary>
            Sm,
            /// <summary>Default.</summary>
            Default,
            /// <summary>Lg.</summary>
            Lg
        }

        /// <summary>
        /// Represents placement directions for positioned elements.
        /// </summary>
        /// <remarks>Commonly used for tooltips, popovers, and dropdown positioning.</remarks>
        public enum Placement
        {
            /// <summary>Top.</summary>
            Top,
            /// <summary>Bottom.</summary>
            Bottom,
            /// <summary>Start.</summary>
            Start,
            /// <summary>End.</summary>
            End
        }

        /// <summary>
        /// Represents aspect ratio utilities.
        /// </summary>
        /// <remarks>Maps to Bootstrap ratio classes such as <c>ratio-16x9</c> and <c>ratio-1x1</c>.</remarks>
        public enum RatioKind
        {
            /// <summary>R1x1.</summary>
            R1x1,
            /// <summary>R4x3.</summary>
            R4x3,
            /// <summary>R16x9.</summary>
            R16x9,
            /// <summary>R21x9.</summary>
            R21x9
        }

        /// <summary>
        /// Represents font size utilities.
        /// </summary>
        /// <remarks>Maps to Bootstrap font size classes such as <c>fs-1</c> through <c>fs-6</c>.</remarks>
        public enum FontSizeKind
        {
            /// <summary>Fs1.</summary>
            Fs1,
            /// <summary>Fs2.</summary>
            Fs2,
            /// <summary>Fs3.</summary>
            Fs3,
            /// <summary>Fs4.</summary>
            Fs4,
            /// <summary>Fs5.</summary>
            Fs5,
            /// <summary>Fs6.</summary>
            Fs6
        }

        /// <summary>
        /// Represents display heading sizes.
        /// </summary>
        /// <remarks>Maps to Bootstrap display heading classes such as <c>display-1</c> through <c>display-6</c>.</remarks>
        public enum DisplaySizeKind
        {
            /// <summary>Display1.</summary>
            Display1,
            /// <summary>Display2.</summary>
            Display2,
            /// <summary>Display3.</summary>
            Display3,
            /// <summary>Display4.</summary>
            Display4,
            /// <summary>Display5.</summary>
            Display5,
            /// <summary>Display6.</summary>
            Display6
        }

        /// <summary>
        /// Represents Bootstrap theme color values.
        /// </summary>
        /// <remarks>These values are used to map to Bootstrap color-based utility classes such as backgrounds,
        /// text colors, and contextual styling helpers.</remarks>
        public enum Color
        {
            /// <summary>Primary.</summary>
            Primary,
            /// <summary>Secondary.</summary>
            Secondary,
            /// <summary>Success.</summary>
            Success,
            /// <summary>Danger.</summary>
            Danger,
            /// <summary>Warning.</summary>
            Warning,
            /// <summary>Info.</summary>
            Info,
            /// <summary>Light.</summary>
            Light,
            /// <summary>Dark.</summary>
            Dark,
            /// <summary>Body.</summary>
            Body,
            /// <summary>Body Secondary.</summary>
            BodySecondary,
            /// <summary>Body Tertiary.</summary>
            BodyTertiary,
            /// <summary>Transparent.</summary>
            Transparent
        }

        private static string Bp(Breakpoint bp) => bp switch
        {
            Breakpoint.None => "",
            Breakpoint.Sm => "sm",
            Breakpoint.Md => "md",
            Breakpoint.Lg => "lg",
            Breakpoint.Xl => "xl",
            Breakpoint.Xxl => "xxl",
            _ => throw new ArgumentOutOfRangeException(nameof(bp))
        };
    }
}
