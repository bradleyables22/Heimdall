namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>Link color and decoration helpers.</summary>
        public static class Link
        {
            /// <summary>Returns <c>link-body-emphasis</c>.</summary>
            public const string BodyEmphasis = "link-body-emphasis";
            /// <summary>Returns <c>link-offset-1</c>.</summary>
            public const string Offset1 = "link-offset-1";
            /// <summary>Returns <c>link-offset-2</c>.</summary>
            public const string Offset2 = "link-offset-2";
            /// <summary>Returns <c>link-offset-3</c>.</summary>
            public const string Offset3 = "link-offset-3";
            /// <summary>Returns <c>link-offset-1-hover</c>.</summary>
            public const string Offset1Hover = "link-offset-1-hover";
            /// <summary>Returns <c>link-offset-2-hover</c>.</summary>
            public const string Offset2Hover = "link-offset-2-hover";
            /// <summary>Returns <c>link-offset-3-hover</c>.</summary>
            public const string Offset3Hover = "link-offset-3-hover";
            /// <summary>Returns <c>link-underline</c>.</summary>
            public const string Underline = "link-underline";
            /// <summary>Returns <c>link-underline-opacity-0</c>.</summary>
            public const string UnderlineOpacity0 = "link-underline-opacity-0";
            /// <summary>Returns <c>link-underline-opacity-10</c>.</summary>
            public const string UnderlineOpacity10 = "link-underline-opacity-10";
            /// <summary>Returns <c>link-underline-opacity-25</c>.</summary>
            public const string UnderlineOpacity25 = "link-underline-opacity-25";
            /// <summary>Returns <c>link-underline-opacity-50</c>.</summary>
            public const string UnderlineOpacity50 = "link-underline-opacity-50";
            /// <summary>Returns <c>link-underline-opacity-75</c>.</summary>
            public const string UnderlineOpacity75 = "link-underline-opacity-75";
            /// <summary>Returns <c>link-underline-opacity-100</c>.</summary>
            public const string UnderlineOpacity100 = "link-underline-opacity-100";
            /// <summary>Returns a contextual link color class. For body emphasis use BodyEmphasis.</summary>
            public static string Variant(Color color) => "link-" + ThemeColor(color);
            /// <summary>Returns a contextual underline color class.</summary>
            public static string UnderlineColor(Color color) => "link-underline-" + ThemeColor(color);
            /// <summary>Returns a link opacity class. Supported values are 10, 25, 50, 75, and 100.</summary>
            public static string Opacity(int percent, bool hover = false)
            {
                if (percent != 10 && percent != 25 && percent != 50 && percent != 75 && percent != 100)
                    throw new ArgumentOutOfRangeException(nameof(percent));
                return "link-opacity-" + percent + (hover ? "-hover" : "");
            }
            /// <summary>Returns an underline opacity class. Supported values are 0, 10, 25, 50, 75, and 100.</summary>
            public static string UnderlineOpacity(int percent, bool hover = false)
            {
                if (percent != 0 && percent != 10 && percent != 25 && percent != 50 && percent != 75 && percent != 100)
                    throw new ArgumentOutOfRangeException(nameof(percent));
                return "link-underline-opacity-" + percent + (hover ? "-hover" : "");
            }
        }
    }
}
