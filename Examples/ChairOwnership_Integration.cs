using System.Collections.Generic;
using RimWorld;
using UltimateQOL.API;
using Verse;

namespace MyMod.Compat.UltimateQOL;

/// <summary>
/// Direct C# API integration example (compile in a conditional LoadFolders sub-assembly
/// referencing UltimateQOL.dll with Private="false" / ExcludeAssets="runtime").
/// </summary>
[StaticConstructorOnStartup]
public static class ChairOwnershipCompat
{
    static ChairOwnershipCompat()
    {
        if (!UltimateQOLAPI.IsInitialized &&
            ModLister.GetActiveModWithIdentifier("Venenum.UltimateQOL", ignorePostfix: true) == null)
        {
            return;
        }

        // 1. Register a custom chair access rule (first non-null result overrides UQOL logic)
        UltimateQOLAPI.RegisterChairAccessRule((pawn, chair) =>
        {
            if (chair.def.defName == "MyMod_VIPChair" &&
                pawn.royalty?.HasAnyTitleIn(Faction.OfEmpire) == true)
            {
                return true;
            }

            return null;
        });

        // 2. Add a custom preset option to the chair / dining table seats gizmo menu
        UltimateQOLAPI.RegisterChairMenuOptionProvider((chairs, options) =>
        {
            options.Add(new FloatMenuOption("MyMod: Colonists Only", () =>
            {
                for (int i = 0; i < chairs.Count; i++)
                {
                    UltimateQOLAPI.SetChairAccessMode(chairs[i], ChairAccessMode.ColonistsOnly);
                }
            }));
        });

        // 3. Subscribe to chair access change notifications (exception-isolated by UQOL)
        UltimateQOLAPI.OnChairAccessChanged += (chair, mode, owner) =>
        {
            if (chair.def.defName == "MyMod_VIPChair")
            {
                Log.Message($"[MyMod] VIP chair mode changed to {mode} (owner: {owner?.LabelShortCap ?? "None"}).");
            }
        };

        // 4. Optional status check using frozen ModuleIds constants
        if (UltimateQOLAPI.IsModuleActive(UltimateQOLAPI.ModuleIds.ChairOwnership))
        {
            Log.Message($"[MyMod] Hooked into Ultimate QOL API {UltimateQOLAPI.ApiVersion}.");
        }
    }
}