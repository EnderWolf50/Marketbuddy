# Marketbuddy Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/Marketbuddy> (remote `upstream`, branch `main`). Fork: <https://github.com/EnderWolf50/Marketbuddy> (remote `origin`, branch `api13`).
- Base: `cf9d24d17094fe53f42e536a96f5657ef64bb118`, 2025-08-07, "Merge pull request #63 from PhoenixtheII/patch-1". No tag.
- API boundary: the next first-parent upstream commit, `92cc30480e8f982f8c61b7e5e124ec6a3a61c297` (2025-12-19, "Update for 7.4 - API14/.net10"), replaces `Microsoft.NET.Sdk`, explicit `net9.0-windows7.0` and `DalamudPackager` 13.0.0 with `Dalamud.NET.Sdk/14.0.1`. Compare it with its first parent to see the project diff. No step back was required.
- Reference: <https://github.com/cycleapple/Marketbuddy/tree/api13-tw>, tip `29f1e6a1919cc573657fbfb5a83514f91a447d5a`. Its merge base with upstream is exactly the selected base. Its one additional commit touches four files: 25 interface/message lines across `Marketbuddy/MarketGuiEventHandler.cs`, `Marketbuddy/PluginUI.cs` and `Marketbuddy/Marketbuddy.json`, plus a version bump from 0.2.4.0 to 0.2.4.1 in `Marketbuddy/Marketbuddy.csproj` and incidental final newlines. All are skipped. It contains zero runtime compatibility fixes and zero feature/behavior changes beyond translation. No upstream Taiwan branch was found during verification.
- Submodules: none.

## Changes

The initial API 13 port kept upstream plugin source and behavior and added these documentation files:

- `AGENTS.md`: points future maintenance to this record and preserves the scope and addon-validation requirements.
- `docs/TW_API13_CHANGES.md`: records lineage, reference review and verification.
- Added Traditional Chinese (Taiwan) interface localization in `Marketbuddy/PluginUI.cs`, `Marketbuddy/MarketGuiEventHandler.cs`, and `Marketbuddy/Marketbuddy.cs`. The project embeds a 26-entry `Localization/zh-TW.json` catalog, audited in `docs/zh-TW-inventory.tsv`, which `Loc.cs` uses when Dalamud reports `UiLanguage == "tw"` and falls back to English for other languages. The manifest `Description` and `Punchline` are hard-coded in Traditional Chinese.
- Traditional Chinese, gap round: the settings window title goes through `Loc.T` (「Marketbuddy 設定」) with the stable ID `###Marketbuddy config` in `Marketbuddy/PluginUI.cs`.
- Traditional Chinese, review fixes: the settings window title uses `Loc.Label("Marketbuddy config")`, so in English the window ID is upstream's `Marketbuddy config` again (the unconditional `###` suffix had changed it and lost the saved position).

## Build and package

Run from the repository root in PowerShell, with `DALAMUD_HOME` selecting the Taiwan Dalamud installation:

```powershell
$lib = "$env:DALAMUD_HOME\"
dotnet restore Marketbuddy/Marketbuddy.csproj --locked-mode "-p:DalamudLibPath=$lib" --nologo
dotnet build Marketbuddy/Marketbuddy.csproj -c Release --no-restore "-p:DalamudLibPath=$lib" --nologo
```

Last verified build: 2026-11-27, commit `cf9d24d17094fe53f42e536a96f5657ef64bb118`. Only documentation sits above it; plugin source is identical to that commit.

- Evaluated target framework: `net9.0-windows7.0`; lockfile restore enabled. Explicit `DalamudLibPath` selected the Taiwan installation. No additional build properties were needed.
- Locked restore and Release build succeeded with zero errors and two existing CS8618 warnings for constructor-initialized `PluginUi` and `MarketGuiEventHandler` properties in `Marketbuddy/Marketbuddy.cs`.
- Packaged `DalamudApiLevel`: 13. `AssemblyVersion`: 0.2.4.0, unchanged from upstream. Reference branch project version: 0.2.4.1.
- Package: `Marketbuddy/bin/Release/Marketbuddy/latest.zip`.
- SHA-256: `51d4b710f8bb9aa57e15c0d1d18e5d318159b6fa84ada5a6155a272bbfb8ca2e`.
- No deployment or release was performed. The tracked root `latest.zip` is an upstream artifact; use the newly built package above.

## Runtime verification

Confirmed in game: none.

Mechanical verification on 2026-11-27:

- The home repository's `scripts/sigscan.py` scanned this checkout against the configured Taiwan game executable: 0 patterns, 0 distinct, 0 missing. `Marketbuddy/Common/Commons.cs` contains a generic `ScanText` helper, but no source calls `Commons.Hook` or supplies a signature; there is no plugin-owned mandatory signature to resolve.
- Source audit found no active `ClientLanguage` branching, Lumina sheet lookup, game-text matcher, dialog confirmation matcher or context-menu label matcher. Addon names such as `RetainerSell` and `ItemSearchResult` are identifiers, and callbacks use numeric event IDs. No Taiwan string additions were necessary.
- The reference changes no offsets or addon assumptions. The custom `AtkComponentNumericInputCustom` size remains 0x338, with its input base at 0x0 and text-node pointer at 0xC8. `Commons.SendClick` allocates 0x40-byte event buffers and writes target/listener pointers at 0x8/0x10. These values and the addon indices below remain runtime assumptions.

Pending in the Taiwan client:

- Load, reload, open `/mbuddy`, and confirm the original English settings and overlay.
- Open retainer Adjust Price: automatic comparison (event 4), price history (event 23), SHIFT and ALT modifiers follow their settings.
- Select a market listing: validate unit-price text node 10, gil/separator stripping, fixed/percentage undercut, price bounds, clipboard copy and configured input behavior. `RetainerSell` expects 23 nodes, price input 15 and quantity input 11.
- Validate CTRL clipboard pricing, stack-size limiting through the custom numeric-input text pointer, and the sell-list overlay position.
- With automatic confirmation enabled, verify the search-result close action (window node 7/event 2) and retainer confirmation event 21 target the intended controls and list the intended item at the intended price.
- Verify external IPC lock/unlock pauses and resumes all automation.
- With Dalamud language set to `tw`, the `/mbuddy` settings window title reads 「Marketbuddy 設定」; in English it reads `Marketbuddy config`.
- With Dalamud language set to `tw`, open `/mbuddy` and verify Traditional Chinese settings, the retainer overlay, chat errors, and command help. Switch Dalamud to English and verify those strings display in English.
- Settings window after the review fixes: in English it opens where it was saved before the localization; under `tw` a moved window reopens where it was left.

No user decision is required by the source/build checks; runtime acceptance remains pending.

## Rebase policy

Keep `api13` on the upstream API 13 lineage. Its base is the API 14 transition's first parent, so do not fast-forward across `92cc30480e8f982f8c61b7e5e124ec6a3a61c297`. Review later fixes individually for API 13 and Taiwan game-binary compatibility. Rebuild against the target Dalamud, verify the packaged API level, scan signatures and repeat the addon checks before publishing a newer revision. Treat the cycleapple branch as comparison evidence only.
