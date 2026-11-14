namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides Bootstrap offcanvas-related CSS class names for building offcanvas components.
        /// </summary>
        /// <remarks>This class centralizes commonly used Bootstrap offcanvas structure and placement class names,
        /// including container, header, body, and positional variants. Members are static; the public constructor
        /// is retained only for compatibility with earlier versions.</remarks>
        public class Offcanvas
        {
            /// <summary>Returns offcanvas or offcanvas-{breakpoint}. Use this instead of Base for a responsive offcanvas.</summary>
            /// <remarks>The panel becomes normal page content at and above the breakpoint. Combine with a placement class.</remarks>
            public static string At(Breakpoint bp) => Responsive("offcanvas", null, bp);

            /// <summary>Returns <c>offcanvas</c>.</summary>
            public const string Base = "offcanvas";
            /// <summary>Returns <c>offcanvas-header</c>.</summary>
            public const string Header = "offcanvas-header";
            /// <summary>Returns <c>offcanvas-body</c>.</summary>
            public const string Body = "offcanvas-body";
            /// <summary>Returns <c>offcanvas-title</c>.</summary>
            public const string Title = "offcanvas-title";

            /// <summary>Returns <c>offcanvas-start</c>.</summary>
            public const string Start = "offcanvas-start";
            /// <summary>Returns <c>offcanvas-end</c>.</summary>
            public const string End = "offcanvas-end";
            /// <summary>Returns <c>offcanvas-top</c>.</summary>
            public const string Top = "offcanvas-top";
            /// <summary>Returns <c>offcanvas-bottom</c>.</summary>
            public const string Bottom = "offcanvas-bottom";
        }
    }
}
