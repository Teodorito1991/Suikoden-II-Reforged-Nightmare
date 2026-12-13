using HarmonyLib;

namespace NightmareRebalance;

// The original title's iterator factory explicitly distinguishes New Game from
// Continue. Observe that decision; never advance the iterator or change native
// records. This also invalidates callbacks from the previous loaded campaign,
// even when the native allocator later reuses the same GAME_DATA address.
[HarmonyPatch(typeof(TitleChapter), nameof(TitleChapter.MapSetup))]
internal static class CampaignStartObserver
{
    [HarmonyPrefix]
    static void Prefix(bool isNewgame)
    {
        if (!isNewgame) return;
        ArmyProgressionRuntime.Clear();
        Plugin.Debug("New campaign selected: Reforged progression starts empty; saved branches retained.");
    }
}
