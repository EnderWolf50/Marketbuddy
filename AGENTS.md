# Marketbuddy Taiwan API 13 branch

`api13` keeps PunishXIV/Marketbuddy at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the maintenance record in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Preserve upstream's interface and market automation behavior. The reference fork's translations and version bump are outside this branch's scope.
- Verify addon node indices, event IDs and the custom numeric-input layout in game before changing them; the signature scan cannot validate them.
