namespace Tharga.Blazor;

/// <summary>
/// Defaults for every <see cref="ExpandableCard"/> below it, given as a cascading value. A value set on a card wins.
/// </summary>
/// <example>
/// <code>
/// &lt;CascadingValue Value="_cardDefaults"&gt;
///     @Body
/// &lt;/CascadingValue&gt;
///
/// @code {
///     private readonly ExpandableCardDefaults _cardDefaults = new() { Compact = true };
/// }
/// </code>
/// </example>
public sealed record ExpandableCardDefaults
{
    /// <summary>
    /// Whether cards use the slimmer title bar. See <see cref="ExpandableCard.Compact"/>.
    /// </summary>
    public bool Compact { get; init; }
}
