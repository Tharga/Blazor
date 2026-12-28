using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Routing;
using Radzen.Blazor;
using Tharga.Blazor.Framework;

namespace Tharga.Blazor.Features.Tabs;

/// <summary>Draws the tabs of <see cref="AddressTabs"/>, and keeps the open one and the address in step.</summary>
internal sealed class AddressTabRow : ComponentBase, IDisposable
{
    private string _path;
    private string _chosen;
    private string _written;

    [Inject] private NavigationManager Navigation { get; set; }

    [Parameter] public AddressTabs Owner { get; set; }

    private string CurrentPath => new Uri(Navigation.Uri).AbsolutePath;

    private string InAddress => new Uri(Navigation.Uri).GetQueryValue(Owner.QueryParameter).FirstOrDefault();

    internal void Refresh() => StateHasChanged();

    protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;

    protected override void OnParametersSet()
    {
        Owner.Row = this;

        if (_path == CurrentPath) return;
        _path = CurrentPath;
        _chosen = null;
    }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var tabs = Owner.VisibleTabs;
        if (tabs.Length == 0) return;

        builder.OpenComponent<RadzenTabs>(0);
        builder.SetKey(string.Join('\n', tabs.Select(x => x.Name)));
        builder.AddMultipleAttributes(1, Owner.Attributes);
        builder.AddComponentParameter(2, nameof(RadzenTabs.SelectedIndex), OpenIndex(tabs));
        builder.AddComponentParameter(3, nameof(RadzenTabs.SelectedIndexChanged), EventCallback.Factory.Create<int>(this, Select));
        builder.AddComponentParameter(4, nameof(RadzenTabs.Tabs), (RenderFragment)(content =>
        {
            foreach (var tab in tabs)
            {
                content.OpenComponent<RadzenTabsItem>(5);
                content.SetKey(tab.Name);
                content.AddComponentParameter(6, nameof(RadzenTabsItem.Text), tab.Text);
                content.AddComponentParameter(7, nameof(RadzenTabsItem.Icon), tab.Icon);
                // Read when it is drawn: RadzenTabs draws the open tab before its item has been given the new content.
                content.AddComponentParameter(8, nameof(RadzenTabsItem.ChildContent), (RenderFragment)(body => body.AddContent(9, tab.ChildContent)));
                content.CloseComponent();
            }
        }));
        builder.CloseComponent();
    }

    // A tab the user chose stays open when another comes or goes before it, and only then does its place in the address change.
    protected override void OnAfterRender(bool firstRender)
    {
        var tabs = Owner.VisibleTabs;
        var index = IndexOf(tabs, _chosen);
        if (index >= 0) Write(tabs, index);
    }

    private void Select(int index)
    {
        var tabs = Owner.VisibleTabs;
        if (index < 0 || index >= tabs.Length) return;

        _written = _chosen == null ? InAddress : _written;
        _chosen = tabs[index].Name;
        Write(tabs, index);
    }

    private void Write(AddressTab[] tabs, int index)
    {
        var name = index == 0 ? null : tabs[index].Name;
        if (name == _written || CurrentPath != _path) return;

        _written = name;
        Navigation.NavigateTo(Navigation.GetUriWithQueryParameter(Owner.QueryParameter, name), replace: true);
    }

    private void OnLocationChanged(object sender, LocationChangedEventArgs e)
    {
        if (CurrentPath != _path) return;
        if (_chosen != null && !IsSame(InAddress, _written)) _chosen = null;

        InvokeAsync(StateHasChanged);
    }

    private int OpenIndex(AddressTab[] tabs)
    {
        var chosen = IndexOf(tabs, _chosen);

        return chosen >= 0 ? chosen : Math.Max(0, IndexOf(tabs, InAddress));
    }

    private static int IndexOf(AddressTab[] tabs, string name) => name == null ? -1 : Array.FindIndex(tabs, x => IsSame(x.Name, name));

    private static bool IsSame(string left, string right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    public void Dispose() => Navigation.LocationChanged -= OnLocationChanged;
}
