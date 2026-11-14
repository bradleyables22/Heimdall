namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides Bootstrap interaction-related CSS class names for controlling user interaction behaviors.
        /// </summary>
        /// <remarks>This static class centralizes commonly used Bootstrap interaction utility class names, including
        /// user selection control, pointer event handling, and collapse behavior. It is intended to simplify the process
        /// of applying consistent interaction-related styling in UI components.</remarks>
        public static class Interaction
        {
            /// <summary>Returns <c>user-select-all</c>.</summary>
            public const string UserSelectAll = "user-select-all";
            /// <summary>Returns <c>user-select-auto</c>.</summary>
            public const string UserSelectAuto = "user-select-auto";
            /// <summary>Returns <c>user-select-none</c>.</summary>
            public const string UserSelectNone = "user-select-none";

            /// <summary>Returns <c>pe-none</c>.</summary>
            public const string PeNone = "pe-none";
            /// <summary>Returns <c>pe-auto</c>.</summary>
            public const string PeAuto = "pe-auto";

            /// <summary>Returns <c>collapse</c>.</summary>
            public const string Collapse = "collapse";
        }
    }
}