# Upgrading

What changes for an application when it moves to a new Tharga.Blazor version, and what, if
anything, it has to do.

## 3.0: Blazored.LocalStorage is no longer registered

`AddThargaBlazor` no longer registers Blazored.LocalStorage's `ILocalStorageService`, and
Tharga.Blazor no longer depends on the package. Blazored.LocalStorage is archived upstream, and no
Tharga.Blazor component has used it since 2.5, when `ExpandableCard` moved to the browser's
`localStorage`. Nothing else changed.

### What to do

- **If your application injects `ILocalStorageService`**, reference Blazored.LocalStorage and call
  `builder.Services.AddBlazoredLocalStorage()` yourself. Without that, the component that injects it
  fails to render because the service is not registered. Applications on 2.5 or later can make this
  change before upgrading; registering it twice is harmless.
- **A `@using Blazored.LocalStorage`** that compiled only because Tharga.Blazor brought the package in
  now fails with `CS0246`. Remove it, or reference the package.

## 2.7: Radzen.Blazor 13

Tharga.Blazor 2.7 moves from Radzen.Blazor 12 to Radzen.Blazor 13. Radzen 13 adds a native
.NET 11 build and drops .NET 8, which Tharga.Blazor does not target.

### Tharga.Blazor's own API is unchanged

Every Radzen type that appears in Tharga.Blazor's parameters (`Variant`, `ButtonSize`,
`ButtonStyle`, `Shade` and `ProgressBarCircularSize`) has the same values in Radzen 13, and every
Radzen component Tharga.Blazor renders has the same parameters. Radzen 13 needs no new service
registration, script or stylesheet.

### What can still reach your application

- **A direct Radzen.Blazor reference below 13.** Restore fails with `NU1605` (detected package
  downgrade), because Tharga.Blazor now needs 13. Raise your reference to 13.x, or remove it and use
  the version Tharga.Blazor brings.
- **Asynchronous validation on .NET 11.** `EditContext.Validate` is obsolete in .NET 11, so there
  `TemplateForm`, `Steps` and `RadzenDataGrid.UpdateRow` await `ValidateAsync`. `RadzenDataGrid.IsValid`
  still validates synchronously and throws `InvalidOperationException` on .NET 11 when a validator of
  an edited row registers asynchronous work; call the new `IsValidAsync()` instead.

  The full list is in the
  [Radzen.Blazor 13.0.0 release notes](https://github.com/radzenhq/radzen-blazor/releases/tag/v13.0.0).

## 2.4: Radzen.Blazor 12

Tharga.Blazor 2.4 moves from Radzen.Blazor 11 to Radzen.Blazor 12.

### Tharga.Blazor's own API is unchanged

Every Radzen type that appears in Tharga.Blazor's parameters (`Variant`, `ButtonSize`,
`ButtonStyle`, `Shade` and `ProgressBarCircularSize`) has the same values in Radzen 12, and every
Radzen component Tharga.Blazor renders has the same parameters. Radzen 12 needs no new service
registration, script or stylesheet: `AddRadzenComponents()`, `<RadzenComponents />` and the theme
references stay as they are.

### What can still reach your application

- **A direct Radzen.Blazor reference below 12.** Restore fails with `NU1605` (detected package
  downgrade), because Tharga.Blazor now needs 12. Raise your reference to 12.x, or remove it and use
  the version Tharga.Blazor brings.
- **Changed defaults in Radzen components you use yourself.** Radzen 12 changed behaviour, not
  signatures, so these compile unchanged but can look different:
  - `RadzenDatePicker` navigates by drilling down from the calendar title instead of showing month
    and year drop-downs. `NavigationMode="DatePickerNavigationMode.DropDown"` restores the old look.
  - `RadzenChart` column, bar and area series include zero on the value axis, line series with only
    negative values fit their data, value axes choose their tick step from the data, and an axis
    that sets only `Min` or only `Max` rounds the other end to a tick. `Range` and `Step` on
    `RadzenValueAxis`, or setting both `Min` and `Max`, restore the old axes.
  - `RadzenChart` category labels that do not fit are rotated, skipped or shortened.
    `LabelFit="CategoryAxisLabelFit.None"` on `RadzenCategoryAxis` restores the old labels.
  - `RadzenDataGrid` saves enum filter values in its settings as numbers. Settings saved before
    still load.
  - Applications published with trimming see analyzer warnings where they call Radzen's dynamic
    LINQ API directly.

  The full list is in the
  [Radzen.Blazor 12.0.0 release notes](https://github.com/radzenhq/radzen-blazor/releases/tag/v12.0.0).

### Blazored.LocalStorage

`ExpandableCard` no longer uses Blazored.LocalStorage: it calls the browser's `localStorage`
directly. It reads and writes the same keys, `ExpandableCard.{key}.Selected`, in the same format, so
the state a user left a card in survives the upgrade.

`AddThargaBlazor` still registers Blazored's `ILocalStorageService`, so an application that injects
it keeps working. That registration is deprecated and will be removed in a future major version,
together with the package reference. If your application injects `ILocalStorageService`, add a
reference to Blazored.LocalStorage and call `AddBlazoredLocalStorage()` yourself now; registering it
twice is harmless.
