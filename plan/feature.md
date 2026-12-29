# address-tabs-control

Issue: Tharga/Blazor#51. Branch: `feature/51-address-tabs-control`. Version 3.2.

## Goal

`AddressTabs` can be used by a component that has tabs of its own.

## Scope

- An empty `QueryParameter` leaves the address alone.
- `Selected` with `SelectedChanged` opens a tab from code and says which one is open.
- `Default` names the tab that is opened when the address names none, and that is left out of the address.

## Done when

- Each has tests, and is described in `docs/articles/tabs.md`.
- Pages that use `AddressTabs` today behave as before: the existing tests pass unchanged.
