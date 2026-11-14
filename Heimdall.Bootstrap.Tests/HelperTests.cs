using Bs = Heimdall.Bootstrap.Bootstrap;

namespace Heimdall.Bootstrap.Tests;

public class HelperTests
{
    [Fact]
    public void CompositionHandlesAllHtmlWhitespaceAndPreservesFirstOccurrence()
    {
        Assert.Equal("btn btn-primary active", Bs.Css(null, "", " \t\r\n\f", "btn\tbtn-primary", "btn\nactive\rbtn-primary"));
        Assert.Equal("btn btn-primary btn", Bs.CssOrdered("btn\fbtn-primary", "btn"));
        Assert.Equal("x\u00a0y x", Bs.Css("x\u00a0y", "x"));
        Assert.Equal("\u00a0", Bs.Css("\u00a0"));
        Assert.Equal("", Bs.Css(null!));
        Assert.Equal("", Bs.CssOrdered(null!));
    }

    [Fact]
    public void OffsetsDistinguishNoOffsetFromResponsiveReset()
    {
        Assert.Equal("", Bs.Layout.Offset(0));
        Assert.Equal("offset-md-0", Bs.Layout.Offset(0, Bs.Breakpoint.Md));
        Assert.Equal("offset-11", Bs.Layout.Offset(11));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Layout.Offset(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Layout.Offset(12));
    }

    [Fact]
    public void ResponsiveHelpersUseBootstrapBreakpointOrdering()
    {
        Assert.Equal("col-lg", Bs.Layout.ColAt(Bs.Breakpoint.Lg));
        Assert.Equal("row-cols-md-auto", Bs.Layout.RowColsAuto(Bs.Breakpoint.Md));
        Assert.Equal("flex-lg-grow-1", Bs.Flex.Grow(1, Bs.Breakpoint.Lg));
        Assert.Equal("flex-sm-shrink-0", Bs.Flex.Shrink(0, Bs.Breakpoint.Sm));
        Assert.Equal("flex-md-fill", Bs.Flex.FillAt(Bs.Breakpoint.Md));
        Assert.Equal("order-xl-5", Bs.Flex.Order(5, Bs.Breakpoint.Xl));
        Assert.Equal("order-xxl-first", Bs.Flex.OrderFirstAt(Bs.Breakpoint.Xxl));
        Assert.Equal("order-last", Bs.Flex.OrderLastAt(Bs.Breakpoint.None));
        Assert.Equal("align-content-md-between", Bs.Flex.AlignContent(Bs.AlignContentKind.Between, Bs.Breakpoint.Md));
        Assert.Equal("object-fit-lg-cover", Bs.Media.ObjectFit(Bs.ObjectFitKind.Cover, Bs.Breakpoint.Lg));
        Assert.Equal("offcanvas-lg", Bs.Offcanvas.At(Bs.Breakpoint.Lg));
        Assert.Equal("offcanvas", Bs.Offcanvas.At(Bs.Breakpoint.None));
        Assert.Equal("d-print-none", Bs.Display.Print(Bs.DisplayKind.None));
    }

    [Fact]
    public void NewHelpersRejectUnsupportedValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Flex.Grow(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Flex.Shrink(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Flex.Order(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Flex.AlignContent((Bs.AlignContentKind)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Media.ObjectFit((Bs.ObjectFitKind)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Layout.ColAt((Bs.Breakpoint)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Offcanvas.At((Bs.Breakpoint)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Display.Print((Bs.DisplayKind)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.FocusRing.Variant(Bs.Color.Body));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Link.Variant(Bs.Color.Transparent));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Link.Opacity(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bs.Link.UnderlineOpacity(30));
    }

    [Fact]
    public void CommonRecipesComposeWithoutDuplicateBaseClasses()
    {
        Assert.Equal("btn btn-primary btn-sm", Bs.Css(Bs.Btn.Base, Bs.Btn.Primary, Bs.Btn.Sm));
        Assert.Equal("focus-ring focus-ring-primary", Bs.Css(Bs.FocusRing.Base, Bs.FocusRing.Variant(Bs.Color.Primary)));
        Assert.Equal("link-underline-opacity-0-hover", Bs.Link.UnderlineOpacity(0, hover: true));
        Assert.Equal("modal", Bs.Modal.Base);
        Assert.Equal("toast", Bs.Toast.Base);
        Assert.Equal("btn-close", Bs.CloseButton.Base);
        Assert.Equal("data-bs-theme", Bs.Attributes.Theme);
        Assert.Equal("dark", Bs.Attributes.ThemeValues.Dark);
    }
}
