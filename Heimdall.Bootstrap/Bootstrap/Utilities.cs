namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>Alignment choices for multiple lines of flex content.</summary>
        public enum AlignContentKind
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
            /// <summary>Stretch.</summary>
            Stretch
        }
        /// <summary>Object-fit choices for images and video.</summary>
        public enum ObjectFitKind
        {
            /// <summary>Contain.</summary>
            Contain,
            /// <summary>Cover.</summary>
            Cover,
            /// <summary>Fill.</summary>
            Fill,
            /// <summary>Scale.</summary>
            Scale,
            /// <summary>None.</summary>
            None
        }
        private static string Responsive(string prefix, string? suffix, Breakpoint bp)
            => prefix + (bp == Breakpoint.None ? "" : "-" + Bp(bp)) + (suffix == null ? "" : "-" + suffix);
        private static string ThemeColor(Color color) => color switch
        {
            Color.Primary => "primary", Color.Secondary => "secondary", Color.Success => "success",
            Color.Danger => "danger", Color.Warning => "warning", Color.Info => "info",
            Color.Light => "light", Color.Dark => "dark",
            _ => throw new ArgumentOutOfRangeException(nameof(color), "Use one of the eight contextual theme colors.")
        };
    }
}
