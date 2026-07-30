# Acumatica Customization: Make Sales Person Required on Sales Order Lines

## What this does

This is a small Acumatica ERP customization (Graph Extension) that makes the
**Sales Person** field (`SalesPersonID`) mandatory on the **Sales Order Lines**
grid of the Sales Orders (SO301000) screen.

By default, `SalesPersonID` on `SOLine` is optional. In our business process,
every order line needs a sales person assigned for commission and reporting
purposes, so this extension:

- Marks the field as **required** in the UI (adds the asterisk, `Required = true`)
- Blocks **saving** the document if any line is missing a sales person, with a
  clear error message pointing at the exact field

## Why a Graph Extension (and not a DAC Extension)

`SalesPersonID` already exists as a native field on `SOLine` — we're not adding
a new column, just changing how it behaves for our tenant. So instead of
touching the base DAC, this uses:

- A `CacheAttached` handler with `PXMergeAttributes(Method = MergeMethod.Merge)`
  to layer `Required = true` on top of the field's existing attributes, without
  having to redeclare all of them (and without risking drifting out of sync if
  Acumatica changes the field definition in a future version).
- A `RowPersisting` handler to actually stop the save, since `Required = true`
  alone only affects the UI, not persistence.

## The code

See [`SOOrderEntry_Extension.cs`](./SOOrderEntry_Extension.cs).

## How to use it

1. Create a customization project in `Customization Projects` (SM204505).
2. Add this class as a `Code` item (or move it to an Extension Library if you
   prefer developing in Visual Studio).
3. Publish the project.
4. Test: open a Sales Order, leave a line's Sales Person empty, and try to save.

## Tested on

- Acumatica ERP 2025 R2

## A note of caution / feedback welcome

I'm relatively new to Acumatica customization, so I'd genuinely appreciate any
feedback — especially on:

- Whether `RowPersisting` is the best place for this validation, or if there's
  a more idiomatic event for this kind of "required across all lines" check
- Whether this should instead be handled through a **Business Event** /
  **Workflow condition** rather than code, for easier maintenance by non-developers
- Any edge cases I might be missing (e.g., behavior with imported orders, API-created
  orders, or mass processing)

Feel free to fork, comment, or open an issue with suggestions. Thanks for reading!
