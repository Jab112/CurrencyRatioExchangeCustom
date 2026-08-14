# CurrencyRatioExchangeCustom

A personal fork of [CurrencyRatioExchange](../CurrencyRatioExchange) (ExileCore plugin for
Path of Exile 1) that adds a ratio calculator beside the Currency Exchange window.

This fork exists only to carry one extra feature that isn't in the upstream plugin yet:
a **flat undercut** button (e.g. "-1c") that beats a competing listing's price by a fixed
amount instead of a percentage. It's kept as a separate plugin on purpose, so the
original `CurrencyRatioExchange` folder stays untouched and can keep receiving upstream
updates. Once upstream gains an equivalent feature, delete this folder and go back to
using the original.

## Features

Everything the original has, plus:

- **Flat undercut**: next to the existing 10%/20%/25%/30% undercut buttons in the
  Competing Trades table, a `-Nc` button reduces the listed price by a fixed amount
  (default 1, configurable via "Flat Undercut Amount" in settings) rather than a
  percentage. E.g. a listing of `23:1` becomes `22:1`. Toggle with "Show Flat Undercut".

Inherited from upstream:

- Calculates the largest whole trade from the currency you own.
- Calculates how much currency to offer when an exact amount forms a whole trade at the chosen ratio.
- Reads competing exchange ratios and enables match/undercut quick-fill actions only for clean whole trades.
- Fills the exchange window automatically.
- Supports `Want:Have` ratios such as `1:3` and `2:5`.
- Optional counting from server-side stash inventories, with a visible-tab fallback.

## Installation

Place this folder in `Plugins/Source/CurrencyRatioExchangeCustom` under your PoE1
ExileCore installation, then enable the plugin in ExileCore. It's independent of
`CurrencyRatioExchange` (different namespace, class names and settings), so both can be
enabled at once without conflicting — though you'll likely want only one active.

## Build

```powershell
dotnet build
```

The project targets .NET 10 and resolves `ExileCore.dll` and `GameOffsets.dll` from the
ExileCore installation containing the plugin.

## License

[MIT](LICENSE)
