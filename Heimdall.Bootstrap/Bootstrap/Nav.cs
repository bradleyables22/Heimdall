namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides Bootstrap navigation-related CSS class names for building nav components.
        /// </summary>
        /// <remarks>This static class centralizes commonly used Bootstrap nav class names, including base navigation,
        /// items, links, and layout variants such as tabs and pills. It is intended to simplify the process of applying
        /// consistent navigation styling across UI components.</remarks>
        public static class Nav
        {
            /// <summary>Returns <c>nav nav-underline</c>; includes the base class.</summary>
            public const string Underline = "nav nav-underline";
            /// <summary>Returns <c>tab-content</c>.</summary>
            public const string TabContent = "tab-content";
            /// <summary>Returns <c>tab-pane</c>.</summary>
            public const string TabPane = "tab-pane";

            /// <summary>Returns <c>nav</c>.</summary>
            public const string Base = "nav";
            /// <summary>Returns <c>nav-item</c>.</summary>
            public const string Item = "nav-item";
            /// <summary>Returns <c>nav-link</c>.</summary>
            public const string Link = "nav-link";
            /// <summary>Returns <c>nav nav-tabs</c>; includes the base class.</summary>
            public const string Tabs = "nav nav-tabs";
            /// <summary>Returns <c>nav nav-pills</c>; includes the base class.</summary>
            public const string Pills = "nav nav-pills";
            /// <summary>Returns <c>nav-fill</c>.</summary>
            public const string Fill = "nav-fill";
            /// <summary>Returns <c>nav-justified</c>.</summary>
            public const string Justified = "nav-justified";

        }
    }
}