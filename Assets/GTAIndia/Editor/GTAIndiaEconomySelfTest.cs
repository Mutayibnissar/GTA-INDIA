#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using GTAIndia.Gameplay;
using UnityEditor;
using UnityEngine;

public static class GTAIndiaEconomySelfTest
{
    [MenuItem("Tools/GTA India/Run Economy Self-Tests")]
    public static void Run()
    {
        GameObject host = new GameObject("GTAIndia_EconomySelfTest_Temp");
        int passed = 0;

        try
        {
            Wallet wallet = host.AddComponent<Wallet>();
            Inventory inventory = host.AddComponent<Inventory>();

            wallet.SetCash(100);
            Assert(wallet.TrySpend(40), "Wallet should allow spending within balance.");
            Assert(wallet.Cash == 60, "Wallet should subtract a successful spend.");
            Assert(!wallet.TrySpend(0), "Wallet must reject zero-value spending.");
            Assert(!wallet.TrySpend(-5), "Wallet must reject negative spending.");
            Assert(!wallet.TrySpend(61), "Wallet must reject spending beyond balance.");
            Assert(wallet.Cash == 60, "Rejected spending must not change balance.");
            wallet.SetCash(int.MaxValue - 2);
            wallet.AddCash(10);
            Assert(wallet.Cash == int.MaxValue, "Wallet must saturate instead of overflowing.");
            wallet.SetCash(-1);
            Assert(wallet.Cash == 0, "Wallet must clamp negative restored cash to zero.");
            passed += 7;

            inventory.Add("parcel", 2);
            inventory.Add("parcel", 3);
            Assert(inventory.Count("parcel") == 5, "Adding an existing item must accumulate quantity.");
            Assert(!inventory.Remove("parcel", 6), "Inventory must reject removing more than available.");
            Assert(inventory.Count("parcel") == 5, "Failed removal must not mutate quantity.");
            Assert(inventory.Remove("parcel", 5), "Inventory must allow removing the exact quantity.");
            Assert(inventory.Count("parcel") == 0, "Zero-quantity items must be removed.");
            inventory.Add(" ", 5);
            inventory.Add("invalid", 0);
            Assert(inventory.Entries.Count == 0, "Invalid item IDs and quantities must be ignored.");
            passed += 6;

            inventory.ReplaceContents(new List<InventoryEntry>
            {
                new InventoryEntry { itemId = "phone", quantity = 2 },
                null,
                new InventoryEntry { itemId = "", quantity = 8 },
                new InventoryEntry { itemId = "phone", quantity = 4 },
                new InventoryEntry { itemId = "broken", quantity = -1 }
            });
            Assert(inventory.Count("phone") == 6, "Restore must merge duplicate item IDs.");
            Assert(inventory.Entries.Count == 1, "Restore must discard null and invalid entries.");
            inventory.ReplaceContents(null);
            Assert(inventory.Entries.Count == 0, "Restoring null inventory must produce an empty inventory.");
            passed += 3;

            inventory.ReplaceContents(new List<InventoryEntry>
            {
                new InventoryEntry { itemId = "cash_bundle", quantity = int.MaxValue },
                new InventoryEntry { itemId = "cash_bundle", quantity = 1 }
            });
            Assert(inventory.Count("cash_bundle") == int.MaxValue,
                "Restoring duplicate quantities must saturate rather than overflow.");
            passed++;

            Debug.Log("[GTA-INDIA] Economy self-tests passed: " + passed + " assertions.");
            EditorUtility.DisplayDialog("GTA-INDIA Self-Tests", "Passed " + passed +
                " economy assertions. This checks Wallet and Inventory behaviour in the Editor.", "OK");
        }
        catch (Exception exception)
        {
            Debug.LogError("[GTA-INDIA] Economy self-test failed: " + exception);
            EditorUtility.DisplayDialog("GTA-INDIA Self-Tests Failed", exception.Message, "OK");
            throw;
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
#endif
