namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>
        /// Provides Bootstrap modal-related CSS class names and helper methods for building modal components.
        /// </summary>
        /// <remarks>This static class centralizes commonly used Bootstrap modal structure, sizing, and behavior
        /// class names. It also provides helper methods for generating responsive modal classes, enabling consistent
        /// and flexible modal implementations in UI components.</remarks>
        public static class Modal
        {
            /// <summary>The modal base class; alias for ModalBase.</summary>
            public const string Base = ModalBase;

            /// <summary>Returns <c>modal</c>.</summary>
            public const string ModalBase = "modal";
            /// <summary>Returns <c>modal-dialog</c>.</summary>
            public const string Dialog = "modal-dialog";
            /// <summary>Returns <c>modal-content</c>.</summary>
            public const string Content = "modal-content";
            /// <summary>Returns <c>modal-header</c>.</summary>
            public const string Header = "modal-header";
            /// <summary>Returns <c>modal-body</c>.</summary>
            public const string Body = "modal-body";
            /// <summary>Returns <c>modal-footer</c>.</summary>
            public const string Footer = "modal-footer";
            /// <summary>Returns <c>modal-title</c>.</summary>
            public const string Title = "modal-title";
            /// <summary>Returns <c>modal-backdrop</c>.</summary>
            public const string Backdrop = "modal-backdrop";

            /// <summary>Returns <c>modal-dialog-centered</c>.</summary>
            public const string DialogCentered = "modal-dialog-centered";
            /// <summary>Returns <c>modal-dialog-scrollable</c>.</summary>
            public const string DialogScrollable = "modal-dialog-scrollable";

            /// <summary>Returns <c>modal-sm</c>.</summary>
            public const string Sm = "modal-sm";
            /// <summary>Returns <c>modal-lg</c>.</summary>
            public const string Lg = "modal-lg";
            /// <summary>Returns <c>modal-xl</c>.</summary>
            public const string Xl = "modal-xl";
            /// <summary>Returns <c>modal-xxl</c>, available in Bootstrap 5.3.9.</summary>
            public const string Xxl = "modal-xxl";
            /// <summary>Returns <c>modal-fullscreen</c>.</summary>
            public const string Fullscreen = "modal-fullscreen";

            /// <summary>
            /// Returns the CSS class name for a fullscreen modal at the specified breakpoint.
            /// </summary>
            /// <remarks>Use this method to generate responsive fullscreen modal classes such as
            /// <c>modal-fullscreen</c> or <c>modal-fullscreen-md-down</c>, typically for controlling modal sizing
            /// behavior across different viewport sizes.</remarks>
            /// <param name="bp">The breakpoint at which the fullscreen behavior should apply.</param>
            /// <returns>A string containing the CSS class name representing the fullscreen modal behavior.</returns>
            public static string FullscreenAt(Breakpoint bp)
            {
                if (bp == Breakpoint.None)
                    return Fullscreen;

                return $"modal-fullscreen-{Bp(bp)}-down";
            }
        }
    }
}
