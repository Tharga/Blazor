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

    private static string OpenTab(IRenderedComponent<IComponent> page) => page.Find("p[data-content]").TextContent;

    private static string[] Titles(IRenderedComponent<IComponent> page) => [.. page.FindAll("[role=tab]").Select(x => x.TextContent.Trim())];

    private static void Click(IRenderedComponent<IComponent> page, string name) => page.FindAll("[role=tab]").Single(x => x.TextContent.Trim() == name).Click();

    private static void Open(IRenderedComponent<Bound> page, string name) => page.InvokeAsync(() => page.Instance.Open(name));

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

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void WithoutAQueryParameter_TheAddressIsLeftAlone(string? queryParameter)
    {
        _navigation.NavigateTo("/api?tab=mcp");
        var navigations = 0;
        _navigation.LocationChanged += (_, _) => navigations++;

        var page = Render<Bound>(parameters => parameters.Add(x => x.QueryParameter, queryParameter));
        Assert.Equal("keys", OpenTab(page));

        Click(page, "rest");

        Assert.Equal("rest", OpenTab(page));
        Assert.Equal(0, navigations);
    }

    [Fact]
    public void WithoutAQueryParameter_TheOpenTabStaysWhenTheAddressChanges()
    {
        _navigation.NavigateTo("/api");
        var page = Render<Bound>(parameters => parameters.Add(x => x.QueryParameter, null));
        Click(page, "rest");

        page.InvokeAsync(() => _navigation.NavigateTo("/api/other?tab=mcp"));
        page.Render();

        Assert.Equal("rest", OpenTab(page));
    }

    [Fact]
    public void ADefaultTab_IsOpened_AndLeftOutOfTheAddress()
    {
        _navigation.NavigateTo("/api");
        var page = Render<Bound>(parameters => parameters.Add(x => x.Default, "rest"));
        Assert.Equal("rest", OpenTab(page));
        Assert.Equal(Page, _navigation.Uri);

        Click(page, "keys");
        Assert.Equal($"{Page}?tab=keys", _navigation.Uri);
        Assert.Equal("keys", OpenTab(page));

        Click(page, "rest");
        Assert.Equal(Page, _navigation.Uri);
        Assert.Equal("rest", OpenTab(page));
    }

    [Fact]
    public void ATabInTheAddress_ComesBeforeTheDefault()
    {
        _navigation.NavigateTo("/api?tab=keys");

        var page = Render<Bound>(parameters => parameters.Add(x => x.Default, "rest"));

        Assert.Equal("keys", OpenTab(page));
    }

    [Fact]
    public void ADefaultThatIsNotThere_IsTheFirst()
    {
        _navigation.NavigateTo("/api");

        var page = Render<Bound>(parameters => parameters.Add(x => x.Default, "gone"));

        Assert.Equal("keys", OpenTab(page));
    }

    [Fact]
    public void ANewDefault_LeavesAChosenTabOpen_AndPutsItInTheAddress()
    {
        _navigation.NavigateTo("/api?tab=rest");
        var page = Render<Bound>();
        Click(page, "keys");
        Assert.Equal(Page, _navigation.Uri);

        page.Render(parameters => parameters.Add(x => x.Default, "mcp"));

        Assert.Equal("keys", OpenTab(page));
        Assert.Equal($"{Page}?tab=keys", _navigation.Uri);
    }

    [Theory]
    [InlineData("tab")]
    [InlineData(null)]
    public void ATabOpenedFromCode_IsOpened(string? queryParameter)
    {
        _navigation.NavigateTo("/api");
        var page = Render<Bound>(parameters => parameters.Add(x => x.QueryParameter, queryParameter));

        Open(page, "MCP");

        Assert.Equal("mcp", OpenTab(page));
        Assert.Equal(queryParameter == null ? Page : $"{Page}?tab=mcp", _navigation.Uri);
    }

    [Fact]
    public void ATabOpenedFromCode_CanBeOpenedAgain_AfterTheUserLeftIt()
    {
        _navigation.NavigateTo("/api");
        var page = Render<Bound>();
        Open(page, "mcp");
        Click(page, "rest");
        Assert.Equal("rest", OpenTab(page));

        Open(page, "mcp");

        Assert.Equal("mcp", OpenTab(page));
        Assert.Equal($"{Page}?tab=mcp", _navigation.Uri);
    }

    [Fact]
    public void TheTabToStartOn_IsOpened_AndPutInTheAddress()
    {
        _navigation.NavigateTo("/api");

        var page = Render<Bound>(parameters => parameters.Add(x => x.Start, "rest"));

        Assert.Equal("rest", OpenTab(page));
        Assert.Equal($"{Page}?tab=rest", _navigation.Uri);
        Assert.Empty(page.Instance.Changes);
    }

    [Fact]
    public void ATabInTheAddress_ComesBeforeTheOneToStartOn_AndIsReported()
    {
        _navigation.NavigateTo("/api?tab=mcp");

        var page = Render<Bound>(parameters => parameters.Add(x => x.Start, "rest"));

        Assert.Equal("mcp", OpenTab(page));
        Assert.Equal(["mcp"], page.Instance.Changes);
        Assert.Equal($"{Page}?tab=mcp", _navigation.Uri);
    }

    [Theory]
    [InlineData("tab")]
    [InlineData(null)]
    public void EveryChange_IsReportedOnce(string? queryParameter)
    {
        _navigation.NavigateTo("/api");
        var page = Render<Bound>(parameters => parameters.Add(x => x.QueryParameter, queryParameter).Add(x => x.Start, "keys"));

        Click(page, "rest");
        Open(page, "mcp");
        Click(page, "keys");

        Assert.Equal(["rest", "keys"], page.Instance.Changes);
    }

    [Fact]
    public void ALinkFollowedOnThePage_IsReported()
    {
        _navigation.NavigateTo("/api");
        var page = Render<Bound>(parameters => parameters.Add(x => x.Start, "keys"));

        page.InvokeAsync(() => _navigation.NavigateTo("/api?tab=mcp"));
        page.InvokeAsync(() => _navigation.NavigateTo("/api"));

        Assert.Equal(["mcp", "keys"], page.Instance.Changes);
        Assert.Equal("keys", OpenTab(page));
        Assert.Equal(Page, _navigation.Uri);
    }

    [Fact]
    public void ATabThatComesLate_IsOpened_WhenItIsTheOneToStartOn()
    {
        _navigation.NavigateTo("/api");
        var page = Render<Bound>(parameters => parameters.Add(x => x.Tabs, [_keys, _rest]).Add(x => x.Start, "mcp"));
        Assert.Equal("keys", OpenTab(page));

        page.Render(parameters => parameters.Add(x => x.Tabs, [_keys, _rest, _mcp]));

        Assert.Equal("mcp", OpenTab(page));
        Assert.Equal(["keys", "mcp"], page.Instance.Changes);
    }

    [Fact]
    public void AnotherRender_DoesNotOpenTheTabFromCodeAgain()
    {
        _navigation.NavigateTo("/api");
        var page = Render<AddressTabs>(parameters => parameters.Add(x => x.Selected, "rest").Add(x => x.ChildContent, Row(_keys, _rest, _mcp)));
        page.FindAll("[role=tab]").Single(x => x.TextContent.Trim() == "mcp").Click();

        page.Render(parameters => parameters.Add(x => x.Selected, "rest"));

        Assert.Equal("mcp", page.Find("p[data-content]").TextContent);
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

    private static RenderFragment Row(params Tab[] tabs) => content =>
    {
        foreach (var tab in tabs)
        {
            content.OpenComponent<AddressTab>(0);
            content.SetKey(tab.Name);
            content.AddComponentParameter(1, nameof(AddressTab.Name), tab.Name);
            content.AddComponentParameter(2, nameof(AddressTab.Text), tab.Text);
            content.AddComponentParameter(3, nameof(AddressTab.Visible), tab.Visible);
            content.AddComponentParameter(4, nameof(AddressTab.ChildContent), (RenderFragment)(body => body.AddMarkupContent(5, $"<p data-content>{tab.Content}</p>")));
            content.CloseComponent();
        }
    };

    private sealed class Host : ComponentBase
    {
        [Parameter] public Tab[] Tabs { get; set; } = [];
        [Parameter] public string? QueryParameter { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<AddressTabs>(0);
            if (QueryParameter != null) builder.AddComponentParameter(1, nameof(AddressTabs.QueryParameter), QueryParameter);
            builder.AddComponentParameter(2, nameof(AddressTabs.ChildContent), Row(Tabs));
            builder.CloseComponent();
        }
    }

    private sealed class Bound : ComponentBase
    {
        private string? _selected;

        [Parameter] public Tab[] Tabs { get; set; } = [_keys, _rest, _mcp];
        [Parameter] public string? QueryParameter { get; set; } = "tab";
        [Parameter] public string? Default { get; set; }
        [Parameter] public string? Start { get; set; }

        public List<string> Changes { get; } = [];

        public void Open(string name)
        {
            _selected = name;
            StateHasChanged();
        }

        protected override void OnInitialized() => _selected = Start;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<AddressTabs>(0);
            builder.AddComponentParameter(1, nameof(AddressTabs.QueryParameter), QueryParameter);
            builder.AddComponentParameter(2, nameof(AddressTabs.Default), Default);
            builder.AddComponentParameter(3, nameof(AddressTabs.Selected), _selected);
            builder.AddComponentParameter(4, nameof(AddressTabs.SelectedChanged), EventCallback.Factory.Create<string>(this, Change));
            builder.AddComponentParameter(5, nameof(AddressTabs.ChildContent), Row(Tabs));
            builder.CloseComponent();
        }

        private void Change(string name)
        {
            Changes.Add(name);
            _selected = name;
        }
    }
}
