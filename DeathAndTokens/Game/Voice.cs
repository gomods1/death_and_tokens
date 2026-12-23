using DeathAndTokens.Core;
using DeathAndTokens.Patches;
using HarmonyLib;
using UnityEngine;

namespace DeathAndTokens.Game
{
    /// <summary>Which dialogue lines have an actor's voice (English in every language), and whether to read them too.</summary>
    internal static class Voice
    {
        private static int _frame = -10;
        private static bool _had;

        public static void Apply(Harmony h) => PatchRegistry.TryPatch(h, "AudioManager", "PlayVoiceClip", typeof(Voice),
            postfix: nameof(Postfix), args: new[] { typeof(string), typeof(Articy.Project_Of_Death.Entity) });

        public static void Postfix(AudioClip __result) { _frame = Time.frameCount; _had = __result != null; }

        /// <summary>The line that appeared in this frame or the one before came with a voice clip.</summary>
        public static bool JustStarted => _had && Time.frameCount - _frame <= 2;

        public static bool Playing => AudioManager.instance != null && AudioManager.instance.SourceVoice.isPlaying;

        /// <summary>The game's voices are turned down to nothing.</summary>
        private static bool Muted
        {
            get { var o = SaveManager.instance.CurrentOptions; return o.VolumeVoice * o.VolumeMaster < 0.01f; }
        }

        /// <summary>
        /// Setting "Read voiced lines". Automatic: read the line unless an actor can be heard saying the same words, so it is read
        /// when the game's text is not English or the voices are muted. The text is always the one the game shows on screen.
        /// </summary>
        public static bool ShouldRead(bool voiced)
        {
            if (!voiced) return true;
            string m = ModConfig.VoicedLinesEntry.Value;
            if (m == "always") return true;
            if (m == "never") return false;
            return Muted || SaveManager.instance.CurrentOptions.CurrentLanguageCode != ESupportedLanguageCode.en;
        }
    }

    /// <summary>Names of the people who speak. The game shows none, only text colours.</summary>
    internal static class Speakers
    {
        public static string Name(object speaker)
        {
            var d = DialogueManager.instance;
            if (speaker == null || d == null) return null;
            string key =
                Is(speaker, d.FateEntity) ? "spk_fate" : Is(speaker, d.FatePhoneEntity) ? "spk_fate_phone" :
                Is(speaker, d.CatEntity) || Is(speaker, d.CatToyEntity) ? "spk_cat" : Is(speaker, d.ConscienceEntity) ? "spk_conscience" :
                Is(speaker, d.ShopkeeperEntity) ? "spk_shopkeeper" : Is(speaker, d.BartenderEntity) ? "spk_bartender" :
                Is(speaker, d.PlantGrimEntity) ? "spk_plant" : Is(speaker, d.AggressiveGrimEntity) ? "spk_aggressive" :
                Is(speaker, d.NihilistGrimEntity) ? "spk_nihilist" : Is(speaker, d.AnxietyGrimEntity) ? "spk_anxiety" :
                Is(speaker, d.ArchivistEntity) ? "spk_archivist" : Is(speaker, d.JanitorEntity) ? "spk_janitor" :
                Is(speaker, d.YouEntity) ? "spk_you" : null;
            return key == null ? null : Loc.T(key);
        }

        private static bool Is(object a, Object b) => b != null && ReferenceEquals(a, b);

        /// <summary>
        /// Told, not spoken: the game prints it in italics under the "phone" speaker. Fate's own words on the phone have a voice
        /// clip; narration has none, or only the ringing of the telephone (clips named p-...).
        /// </summary>
        private static bool Narration(Articy.Project_Of_Death.DialogueFragment f)
        {
            if (!Is(f.Speaker, DialogueManager.instance.FatePhoneEntity)) return false;
            string clip = f.StageDirections ?? "";
            return !clip.Contains("-") || clip.StartsWith("p-");
        }

        /// <summary>A text of dots or dashes only: somebody says nothing.</summary>
        public static string Words(string text)
        {
            text = Speech.TextClean.Clean(text)?.TrimEnd('`', '\u00b4');
            if (string.IsNullOrEmpty(text)) return text;
            foreach (char c in text) if (char.IsLetterOrDigit(c)) return text;
            return Loc.T("talk_silence");
        }

        /// <summary>"Fate: text", recorded in the Story buffer; spoken unless the actor's voice already says it.</summary>
        public static void Line(Articy.Project_Of_Death.DialogueFragment f, string text, bool voiced)
        {
            text = Words(text);
            if (string.IsNullOrEmpty(text) || f == null) return;
            bool told = Narration(f);
            string who = told ? null : Name(f.Speaker), line = who == null ? text : Loc.T("talk_line", who, text);
            if (told || Voice.ShouldRead(voiced)) Speech.Say.Story(line);
            else Speech.Say.StorySilent(line);
        }
    }
}
