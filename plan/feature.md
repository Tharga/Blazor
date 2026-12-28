# Tabs that keep the open tab in the address

GitHub issue: Tharga/Blazor#49. Asked for in Tharga/Team#686.

## Goal
A page with tabs gets an address for each tab without code of its own.

## Scope
`AddressTabs` and `AddressTab`, wrapping `RadzenTabs`. New public API, so version 3.1.

## Acceptance criteria
- A link to a tab opens it, and a reload keeps it.
- Changing tab replaces the history entry.
- The first tab is left out of the address.
- An unknown name, or a tab that is not visible, opens the first visible tab.
- Other query parameters are kept.
- Tabs can come and go without the wrong one being opened.
- The name of the query parameter can be changed, so a page can hold a second row.

## Done when
Each point has a test, the full suite passes, and the build and the docs have no warnings.
