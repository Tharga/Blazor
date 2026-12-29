using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Tharga.Blazor.Features.Tabs;

/// <summary>
/// A row of tabs that keeps the open one in the address, such as <c>/api?tab=mcp</c>, so that a tab can be linked to and
/// survives a reload. Holds one <see cref="AddressTab"/> for each tab.
/// </summary>
/// <remarks>
/// <para>
/// The first visible tab, or the one in <see cref="Default"/>, is left out of the address, and is opened when the address
/// names no visible tab. Changing tab
/// replaces the history entry, so Back leaves the page. Other query parameters are kept.
/// </para>
/// <para>
/// Any other parameter is given to the <c>RadzenTabs</c> inside, such as <c>TabPosition</c> or <c>RenderMode</c>.
/// </para>
/// </remarks>
public sealed class AddressTabs : ComponentBase
{
    private readonly List<AddressTab> _tabs = [];
    private int _order;

    /// <summary>The tabs, each an <see cref="AddressTab"/>. Put them directly inside, so that they are shown in the order they are written.</summary>
    [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }

    /// <summary>The name of the query parameter that holds the open tab. Give each row a name of its own when a page has more than one. Leave it empty to leave the address alone, such as in a dialog. Default <c>tab</c>.</summary>
    [Parameter] public string QueryParameter { get; set; } = "tab";

    /// <summary>The name of the tab to open when the address names none, and the one left out of the address. Default is the first visible tab, which is also used when the named one is not visible.</summary>
    [Parameter] public string Default { get; set; }

    /// <summary>The name of the open tab. Set it to open a tab from code, and bind it to know which one is open. A tab named in the address when the page is opened comes first. <c>null</c> changes nothing.</summary>
    [Parameter] public string Selected { get; set; }

    /// <summary>Raised with the name of the open tab when it is not the one in <see cref="Selected"/>, whether the user chose it, a link named it, or another tab came or went.</summary>
    [Parameter] public EventCallback<string> SelectedChanged { get; set; }

    /// <summary>Parameters given to the <c>RadzenTabs</c> inside.</summary>
    [Parameter(CaptureUnmatchedValues = true)] public IReadOnlyDictionary<string, object> Attributes { get; set; }

    internal AddressTabRow Row { get; set; }

    internal AddressTab[] VisibleTabs => [.. _tabs.Where(x => x.Visible).OrderBy(x => x.Order)];

    internal void Set(AddressTab tab)
    {
        if (!_tabs.Contains(tab)) _tabs.Add(tab);
        tab.Order = _order++;
        Row?.Refresh();
    }

    internal void Remove(AddressTab tab)
    {
        if (_tabs.Remove(tab)) Row?.Refresh();
    }

    // The row comes after the tabs, so that it is rendered when each of them has its new parameters.
    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<CascadingValue<AddressTabs>>(0);
        builder.AddComponentParameter(1, nameof(CascadingValue<AddressTabs>.Value), this);
        builder.AddComponentParameter(2, nameof(CascadingValue<AddressTabs>.IsFixed), true);
        builder.AddComponentParameter(3, nameof(CascadingValue<AddressTabs>.ChildContent), ChildContent);
        builder.CloseComponent();

        builder.OpenComponent<AddressTabRow>(4);
        builder.AddComponentParameter(5, nameof(AddressTabRow.Owner), this);
        builder.CloseComponent();
    }
}
