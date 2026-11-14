namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides Bootstrap display-related CSS class names and helper methods for generating display utility
        /// classes based on display kind and breakpoint values.
        /// </summary>
        /// <remarks>This static class centralizes commonly used Bootstrap display and display heading class
        /// names, as well as utility methods for mapping display-related enumeration values to their corresponding CSS
        /// class names. It is intended to simplify the process of applying consistent display styles in UI components.</remarks>
        public static class Display
        {
            /// <summary>Returns a print-media display class, such as d-print-none.</summary>
            public static string Print(DisplayKind kind) => "d-print-" + Kind(kind).Substring(2);

            /// <summary>Returns <c>d-block</c>.</summary>
            public const string Block = "d-block";
            /// <summary>Returns <c>d-inline</c>.</summary>
            public const string Inline = "d-inline";
            /// <summary>Returns <c>d-inline-block</c>.</summary>
            public const string InlineBlock = "d-inline-block";
            /// <summary>Returns <c>d-grid</c>.</summary>
            public const string Grid = "d-grid";
            /// <summary>Returns <c>d-inline-grid</c>.</summary>
            public const string InlineGrid = "d-inline-grid";
            /// <summary>Returns <c>d-flex</c>.</summary>
            public const string Flex = "d-flex";
            /// <summary>Returns <c>d-inline-flex</c>.</summary>
            public const string InlineFlex = "d-inline-flex";
            /// <summary>Returns <c>d-table</c>.</summary>
            public const string Table = "d-table";
            /// <summary>Returns <c>d-table-row</c>.</summary>
            public const string TableRow = "d-table-row";
            /// <summary>Returns <c>d-table-cell</c>.</summary>
            public const string TableCell = "d-table-cell";
            /// <summary>Returns <c>d-none</c>.</summary>
            public const string None = "d-none";

            /// <summary>
            /// Returns the CSS class name corresponding to the specified display kind value.
            /// </summary>
            /// <remarks>Use this method to map a predefined display kind enumeration to its corresponding
            /// Bootstrap display utility class, typically for use in layout and visibility styling scenarios.</remarks>
            /// <param name="kind">The display kind value for which to retrieve the associated CSS class.</param>
            /// <returns>A string containing the CSS class name that represents the specified display kind.</returns>
            /// <exception cref="ArgumentOutOfRangeException">Thrown if the specified display kind value is not defined.</exception>
            public static string Kind(DisplayKind kind) => kind switch
            {
                DisplayKind.Block => Block,
                DisplayKind.Inline => Inline,
                DisplayKind.InlineBlock => InlineBlock,
                DisplayKind.Grid => Grid,
                DisplayKind.InlineGrid => InlineGrid,
                DisplayKind.Flex => Flex,
                DisplayKind.InlineFlex => InlineFlex,
                DisplayKind.Table => Table,
                DisplayKind.TableRow => TableRow,
                DisplayKind.TableCell => TableCell,
                DisplayKind.None => None,
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };

            /// <summary>
            /// Returns the responsive Bootstrap display CSS class name corresponding to the specified breakpoint and display kind values.
            /// </summary>
            /// <remarks>Use this method to generate a Bootstrap display utility class with an optional responsive
            /// breakpoint prefix, typically for use when applying display behavior conditionally by viewport size.</remarks>
            /// <param name="bp">The breakpoint value that determines the responsive prefix to apply.</param>
            /// <param name="kind">The display kind value for which to retrieve the associated CSS class.</param>
            /// <returns>A string containing the CSS class name that represents the specified responsive display utility.</returns>
            /// <exception cref="ArgumentOutOfRangeException">Thrown if the specified display kind value is not defined.</exception>
            public static string At(Breakpoint bp, DisplayKind kind)
            {
                var k = kind switch
                {
                    DisplayKind.Inline => "inline",
                    DisplayKind.InlineBlock => "inline-block",
                    DisplayKind.Block => "block",
                    DisplayKind.Grid => "grid",
                    DisplayKind.InlineGrid => "inline-grid",
                    DisplayKind.Flex => "flex",
                    DisplayKind.InlineFlex => "inline-flex",
                    DisplayKind.Table => "table",
                    DisplayKind.TableRow => "table-row",
                    DisplayKind.TableCell => "table-cell",
                    DisplayKind.None => "none",
                    _ => throw new ArgumentOutOfRangeException(nameof(kind))
                };

                return bp == Breakpoint.None
                    ? $"d-{k}"
                    : $"d-{Bp(bp)}-{k}";
            }

            /// <summary>Returns <c>display-1</c>.</summary>
            public const string Display1 = "display-1";
            /// <summary>Returns <c>display-2</c>.</summary>
            public const string Display2 = "display-2";
            /// <summary>Returns <c>display-3</c>.</summary>
            public const string Display3 = "display-3";
            /// <summary>Returns <c>display-4</c>.</summary>
            public const string Display4 = "display-4";
            /// <summary>Returns <c>display-5</c>.</summary>
            public const string Display5 = "display-5";
            /// <summary>Returns <c>display-6</c>.</summary>
            public const string Display6 = "display-6";

            /// <summary>
            /// Returns the CSS class name corresponding to the specified display size value.
            /// </summary>
            /// <remarks>Use this method to map a predefined display size enumeration to its corresponding
            /// Bootstrap display heading class, typically for use in prominently styled heading elements.</remarks>
            /// <param name="size">The display size value for which to retrieve the associated CSS class.</param>
            /// <returns>A string containing the CSS class name that represents the specified display size.</returns>
            /// <exception cref="ArgumentOutOfRangeException">Thrown if the specified display size value is not defined.</exception>
            public static string DisplaySize(DisplaySizeKind size) => size switch
            {
                DisplaySizeKind.Display1 => Display1,
                DisplaySizeKind.Display2 => Display2,
                DisplaySizeKind.Display3 => Display3,
                DisplaySizeKind.Display4 => Display4,
                DisplaySizeKind.Display5 => Display5,
                DisplaySizeKind.Display6 => Display6,
                _ => throw new ArgumentOutOfRangeException(nameof(size))
            };
        }
    }
}