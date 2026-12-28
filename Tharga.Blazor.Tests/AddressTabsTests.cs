using Bunit;
using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Tharga.Blazor.Features.Tabs;

namespace Tharga.Blazor.Tests;

public class AddressTabsTests : BunitContext
{
    private const string Page = "http://localhost/api";

    private static readonly Tab _keys = new("keys");
    private static readonly Tab _rest = new("rest");
    private static readonly Tab _mcp = new("mcp");

    private readonly BunitNavigationManager _navigation;

    public AddressTabsTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        _navigation = Services.GetRequiredService<BunitNavigationManager>();
    }

    private IRenderedComponent<Host> RenderAt(string address, params Tab[] tabs)
    {
        _navigation.NavigateTo(address);

        return Render<Host>(parameters => parameters.Add(x => x.Tabs, tabs));
    }

    private static void Show(IRenderedComponent<Host> page, params Tab[] tabs) => page.Render(parameters => parameters.Add(x => x.Tabs, tabs));

    private static string OpenTab(IRenderedComponent<Host> page) => page.Find("p[data-content]").TextContent;

    private static string[] Titles(IRenderedComponent<Host> page) => [.. page.FindAll("[role=tab]").Select(x => x.TextContent.Trim())];

    private static void Click(IRenderedComponent<Host> page, string name) => page.FindAll("[role=tab]").Single(x => x.TextContent.Trim() == name).Click();

    [Fact]
    public void WithoutATabInTheAddress_TheFirstIsOpen()
    {
        var page = RenderAt("/api", _keys, _rest, _mcp);

        Assert.Equal(["keys", "rest", "mcp"], Titles(page));
        Assert.Equal("keys", OpenTab(page));
    }

    [Theory]
    [InlineData("/api?tab=mcp")]
    [InlineData("/api?tab=MCP")]
    [InlineData("/api?team=a&tab=mcp#top")]
    public void ALinkToATab_OpensIt(string address)
    {
        var page = RenderAt(address, _keys, _rest, _mcp);

        Assert.Equal("mcp", OpenTab(page));
    }

    [Fact]
    public void ChangingTab_PutsItInTheAddress_AndReplacesTheHistoryEntry()
    {
        var page = RenderAt("/api", _keys, _rest, _mcp);

        Click(page, "rest");

        Assert.Equal($"{Page}?tab=rest", _navigation.Uri);
        Assert.True(_navigation.History.First().Options.ReplaceHistoryEntry);
        Assert.Equal("rest", OpenTab(page));
    }

    [Fact]
    public void ChangingTab_NavigatesOnce()
    {
        var page = RenderAt("/api", _keys, _rest, _mcp);
        var navigations = 0;
        _navigation.LocationChanged += (_, _) => navigations++;

        Click(page, "rest");

        Assert.Equal(1, navigations);
    }

    [Fact]
    public void TheFirstTab_IsLeftOutOfTheAddress()
    {
        var page = RenderAt("/api?tab=rest", _keys, _rest, _mcp);

        Click(page, "keys");

        Assert.Equal(Page, _navigation.Uri);
        Assert.Equal("keys", OpenTab(page));
    }

    [Fact]
    public void OtherQueryParameters_AreKept()
    {
        var page = RenderAt("/api?team=a%20b&page=2", _keys, _rest, _mcp);

        Click(page, "mcp");
        Assert.Equal($"{Page}?team=a%20b&page=2&tab=mcp", _navigation.Uri);

        Click(page, "keys");
        Assert.Equal($"{Page}?team=a%20b&page=2", _navigation.Uri);
    }

    [Fact]
    public void AnUnknownName_OpensTheFirstTab()
    {
        var page = RenderAt("/api?tab=gone", _keys, _rest);

        Assert.Equal("keys", OpenTab(page));
    }

    [Fact]
    public void ATabThatIsNotVisible_IsNotShown_AndALinkToItOpensTheFirstVisible()
    {
        var page = RenderAt("/api?tab=keys", _keys with { Visible = false }, _rest, _mcp);

        Assert.Equal(["rest", "mcp"], Titles(page));
        Assert.Equal("rest", OpenTab(page));
    }

    [Fact]
    public void WithNoVisibleTab_NothingIsShown()
    {
        var page = RenderAt("/api", _keys with { Visible = false });

        Assert.Empty(Titles(page));
    }

    [Fact]
    public void ALinkFollowedOnThePage_OpensItsTab()
    {
        var page = RenderAt("/api", _keys, _rest, _mcp);
        Click(page, "rest");

        page.InvokeAsync(() => _navigation.NavigateTo("/api?tab=mcp"));
        Assert.Equal("mcp", OpenTab(page));

        page.InvokeAsync(() => _navigation.NavigateTo("/api"));
        Assert.Equal("keys", OpenTab(page));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ATabThatComesFirst_LeavesTheOpenTabOpen(bool hidden)
    {
        var page = hidden ? RenderAt("/api?tab=mcp", _keys with { Visible = false }, _rest, _mcp) : RenderAt("/api?tab=mcp", _rest, _mcp);

        Show(page, _keys, _rest, _mcp);

        Assert.Equal(["keys", "rest", "mcp"], Titles(page));
        Assert.Equal("mcp", OpenTab(page));
    }

    [Fact]
    public void ATabThatComesFirst_LeavesAChosenFirstTabOpen_AndPutsItInTheAddress()
    {
        var page = RenderAt("/api?tab=mcp", _rest, _mcp);
        Click(page, "rest");
        Assert.Equal(Page, _navigation.Uri);

        Show(page, _keys, _rest, _mcp);

        Assert.Equal("rest", OpenTab(page));
        Assert.Equal($"{Page}?tab=rest", _navigation.Uri);
    }

    [Fact]
    public void ATabThatComesFirst_IsOpened_WhenTheUserChoseNone()
    {
        var page = RenderAt("/api", _rest, _mcp);

        Show(page, _keys, _rest, _mcp);

        Assert.Equal("keys", OpenTab(page));
        Assert.Equal(Page, _navigation.Uri);
    }

    [Fact]
    public void WhenTheOpenTabGoes_TheFirstIsOpened_AndItOpensAgainWhenItReturns()
    {
        var page = RenderAt("/api", _keys, _rest, _mcp);
        Click(page, "mcp");

        Show(page, _keys, _rest);
        Assert.Equal("keys", OpenTab(page));

        Show(page, _keys, _rest, _mcp);
        Assert.Equal("mcp", OpenTab(page));
    }

    [Fact]
    public void ANewTextOrContent_IsShown()
    {
        var page = RenderAt("/api", _keys, _rest);

        Show(page, _keys with { Text = "Nycklar", Content = "changed" }, _rest);

        Assert.Equal(["Nycklar", "rest"], Titles(page));
        Assert.Equal("changed", OpenTab(page));
    }

    [Fact]
    public void TwoRows_KeepTheirOwnTab()
    {
        _navigation.NavigateTo("/api?tab=rest&view=mcp");
        var first = Render<Host>(parameters => parameters.Add(x => x.Tabs, [_keys, _rest, _mcp]));
        var second = Render<Host>(parameters => parameters.Add(x => x.Tabs, [_keys, _rest, _mcp]).Add(x => x.QueryParameter, "view"));

        Assert.Equal("rest", OpenTab(first));
        Assert.Equal("mcp", OpenTab(second));

        Click(second, "rest");
        Assert.Equal($"{Page}?tab=rest&view=rest", _navigation.Uri);

        Click(first, "mcp");
        Assert.Equal($"{Page}?tab=mcp&view=rest", _navigation.Uri);
        Assert.Equal("rest", OpenTab(second));
    }

    [Fact]
    public void LeavingThePage_DoesNotChangeTheTab()
    {
        var page = RenderAt("/api?tab=mcp", _keys, _rest, _mcp);

        page.InvokeAsync(() => _navigation.NavigateTo("/team"));

        Assert.Equal("mcp", OpenTab(page));
        Assert.Equal("http://localhost/team", _navigation.Uri);
    }

    [Fact]
    public void OtherParameters_AreGivenToRadzenTabs()
    {
        _navigation.NavigateTo("/api");

        var page = Render<AddressTabs>(parameters => parameters
            .AddUnmatched("Style", "max-width: 40rem")
            .AddChildContent<AddressTab>(tab => tab.Add(x => x.Name, "keys").Add(x => x.Text, "Keys")));

        Assert.Contains("max-width: 40rem", page.Find(".rz-tabview").GetAttribute("style"));
    }

    [Fact]
    public void ATabOutsideTheRow_SaysWhereItBelongs()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Render<AddressTab>(parameters => parameters.Add(x => x.Name, "keys")));

        Assert.Contains(nameof(AddressTabs), error.Message);
    }

    private sealed record Tab(string Name)
    {
        public string Text { get; init; } = Name;
        public string Content { get; init; } = Name;
        public bool Visible { get; init; } = true;
    }

    private sealed class Host : ComponentBase
    {
        [Parameter] public Tab[] Tabs { get; set; } = [];
        [Parameter] public string? QueryParameter { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<AddressTabs>(0);
            if (QueryParameter != null) builder.AddComponentParameter(1, nameof(AddressTabs.QueryParameter), QueryParameter);
            builder.AddComponentParameter(2, nameof(AddressTabs.ChildContent), (RenderFragment)(content =>
            {
                foreach (var tab in Tabs)
                {
                    content.OpenComponent<AddressTab>(3);
                    content.SetKey(tab.Name);
                    content.AddComponentParameter(4, nameof(AddressTab.Name), tab.Name);
                    content.AddComponentParameter(5, nameof(AddressTab.Text), tab.Text);
                    content.AddComponentParameter(6, nameof(AddressTab.Visible), tab.Visible);
                    content.AddComponentParameter(7, nameof(AddressTab.ChildContent), (RenderFragment)(body => body.AddMarkupContent(8, $"<p data-content>{tab.Content}</p>")));
                    content.CloseComponent();
                }
            }));
            builder.CloseComponent();
        }
    }
}
