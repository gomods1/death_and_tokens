using System.Collections.Generic;
using Articy.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeathAndTokens.Game
{
    /// <summary>Reads text from the game's UI and from its localization (Articy).</summary>
    internal static class UiText
    {
        /// <summary>The game's own words for a localization key, in the game's language; null when it has none.</summary>
        public static string Term(string key)
        {
            if (string.IsNullOrEmpty(key) || ArticyDatabase.Localization == null) return null;
            string s = Speech.TextClean.Clean(ArticyDatabase.Localization.Localize(key));
            return string.IsNullOrEmpty(s) || s == key ? null : s;
        }

        public static string Of(TMP_Text t) => t != null && t.isActiveAndEnabled ? Speech.TextClean.Clean(t.text) : null;

        /// <summary>A control's label: the shown texts of its children.</summary>
        public static string Label(GameObject go)
        {
            if (go == null) return null;
            var parts = new List<string>();
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(false)) Add(parts, Of(t));
            if (parts.Count == 0)
                foreach (var t in go.GetComponentsInChildren<Text>(false)) if (t.isActiveAndEnabled) Add(parts, Speech.TextClean.Clean(t.text));
            return parts.Count == 0 ? null : string.Join(", ", parts.ToArray());
        }

        /// <summary>The mod's description of the picture shown (Lang key "img_" + sprite name), or null.</summary>
        public static string Picture(SpriteRenderer r) => r == null || !r.enabled || r.sprite == null ? null : Picture(r.sprite.name);
        public static string Picture(Image i) => i == null || !i.enabled || i.sprite == null ? null : Picture(i.sprite.name);

        public static string Picture(string sprite)
        {
            if (string.IsNullOrEmpty(sprite) || !Core.ModConfig.Cinematic) return null;
            string key = "img_" + sprite.Replace("(Clone)", "").Replace("Blink", "").Trim();
            if (Core.Loc.Has(key)) return Core.Loc.T(key);
            Core.Log.Debug("No description for picture " + sprite);
            return null;
        }

        private static void Add(List<string> parts, string s)
        {
            // A label without a letter or digit is a sign drawn on the control, not its name.
            if (string.IsNullOrEmpty(s) || parts.Contains(s)) return;
            foreach (char c in s) if (char.IsLetterOrDigit(c)) { parts.Add(s); return; }
        }
    }
}
