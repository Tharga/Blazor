using Microsoft.AspNetCore.Components;

namespace Tharga.Blazor.Features.Tabs;

/// <summary>One tab in <see cref="AddressTabs"/>.</summary>
public sealed class AddressTab : ComponentBase, IDisposable
{
    /// <summary>What the tab is called in the address. Keep it when the text changes or is translated, since links hold it. Compared without regard to case.</summary>
    [Parameter, EditorRequired] public string Name { get; set; }

    /// <summary>The title of the tab.</summary>
    [Parameter] public string Text { get; set; }

    /// <summary>The Radzen icon before the title.</summary>
    [Parameter] public string Icon { get; set; }

    /// <summary>Whether the tab is shown. A link to a tab that is not opens the first one that is. Default <c>true</c>.</summary>
    [Parameter] public bool Visible { get; set; } = true;

    /// <summary>What the tab holds.</summary>
    [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }

    [CascadingParameter] private AddressTabs Owner { get; set; }

    internal int Order { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Owner == null) throw new InvalidOperationException($"{nameof(AddressTab)} '{Name}' must be placed inside {nameof(AddressTabs)}.");

        Owner.Set(this);
    }

    /// <inheritdoc />
    public void Dispose() => Owner?.Remove(this);
}
