# GTA-INDIA — Economy and Save-Data Hardening

Status: engineering specification based on source inspection. This document does not claim Unity compilation or runtime testing.

## Why this pass matters

The current prototype has working foundations for wallet, inventory, missions and local persistence. Before adding more shops, jobs or a larger economy, these systems need predictable behaviour when given invalid values or imperfect save data.

## Source review findings

### Wallet

File: `Assets/GTAIndia/Scripts/Gameplay/Wallet.cs`

- `TrySpend(0)` currently succeeds. This makes a zero-value purchase look like a successful transaction.
- Negative spend values are rejected, which is correct.
- `AddCash` ignores non-positive values, but adding a very large positive value can overflow the signed 32-bit cash balance.
- `SetCash` clamps negative values to zero.

Required behaviour:
- Reject spend amounts less than or equal to zero.
- Never allow cash to become negative.
- Prevent integer overflow when adding cash; clamp at `int.MaxValue` or migrate the economy to a wider integer type consistently.
- Keep all purchase and reward operations routed through Wallet rather than modifying cash directly.

### Inventory

File: `Assets/GTAIndia/Scripts/Gameplay/Inventory.cs`

- `Add` can overflow an item's quantity.
- `Count` and `Remove` use a predicate that assumes every list entry is non-null.
- `ReplaceContents` accepts the saved list directly, including null entries, blank IDs, zero/negative quantities and duplicate item IDs.
- Duplicate item IDs in a save can make lookup and quantity behaviour inconsistent.

Required behaviour:
- Reject blank item IDs and non-positive quantities.
- Ignore null or invalid entries when restoring saved inventory.
- Merge duplicate IDs during restore.
- Prevent quantity overflow.
- Ensure removing an item never creates a negative quantity; remove the entry at zero.

### Save/load

File: `Assets/GTAIndia/Scripts/Gameplay/SaveSystem.cs`

- The save format is currently a single PlayerPrefs JSON record under key `GTAIndia_Save_v3`.
- Load checks for missing keys and a null deserialized object, and normalizes a zero quaternion.
- The current loader passes inventory and mission collections to their respective restore methods. Those restore methods must therefore be defensive against null or malformed entries.
- There is no backup slot or checksum in this prototype; a corrupted single record may be unrecoverable.

Required behaviour before production:
- Add a save schema version to the payload and explicit migration rules.
- Validate finite position/rotation/time/health values before applying them.
- Keep a last-known-good backup and only replace it after a successful serialization.
- Add a clear recovery path for malformed JSON or incompatible save versions.
- Do not silently overwrite a valid save with invalid state.

## Acceptance tests to add

Use Unity EditMode tests once a test assembly is configured. These are behavioural requirements, not tests claimed to have been run.

### Wallet tests
1. Starting cash is clamped to zero when configured negative.
2. Spending more than the balance fails and leaves the balance unchanged.
3. Spending zero or a negative amount fails and leaves the balance unchanged.
4. Spending exactly the balance succeeds and leaves zero.
5. Adding zero or a negative amount does not change the balance.
6. Adding cash near the integer limit does not wrap to a negative value.
7. Setting a negative balance clamps to zero.

### Inventory tests
1. Blank IDs and non-positive quantities are ignored.
2. Adding the same ID increases one entry rather than creating duplicates.
3. Removing more than the available quantity fails without mutation.
4. Removing the exact quantity deletes the entry.
5. Restoring null data produces an empty inventory.
6. Restoring null entries, blank IDs and non-positive quantities skips them.
7. Restoring duplicate IDs merges their quantities.
8. Adding/restoring quantities near the integer limit does not wrap.

### Save/load tests
1. A normal save/load round trip restores position, cash, health, inventory and mission state.
2. Missing save data returns false without mutating live state.
3. Malformed JSON is handled without an unhandled exception or destructive overwrite.
4. Invalid numeric values are rejected or normalized.
5. A legacy save version follows an explicit migration path or returns a controlled incompatibility result.
6. A failed new save leaves the last-known-good backup intact.

## Implementation order

1. Harden Wallet and Inventory first; they are small, isolated changes.
2. Add EditMode test assembly and tests for both systems.
3. Add a versioned save envelope and backup strategy.
4. Add save corruption and migration tests.
5. Only then expand the economy into jobs, rent, recurring expenses, banking and business ownership.

## Scope and verification

This pass is based on committed source inspection. No source files were changed by this specification, no third-party code was copied, and Unity was not available for compilation or Play Mode testing. The next implementation commit should modify the runtime scripts and add tests, then be verified in Unity 6 before being marked complete.
