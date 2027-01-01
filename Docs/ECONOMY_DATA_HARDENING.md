# GTA-INDIA — Economy and Save-Data Hardening

Status: implementation committed; Unity Editor execution still required.

## Changes committed

### Wallet

File: `Assets/GTAIndia/Scripts/Gameplay/Wallet.cs`

- Rejects zero and negative spending amounts.
- Rejects spending beyond the current balance without mutation.
- Saturates positive cash additions at `int.MaxValue` rather than overflowing.
- Clamps negative values passed to `SetCash` to zero.

### Inventory

File: `Assets/GTAIndia/Scripts/Gameplay/Inventory.cs`

- Rejects blank item IDs and non-positive quantities.
- Filters null, blank and invalid entries.
- Merges duplicate IDs during restore.
- Saturates quantities at `int.MaxValue`.
- Prevents failed removals from mutating inventory.
- Removes entries when quantity reaches zero.

### Save/load

File: `Assets/GTAIndia/Scripts/Gameplay/SaveSystem.cs`

- New saves use schema version 4, a required save signature and key `GTAIndia_Save_v4`.
- Existing `GTAIndia_Save_v3` payloads remain readable as legacy saves.
- A valid previous v4 primary save is retained under `GTAIndia_Save_v4_Backup` before the primary is replaced.
- Load fallback order is primary v4, backup v4, then legacy v3.
- Malformed JSON envelopes and deserialization exceptions are rejected without deleting existing data.
- Position, rotation, health, time and checkpoint numeric values are checked for NaN/Infinity before live state is changed.
- Cash, wanted level and time are normalized; rotations are normalized, with zero rotations falling back to identity.
- Inventory is copied into a clean snapshot on save and sanitized on restore.
- The complete payload is validated before it is applied to the player and game systems.

PlayerPrefs remains local-device storage. The backup is a recovery layer, not a transactional or cloud-save system.

## Editor self-test

File: `Assets/GTAIndia/Editor/GTAIndiaEconomySelfTest.cs`

After opening the repository in Unity 6 and allowing it to compile:

1. Open **Tools → GTA India → Run Economy & Save Self-Tests**.
2. Check the Console for the pass message (currently 79 assertion calls) or inspect the failure stack trace.
3. Run **Tools → GTA India → Validate Current Scene** separately.

The self-test checks:
- Traffic signal phase durations, countdown reset and phase ordering.
- Traffic route filtering, empty-route handling and safe initial speed.
- Pedestrian route filtering and safe empty-route handling.
- Intersection reservation ordering and queued vehicle hand-off.
- Job acceptance, timed failure, completion, cash/reputation rewards, reputation-gated contracts and duplicate-completion rejection.
- Business purchase, ownership protection, hourly revenue accrual and collection.
- Wallet spending rules, non-negative balance and overflow protection.
- Inventory add/remove, invalid data filtering, duplicate merge and overflow protection.
- Mission prerequisites, active mission exclusivity, objective updates and reward payouts.
- Mission import sanitisation, duplicate-record filtering, prerequisite-cycle rejection and export isolation.
- Vehicle repair input validation and maximum-condition bounds.
- Save/load round-trip for player position, wallet and inventory.
- Backup recovery after a corrupted primary save.
- Clean rejection when both primary and backup are corrupt, without mutating live state.
- Loading of legacy v3-format data.

The test creates temporary GameObjects and PlayerPrefs test keys and cleans them up in a `finally` block.

## Verification status

Runtime source changes and the Editor self-test are committed to GitHub. They have NOT been compiled or executed in Unity in this environment. The 97 assertion calls are authored, not yet passed. Do not mark this milestone as verified until the menu test runs successfully in Unity 6.

## Next QA gates

1. Run the Editor self-test and resolve any compile/runtime failures.
2. Run the scene validator against the generated Srinagar greybox.
3. Test save/load with weather/time systems active and while a vehicle is occupied; save/load should remain blocked in a vehicle.
4. Test checkpoint restoration and wanted-state transitions.
5. Add explicit migrations when a future save-format version is introduced.
6. Add save-slot UI and platform-specific storage only after local reliability is verified.


## Job contracts and small-business economy

- Starter jobs use UTC deadlines, automatically fail when overdue, apply cooldowns, and allow only one active contract at a time.
- Completed jobs award configured cash and reputation rewards. Reputation gates higher-tier contracts and is persisted with job records.
- Job save v2 migrates v1 records and sanitizes malformed timestamps and duplicate active contracts.
- Four business locations can be purchased using wallet cash. Each owned business accrues capped hourly income, including a maximum 24-hour offline window; revenue is collected through the business interaction.
- Business records are mirrored in their local payload and included in the unified schema-v5 save envelope.
- The Editor self-test includes timed contract failure, reputation rewards, business purchase, hourly accrual and revenue collection. The current source contains 97 assertions, none executed in this environment.


## Unified save schema v5

- Main local save payload now includes job records, reputation and owned-business records alongside player, inventory and mission state.
- Save v5 uses a signature and retains the v4 and legacy v3 key fallback path.
- Import paths sanitize duplicate/unknown job and business IDs, invalid timestamps, reputation and stored-income caps.
- Schema-v4 primary migration, v4 backup recovery and unified job/business restoration are covered by Editor assertions. The assertions remain unexecuted.


- All five starter job types now have configured destination triggers. Job completion remains ID-specific and cannot pay out when the player enters a different contract destination.
- Starter job cooldowns prevent immediate repetition and let the job board offer the next available contract.


## Mission retries and streaming project setup

- Mission states now persist a failed flag, failure reason and original objective; export/import preserves retry state, and the mission journal shows failed state and exposes a retry action.
- The Editor builder generates five additive cell scenes, writes shared materials as assets and registers the bootstrap and cell scenes in Build Settings. Scene generation and runtime transitions are still unverified.
- The repository now includes a Unity 6.0.23f1 ProjectVersion declaration and URP package manifest.
