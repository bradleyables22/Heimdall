namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides CSS class name constants for styling accordion components in user interfaces.
        /// </summary>
        /// <remarks>Use these constants to apply consistent and maintainable class names when building or
        /// customizing accordion elements, such as items, headers, buttons, and bodies. This class is intended to reduce
        /// errors from hard-coded strings and to facilitate updates if class names change.</remarks>
        public static class Accordion
        {
            /// <summary>Returns <c>accordion</c>.</summary>
            public const string Base = "accordion";
            /// <summary>Returns <c>accordion-item</c>.</summary>
            public const string Item = "accordion-item";
            /// <summary>Returns <c>accordion-header</c>.</summary>
            public const string Header = "accordion-header";
            /// <summary>Returns <c>accordion-button</c>.</summary>
            public const string Button = "accordion-button";
            /// <summary>Returns <c>accordion-collapse</c>.</summary>
            public const string Collapse = "accordion-collapse";
            /// <summary>Returns <c>accordion-body</c>.</summary>
            public const string Body = "accordion-body";
            /// <summary>Returns <c>accordion-flush</c>.</summary>
            public const string Flush = "accordion-flush";

            /// <summary>Returns <c>collapsed</c>.</summary>
            public const string ButtonCollapsed = "collapsed";
        }
    }
}
