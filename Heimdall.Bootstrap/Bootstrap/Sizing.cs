namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides constants for working with Bootstrap sizing utility CSS classes.
        /// </summary>
        /// <remarks>
        /// Use the members of this class to control element dimensions, including width, height,
        /// viewport-based sizing, and maximum sizing constraints.
        /// 
        /// These utilities are commonly used when building responsive layouts or enforcing
        /// consistent sizing behavior across components.
        /// 
        /// This class is static and cannot be instantiated.
        /// </remarks>
        public static class Sizing
        {
            // width
            /// <summary>Returns <c>w-25</c>.</summary>
            public const string W25 = "w-25";
            /// <summary>Returns <c>w-50</c>.</summary>
            public const string W50 = "w-50";
            /// <summary>Returns <c>w-75</c>.</summary>
            public const string W75 = "w-75";
            /// <summary>Returns <c>w-100</c>.</summary>
            public const string W100 = "w-100";
            /// <summary>Returns <c>w-auto</c>.</summary>
            public const string WAuto = "w-auto";

            // height
            /// <summary>Returns <c>h-25</c>.</summary>
            public const string H25 = "h-25";
            /// <summary>Returns <c>h-50</c>.</summary>
            public const string H50 = "h-50";
            /// <summary>Returns <c>h-75</c>.</summary>
            public const string H75 = "h-75";
            /// <summary>Returns <c>h-100</c>.</summary>
            public const string H100 = "h-100";
            /// <summary>Returns <c>h-auto</c>.</summary>
            public const string HAuto = "h-auto";

            // viewport sizing
            /// <summary>Returns <c>vw-100</c>.</summary>
            public const string Vw100 = "vw-100";
            /// <summary>Returns <c>vh-100</c>.</summary>
            public const string Vh100 = "vh-100";
            /// <summary>Returns <c>min-vw-100</c>.</summary>
            public const string MinVw100 = "min-vw-100";
            /// <summary>Returns <c>min-vh-100</c>.</summary>
            public const string MinVh100 = "min-vh-100";

            // max sizing
            /// <summary>Returns <c>mw-100</c>.</summary>
            public const string Mw100 = "mw-100";
            /// <summary>Returns <c>mh-100</c>.</summary>
            public const string Mh100 = "mh-100";
        }
    }
}