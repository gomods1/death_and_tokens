using Articy.Project_Of_Death.GlobalVariables;
using DeathAndTokens.Core;
using DeathAndTokens.Speech;
using HarmonyLib;

namespace DeathAndTokens.Patches
{
    /// <summary>The amount that floats up beside the elevator or in the shop when money comes or goes. The routine starts when
    /// the notice becomes visible, so pay earned during a talk is said back at the elevator, as it is shown.</summary>
    internal static class MoneyPatch
    {
        public static void Apply(Harmony h) => PatchRegistry.TryPatch(h, "MoneyNotification", "MoneyNotificationRoutine", typeof(MoneyPatch), postfix: nameof(Postfix));

        public static void Postfix(int amount)
        {
            if (amount == 0) return;
            Say.Event(Loc.T(amount > 0 ? "money_in" : "money_out", System.Math.Abs(amount), ArticyGlobalVariables.Default.inventory.money));
        }
    }
}
