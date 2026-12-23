using System;
using DeathAndTokens.Core;
using DeathAndTokens.Nav;
using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DeathAndTokens.Patches
{
    /// <summary>Hides the mod's keys from the game (see <see cref="Keys.Hidden"/>).</summary>
    internal static class InputPatches
    {
        public static void Apply(Harmony h)
        {
            var one = new[] { typeof(KeyCode) };
            PatchRegistry.TryPatch(h, "UnityEngine.Input", "GetKeyDown", typeof(InputPatches), prefix: nameof(KeyPrefix), args: one);
            PatchRegistry.TryPatch(h, "UnityEngine.Input", "GetKey", typeof(InputPatches), prefix: nameof(KeyPrefix), args: one);
            PatchRegistry.TryPatch(h, "UnityEngine.Input", "GetKeyUp", typeof(InputPatches), prefix: nameof(KeyPrefix), args: one);
        }

        public static bool KeyPrefix(KeyCode __0, ref bool __result)
        {
            if (!Keys.Hidden(__0)) return true;
            __result = false;
            return false;
        }

        /// <summary>
        /// Unity's own keyboard navigation would walk and press the game's buttons with the same arrows and Enter, so it is
        /// off while a mod screen drives, and nothing stays selected (except a text field that is being typed in).
        /// </summary>
        public static void Tick()
        {
            var es = EventSystem.current;
            if (es == null) return;
            bool mine = ScreenRouter.Active != null && ScreenRouter.Active.OwnsNavigation;
            if (es.sendNavigationEvents == mine) es.sendNavigationEvents = !mine;
            if (!mine) return;
            var sel = es.currentSelectedGameObject;
            if (sel != null && sel.GetComponent<TMPro.TMP_InputField>() == null) es.SetSelectedGameObject(null);
        }
    }
}
