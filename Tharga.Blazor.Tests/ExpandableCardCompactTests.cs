using Bunit;
using Microsoft.AspNetCore.Components;

namespace Tharga.Blazor.Tests;

public class ExpandableCardCompactTests : BunitContext
{
    private const string TitleBarSelector = "div[style*=\"cursor: pointer\"]";
    private const string BodySelector = "div[style*=\"margin-top\"]";
    private const string RegularHeaderPadding = "padding: 1rem;";
    private const string CompactHeaderPadding = "padding: 0.5rem 0.75rem;";
    private const string RegularBodyMargin = "margin-top: calc(2 * var(--rz-card-padding))";
    private const string CompactBodyMargin = "margin-top: calc(1.5 * var(--rz-card-padding))";

    public ExpandableCardCompactTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        SetRendererInfo(new RendererInfo("Server", isInteractive: true));
    }

    private IRenderedComponent<ExpandableCard> RenderCard(bool? compact = null, ExpandableCardDefaults? defaults = null)
    {
        return Render<ExpandableCard>(parameters =>
        {
            parameters.Add(x => x.Text, "Settings");
            parameters.Add(x => x.Selected, true);
            parameters.Add(x => x.AllowSaveState, false);
            parameters.AddChildContent("<p>body</p>");
            if (compact.HasValue) parameters.Add(x => x.Compact, compact);
            if (defaults != null) parameters.AddCascadingValue(defaults);
        });
    }

    private static string? HeaderStyle(IRenderedComponent<ExpandableCard> card) => card.Find(TitleBarSelector).GetAttribute("style");

    private static string? BodyStyle(IRenderedComponent<ExpandableCard> card) => card.Find(BodySelector).GetAttribute("style");

    [Fact]
    public void WithoutCompact_TheCardLooksAsBefore()
    {
        var card = RenderCard();

        Assert.Contains(RegularHeaderPadding, HeaderStyle(card));
        Assert.Contains(RegularBodyMargin, BodyStyle(card));
    }

    [Fact]
    public void Compact_SlimsTheHeaderAndTheBodyMargin()
    {
        var card = RenderCard(compact: true);

        Assert.Contains(CompactHeaderPadding, HeaderStyle(card));
        Assert.Contains(CompactBodyMargin, BodyStyle(card));
    }

    [Fact]
    public void CascadingDefaults_MakeTheCardCompact()
    {
        var card = RenderCard(defaults: new ExpandableCardDefaults { Compact = true });

        Assert.Contains(CompactHeaderPadding, HeaderStyle(card));
    }

    [Fact]
    public void ValueOnTheCard_WinsOverCompactDefaults()
    {
        var card = RenderCard(compact: false, defaults: new ExpandableCardDefaults { Compact = true });

        Assert.Contains(RegularHeaderPadding, HeaderStyle(card));
    }

    [Fact]
    public void ValueOnTheCard_WinsOverRegularDefaults()
    {
        var card = RenderCard(compact: true, defaults: new ExpandableCardDefaults { Compact = false });

        Assert.Contains(CompactHeaderPadding, HeaderStyle(card));
    }

    [Fact]
    public void Compact_KeepsTheTitleBarClickable()
    {
        var card = RenderCard(compact: true);

        card.Find(TitleBarSelector).Click();

        Assert.DoesNotContain("<p>body</p>", card.Markup);
    }
}
