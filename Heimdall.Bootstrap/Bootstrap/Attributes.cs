namespace Heimdall.Bootstrap
{
    public static partial class Bootstrap
    {
        /// <summary>Bootstrap attribute names for use with any HTML renderer. Values must be attribute-encoded by the caller's renderer.</summary>
        /// <remarks>These constants do not initialize JavaScript or generate HTML. Supply the application's own Bootstrap assets.</remarks>
        public static class Attributes
        {
            /// <summary>Component activation attribute: data-bs-toggle.</summary>
            public const string Toggle = "data-bs-toggle";
            /// <summary>Component target selector attribute: data-bs-target.</summary>
            public const string Target = "data-bs-target";
            /// <summary>Component dismissal attribute: data-bs-dismiss.</summary>
            public const string Dismiss = "data-bs-dismiss";
            /// <summary>Color-mode attribute: data-bs-theme. Use ThemeValues.Light or ThemeValues.Dark.</summary>
            public const string Theme = "data-bs-theme";
            /// <summary>Tooltip or popover title attribute: data-bs-title.</summary>
            public const string Title = "data-bs-title";
            /// <summary>Popover content attribute: data-bs-content.</summary>
            public const string Content = "data-bs-content";
            /// <summary>Tooltip or popover placement attribute: data-bs-placement.</summary>
            public const string Placement = "data-bs-placement";
            /// <summary>Tooltip or popover activation events attribute: data-bs-trigger.</summary>
            public const string Trigger = "data-bs-trigger";
            /// <summary>Tooltip or popover container selector attribute: data-bs-container.</summary>
            public const string Container = "data-bs-container";
            /// <summary>Component-specific custom CSS class attribute: data-bs-custom-class.</summary>
            public const string CustomClass = "data-bs-custom-class";
            /// <summary>Modal or offcanvas backdrop option attribute: data-bs-backdrop.</summary>
            public const string Backdrop = "data-bs-backdrop";
            /// <summary>Escape-key behavior attribute: data-bs-keyboard.</summary>
            public const string Keyboard = "data-bs-keyboard";
            /// <summary>Collapse parent selector attribute: data-bs-parent.</summary>
            public const string Parent = "data-bs-parent";
            /// <summary>Toast automatic dismissal option attribute: data-bs-autohide.</summary>
            public const string Autohide = "data-bs-autohide";
            /// <summary>Component delay option attribute: data-bs-delay.</summary>
            public const string Delay = "data-bs-delay";
            /// <summary>Component animation option attribute: data-bs-animation.</summary>
            public const string Animation = "data-bs-animation";
            /// <summary>Offcanvas body scrolling option attribute: data-bs-scroll.</summary>
            public const string Scroll = "data-bs-scroll";
            /// <summary>Carousel ride option attribute: data-bs-ride.</summary>
            public const string Ride = "data-bs-ride";
            /// <summary>Carousel slide direction attribute: data-bs-slide.</summary>
            public const string Slide = "data-bs-slide";
            /// <summary>Carousel slide index attribute: data-bs-slide-to.</summary>
            public const string SlideTo = "data-bs-slide-to";

            /// <summary>Values for the data-bs-toggle attribute.</summary>
            public static class ToggleValues
            {
                /// <summary>Activates a button toggle.</summary>
                public const string Button = "button";
                /// <summary>Activates a collapse trigger.</summary>
                public const string Collapse = "collapse";
                /// <summary>Activates a dropdown trigger.</summary>
                public const string Dropdown = "dropdown";
                /// <summary>Activates a modal trigger.</summary>
                public const string Modal = "modal";
                /// <summary>Activates an offcanvas trigger.</summary>
                public const string Offcanvas = "offcanvas";
                /// <summary>Marks a tooltip trigger; explicit JavaScript initialization is required.</summary>
                public const string Tooltip = "tooltip";
                /// <summary>Marks a popover trigger; explicit JavaScript initialization is required.</summary>
                public const string Popover = "popover";
                /// <summary>Activates a tab trigger.</summary>
                public const string Tab = "tab";
                /// <summary>Activates a pill trigger.</summary>
                public const string Pill = "pill";
                /// <summary>Activates a list tab trigger.</summary>
                public const string List = "list";
            }

            /// <summary>Values for the data-bs-dismiss attribute.</summary>
            public static class DismissValues
            {
                /// <summary>Dismisses an alert.</summary>
                public const string Alert = "alert";
                /// <summary>Dismisses a modal.</summary>
                public const string Modal = "modal";
                /// <summary>Dismisses an offcanvas panel.</summary>
                public const string Offcanvas = "offcanvas";
                /// <summary>Dismisses a toast.</summary>
                public const string Toast = "toast";
            }

            /// <summary>Built-in values for data-bs-theme. System preference selection belongs to the application.</summary>
            public static class ThemeValues
            {
                /// <summary>The light color mode.</summary>
                public const string Light = "light";
                /// <summary>The dark color mode.</summary>
                public const string Dark = "dark";
            }
        }
    }
}
