namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>Float utilities with optional responsive breakpoints.</summary>
        public static class Float
        {
            /// <summary>Returns <c>float-start</c>.</summary>
            public const string Start = "float-start";
            /// <summary>Returns <c>float-end</c>.</summary>
            public const string End = "float-end";
            /// <summary>Returns <c>float-none</c>.</summary>
            public const string None = "float-none";
            /// <summary>Returns <c>clearfix</c>.</summary>
            public const string Clearfix = "clearfix";

            /// <summary>Returns a float utility at the specified breakpoint.</summary>
            public static string At(Breakpoint bp, FloatKind kind)
            {
                var k = kind switch
                {
                    FloatKind.Start => "start",
                    FloatKind.End => "end",
                    FloatKind.None => "none",
                    _ => throw new ArgumentOutOfRangeException(nameof(kind))
                };

                return bp == Breakpoint.None
                    ? $"float-{k}"
                    : $"float-{Bp(bp)}-{k}";
            }
        }
    }
}
