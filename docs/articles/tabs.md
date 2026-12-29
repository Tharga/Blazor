# Tabs

`AddressTabs` is a row of [Radzen](https://blazor.radzen.com/tabs) tabs that keeps the open one in the address, such as
`/api?tab=mcp`. A tab can then be linked to, and survives a reload. You name each tab, and the component does the rest.

## Basic usage

```razor
@page "/api"
@using Tharga.Blazor.Features.Tabs

<AddressTabs>
    <AddressTab Name="keys" Text="Keys" Icon="key" Visible="@_canManageKeys">
        ...
    </AddressTab>
    <AddressTab Name="rest" Text="REST" Icon="terminal">
        ...
    </AddressTab>
    <AddressTab Name="mcp" Text="MCP" Icon="smart_toy">
        ...
    </AddressTab>
</AddressTabs>
```

`Name` is what links hold, so keep it when the text changes or is translated.

## What the address does

- **The first visible tab is left out**, so the page has one address: `/api`.
- **Changing tab replaces the history entry**, so Back leaves the page rather than stepping through its tabs.
- **An unknown name opens the first visible tab**, or the [default](#start-on-another-tab). That covers an old link, and a tab the user may not see.
- **Other query parameters are kept.**

Choosing a tab needs an interactive render mode. A link to a tab works without one.

## Start on another tab

`Default` names the tab to open when the address names none. It is then the one left out of the address, in place of the
first:

```razor
<AddressTabs Default="@(_startedEmpty ? "new" : "list")">
    ...
</AddressTabs>
```

Decide it once. A new `Default` moves a user who has not chosen a tab.

## Open a tab from code

Bind `Selected` to open a tab from code, and to know which one is open:

```razor
<AddressTabs @bind-Selected="@_tab">
    <AddressTab Name="users" Text="Users">
        <RadzenButton Text="Show the team" Click="@(() => _tab = "teams")" />
    </AddressTab>
    <AddressTab Name="teams" Text="Teams">
        ...
    </AddressTab>
</AddressTabs>

@code {
    private string _tab;
}
```

The address follows, as when the user chooses a tab. When the page is opened with a tab in the address, that one is
opened, and `_tab` is set to it.

## Leave the address alone

A component with tabs can be shown on a page and in a dialog. In the dialog it must not change the address of the page
behind it, so leave `QueryParameter` empty there:

```razor
<AddressTabs QueryParameter="@(InDialog ? null : "tab")">
    ...
</AddressTabs>
```

The address then neither decides which tab is open nor follows it. Do the same when the page keeps the tab in its address
by itself, and bind `Selected`.

## Tabs that come and go

Use `Visible`, or an `@if` around the tab. When a tab comes or goes, the one the user chose stays open, and the address
follows if it has to. If the open tab itself goes, the first (or the default) is opened, and the user's own opens again if it returns.

The content of the tabs is built anew when that happens, so keep what must survive it on the page.

Put each `AddressTab` directly inside `AddressTabs`. Inside another component, such as `AuthorizeView`, a tab can end up in
the wrong place in the row. Ask for the access in the page, and set `Visible`.

**Hiding a tab is not protection.** What it shows needs its own check.

## Two rows on one page

Give the second row a query parameter of its own:

```razor
<AddressTabs QueryParameter="view">
    ...
</AddressTabs>
```

## Parameters

`AddressTabs`:

| Parameter | Type | Description |
|---|---|---|
| `ChildContent` | `RenderFragment` | The tabs, each an `AddressTab`. |
| `QueryParameter` | `string` | The query parameter that holds the open tab. Default `tab`. Empty leaves the address alone. |
| `Default` | `string` | The tab to open when the address names none. Default is the first visible tab, also when the named one is not visible. |
| `Selected` | `string` | The open tab. Set it to open one from code. `null` changes nothing. |
| `SelectedChanged` | `EventCallback<string>` | Raised with the open tab when it is not the one in `Selected`. |

Any other parameter is given to the `RadzenTabs` inside, such as `TabPosition` or `RenderMode`.

`AddressTab`:

| Parameter | Type | Description |
|---|---|---|
| `Name` | `string` | What the tab is called in the address. Compared without regard to case. |
| `Text` | `string` | The title of the tab. |
| `Icon` | `string` | Radzen icon name, shown before the title. |
| `Visible` | `bool` | Whether the tab is shown. Default `true`. |
| `ChildContent` | `RenderFragment` | What the tab holds. |
