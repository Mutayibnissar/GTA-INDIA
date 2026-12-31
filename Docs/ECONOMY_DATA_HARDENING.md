# GTA-INDIA — Economy and Save-Data Hardening

Status: implementation committed; Unity Editor execution still required.

## Changes committed

### Wallet — implemented

File: `Assets/GTAIndia/Scripts/Gameplay/Wallet.cs`

- Zero and negative spending amounts are rejected.
- Spending more than the current balance is rejected without changing the balance.
- Positive cash additions saturate at `int.MaxValue` instead of overflowing.
- Negative balances passed to `SetCash` are clamped to zero.

### Inventory — implemented

File: `Assets/GTAIndia/Scripts/Gameplay/Inventory.cs`

- Blank IDs and non-positive quantities are rejected.
- Null, blank and invalid entries are filtered during access and restore.
- Duplicate item IDs are merged during restore.
- Quantity additions saturate at `int.MaxValue`.
- Removing more than the available quantity fails without mutation.
- Removing the exact quantity removes the entry.

### Save/load — implemented, pending Unity verification

File: `Assets/GTAIndia/Scripts/Gameplay/SaveSystem.cs`

- New saves use schema version 4 and key `GTAIndia_Save_v4`.
- Existing `GTAIndia_Save_v3` saves remain readable as legacy data.
- Before replacing a valid v4 primary save, the previous valid payload is retained under `GTAIndia_Save_v4_Backup`.
- Loading tries the primary save, then backup, then legacy v3 data.
- Deserialization exceptions are handled without deleting existing save data.
- Position, rotation, health, time and checkpoint numeric values are checked for NaN/Infinity before live state is changed.
- Restored cash, wanted level and time are normalized; rotations are normalized, with zero rotations falling back to identity.
- Inventory is copied into a clean snapshot when saving and sanitized when restoring.
- The loader validates the payload before applying it to the player and game systems.

The backup is a last-known-good recovery layer, not a transactional cloud-save system. PlayerPrefs remains local-device storage.

## Editor self-test

File: `Assets/GTAIndia/Editor/GTAIndiaEconomySelfTest.cs`

After opening the repository in Unity 6:

1. Let Unity finish importing and compiling.
2. Open the top menu: **Tools → GTA India → Run Economy & Save Self-Tests**.
3. Check the Console for the pass message and inspect any failure stack trace.
4. Run the existing **Tools → GTA India → Validate Current Scene** separately.

The self-test creates temporary GameObjects and PlayerPrefs test keys, then cleans them up in a `finally` block. It checks wallet rules, inventory sanitization, save/load round-trip, backup recovery after a corrupted primary payload, and legacy v3 loading.

## Verification status

The C# changes and Editor self-test have been committed to GitHub. They have NOT been compiled or executed in Unity in this environment. Do not treat the test suite as passed until it has been run in the Unity Editor.

## Next QA gates

1. Run the Editor self-test and fix any compile/runtime failures.
2. Run the scene validator against the generated Srinagar greybox.
3. Add automated tests for mission progression, wanted-state transitions and checkpoint restoration.
4. Test save/load while weather/time systems are active and while a vehicle is occupied (saving/loading should remain blocked).
5. Add explicit schema migrations when the next save-format version is introduced.
6. Consider a dedicated save-slot UI and platform-specific storage only after local reliability is verified.
