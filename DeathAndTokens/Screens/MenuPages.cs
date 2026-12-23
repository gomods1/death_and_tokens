using System;
using System.Collections.Generic;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using DeathAndTokens.Nav;
using DeathAndTokens.Speech;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeathAndTokens.GameScreens
{
    /// <summary>The game's options, its streamer settings page, and the way into the mod's settings.</summary>
    internal sealed class OptionsScreen : ModScreen
    {
        private static OptionsManager O => OptionsManager.instance;
        public override string Id => "options";
        public override string Name => Loc.T("scr_options");
        public override int Priority => 60;
        // Created visible and hidden by the game once its lists are filled: empty lists mean it was not opened by anybody.
        public override bool IsActive() => O != null && O.gameObject.activeInHierarchy && O.DropdownLanguage.options.Count > 0;

        private static bool Streamer => O.ButtonStreamerSettingsClose.gameObject.activeSelf;

        /// <summary>The caption the game draws beside a control; object names are stable, the texts follow the language.</summary>
        private static string Caption(string label)
        {
            foreach (var t in O.GetComponentsInChildren<TMP_Text>(true)) if (t.name == label) return TextClean.Clean(t.text);
            return label;
        }

        protected override List<NavSection> BuildSections()
        {
            if (Streamer) return StreamerPage();
            var s = new NavSection("options", () => Name);
            s.Add(Drop("language", O.DropdownLanguage, "LabelLanguage"));
            s.Add(Slide("vol_master", O.SliderVolumeMaster, "LabelVolumeMaster")); s.Add(Slide("vol_music", O.SliderVolumeMusic, "LabelVolumeMusic"));
            s.Add(Slide("vol_voice", O.SliderVolumeVoice, "LabelVolumeVoice")); s.Add(Slide("vol_general", O.SliderVolumeGeneral, "LabelVolumeGeneral"));
            s.Add(UiItems.Toggle("skip_mark", O.ToggleSkipMarkConfirmation));
            s.Add(Drop("resolution", O.DropdownResolution, "LabelResolution")); s.Add(Drop("mode", O.DropdownFullScreenMode, "LabelScreenMode"));
            s.Add(Menus.SettingsScreen.EntryItem());
            s.Add(new NavItem("streamer", () => Caption("LabelStreamerSettings")) { Activate = () => { O.ButtonStreamerSettingsOpen.onClick.Invoke(); Turn(); return null; } });
            s.Add(UiItems.Button("back", O.ButtonBack));
            return new List<NavSection> { s };
        }

        private List<NavSection> StreamerPage()
        {
            var s = new NavSection("streamer", () => Caption("LabelStreamerSettings"));
            s.Add(NavItem.Text("info", () => Caption("LabelStreamerInfo")));
            s.Add(UiItems.Toggle("streamer_on", O.ToggleStreamerMode));
            s.Add(Typing.Field("channel", O.InputStreamChannelName, () => Caption("LabelStreamChannel")));
            s.Add(Typing.Field("cmd_live", O.InputStreamCommandLive, () => Caption("LabelSpareCommand")));
            s.Add(Typing.Field("cmd_die", O.InputStreamCommandDie, () => Caption("LabelDieCommand")));
            s.Add(Typing.Field("timer", O.InputStreamVoteTimer, () => Caption("LabelVoteTimer")));
            s.Add(new NavItem("streamer_close", () => Loc.T("streamer_close")) { Activate = () => { O.ButtonStreamerSettingsClose.onClick.Invoke(); Turn(); return null; } });
            return new List<NavSection> { s };
        }

        /// <summary>The page changed under the same screen: show the new one and, once its texts are in the game's language, say where we are.</summary>
        private void Turn() { Rebuild(false); if (!Streamer) Nav.FocusId("streamer"); Deferred.Run(() => { if (IsActive()) Nav.AnnounceCurrent(true); }, 0.1f); }

        private static NavItem Drop(string id, TMP_Dropdown d, string caption)
        {
            string Value() => d.value >= 0 && d.value < d.options.Count ? TextClean.Clean(d.options[d.value].text) : "";
            return new NavItem(id, () => Loc.T("ui_selector", Caption(caption), Value()))
            {
                Adjust = dir => { d.value = Mathf.Clamp(d.value + dir, 0, d.options.Count - 1); return Value(); },
            };
        }

        private static NavItem Slide(string id, Slider s, string caption)
        {
            string Value() => Loc.T("val_percent", Mathf.RoundToInt((s.value - s.minValue) / (s.maxValue - s.minValue) * 100f));
            return new NavItem(id, () => Loc.T("ui_slider", Loc.T("opt_volume", Caption(caption)), Value()))
            {
                Adjust = dir =>
                {
                    s.value = Mathf.Clamp(s.value + dir * (s.maxValue - s.minValue) / 20f, s.minValue, s.maxValue);
                    s.GetComponent<VolumeSlider>()?.EndDrag();
                    return Value();
                },
            };
        }

        protected override bool HandleScreenKeys()
        {
            if (!Keys.Pressed(KeyCode.Backspace)) return false;
            Keys.Claim(KeyCode.Backspace);
            if (Streamer) { O.ButtonStreamerSettingsClose.onClick.Invoke(); Turn(); }
            else O.ButtonBack.onClick.Invoke();
            return true;
        }
    }

    /// <summary>Typing in one of the game's text fields: Enter starts and ends it, typed letters are echoed.</summary>
    internal static class Typing
    {
        private static TMP_InputField _f;
        private static string _last, _before;

        public static NavItem Field(string id, TMP_InputField f, Func<string> name) => new NavItem(id, () => Loc.T("ui_edit", name(), Shown(f.text)))
        {
            Activate = () =>
            {
                Deferred.Run(() => { _f = f; _last = _before = f.text; f.Select(); f.ActivateInputField(); });
                // The game selects the whole text, so the first letter replaces it.
                return Loc.T(string.IsNullOrEmpty(f.text) ? "ui_typing" : "ui_typing_over");
            },
        };

        private static string Shown(string t) => string.IsNullOrEmpty(t) ? Loc.T("ui_empty") : t;
        private static string Spoken(string t) => t == " " ? Loc.T("ui_space") : t;

        /// <summary>True while a field has the keyboard: the mod's other keys rest.</summary>
        public static bool Tick()
        {
            if (_f == null) return false;
            bool cancel = Keys.Down(KeyCode.Escape);
            if (cancel || !_f.gameObject.activeInHierarchy || Keys.Down(KeyCode.Return) || Keys.Down(KeyCode.KeypadEnter))
            {
                Keys.Claim(KeyCode.Return); Keys.Claim(KeyCode.KeypadEnter); Keys.Claim(KeyCode.Escape);
                _f.DeactivateInputField();
                if (cancel && _f.text != _before) _f.text = _before; // as the game's field does on Escape
                UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
                Say.Text(Loc.T(cancel ? "ui_cancelled" : "ui_typed", Shown(_f.text)));
                _f = null;
                return true;
            }
            if (_f.text == _last) return true;
            // What is new between the common start and the common end, else what is gone.
            string now = _f.text;
            int i = 0, j = 0;
            while (i < now.Length && i < _last.Length && now[i] == _last[i]) i++;
            while (j < now.Length - i && j < _last.Length - i && now[now.Length - 1 - j] == _last[_last.Length - 1 - j]) j++;
            string added = now.Substring(i, now.Length - i - j), gone = _last.Substring(i, _last.Length - i - j);
            Say.Text(added.Length > 0 ? Spoken(added) : Loc.T("ui_deleted", Spoken(gone)));
            _last = now;
            return true;
        }
    }

    /// <summary>The gallery of endings: the game's caption, how many players have it, and what the picture shows.</summary>
    internal sealed class GalleryView : ModScreen
    {
        private static GalleryScreen G => GalleryScreen.instance;
        public override string Id => "gallery";
        public override string Name => Loc.T("scr_gallery");
        public override int Priority => 60;
        protected override float RebuildInterval => 0f;
        // The same: its indicators are collected just before the game hides it for the first time.
        public override bool IsActive() => G != null && G.gameObject.activeInHierarchy && G.PercentageIndicators.Count > 0;

        protected override List<NavSection> BuildSections()
        {
            var all = new List<GalleryElement>(G.GetComponentsInChildren<GalleryElement>(false));
            all.Sort((a, b) => a.Type.CompareTo(b.Type));
            var s = new NavSection("endings", () => Loc.T("sec_endings"));
            foreach (var e in all)
            {
                var el = e;
                var img = e.GetComponent<Image>();
                var pct = e.GetComponentInChildren<GalleryPercentageIndicator>(false);
                bool known = pct != null && !pct.TextPercentage.text.Contains("?");
                s.Add(new NavItem("ending" + e.Type, () => known ? Loc.T("ending", Caption(el), pct.TextPercentage.text) : Caption(el))
                {
                    Details = () => new List<string> { img.sprite != G.SpriteUnknown ? UiText.Picture(img) : null },
                });
            }
            var c = new NavSection("close", () => Loc.T("sec_leave"));
            c.Add(UiItems.Button("back", G.ButtonBack));
            return new List<NavSection> { s, c };
        }

        /// <summary>The caption the game shows while the mouse is over the picture.</summary>
        private static string Caption(GalleryElement e)
        {
            e.OnPointerEnter(null);
            string t = TextClean.Clean(G.TextTooltip.text);
            e.OnPointerExit(null);
            return t;
        }

        protected override bool HandleScreenKeys()
        {
            if (!Keys.Pressed(KeyCode.Backspace)) return false;
            Keys.Claim(KeyCode.Backspace);
            G.ButtonBack.onClick.Invoke();
            return true;
        }
    }

    /// <summary>After the epilogue Mortimer offers two coins: another run, or the end.</summary>
    internal sealed class PostGameScreen : ModScreen
    {
        private static MortimerPostGame P => MortimerPostGame.instance;
        public override string Id => "post_game";
        /// <summary>Enter also hurries the talk before it along: a coin must not be taken by the same tapping.</summary>
        protected override float Grace => 1f;
        public override string Name => Loc.T("scr_post_game");
        public override int Priority => 10;
        public override bool IsActive() => P != null && SceneManager.GetActiveScene().name == "PostGame" && !P.bChoiceMade && !ElevatorManager.instance.bIsChangingScene;

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("coins", () => Loc.T("sec_choice"));
            s.Add(Coin("restart", "General.Mortimer.NewChance", P.ButtonRestart, P.ButtonEnd)); s.Add(Coin("end", "General.Mortimer.TheEnd", P.ButtonEnd, P.ButtonRestart));
            return new List<NavSection> { s };
        }

        private static NavItem Coin(string id, string key, MortimerChoiceButton b, MortimerChoiceButton other) => new NavItem(id, () => UiText.Term(key) ?? id)
        {
            OnFocus = () => { other.SetHover(false); b.SetHover(true); },
            Activate = () => { b.SetChosen(); P.bChoiceMade = true; return null; },
        };
    }

    /// <summary>The credits: each developer is a profile to mark (ProfileScreen reads it), then the thanks and the way out.</summary>
    internal sealed class CreditsScreen : ModScreen
    {
        private static CreditsController C => CreditsController.instance;
        private Paperwork _seen;
        public override string Id => "credits";
        public override string Name => Loc.T("scr_credits");
        public override int Priority => 5;
        public override bool IsActive() => C != null && SceneManager.GetActiveScene().name == "CreditsScene";

        protected override void OnEnter() => Take();
        protected override void OnUpdate()
        {
            Take();
        }

        private void Take()
        {
            if (C.CurrentPaperwork == null || C.CurrentPaperwork == _seen) return;
            _seen = C.CurrentPaperwork;
            ProfileScreen.Open(_seen);
        }

        protected override void Announce() { if (C.bCreditsDone || C.DeveloperProfileIndex <= 1) base.Announce(); }

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("credits", () => Name);
            if (C.bCreditsDone)
            {
                int i = 0;
                foreach (var l in TextClean.Lines(C.TextSpecialThanks.text)) { string t = l; s.Add(NavItem.Text("thanks" + i++, () => t)); }
                s.Add(new NavItem("back", () => TextClean.Clean(C.TextBackToMainMenu.text)) { Activate = () => { C.OnBackToMainMenuClicked(); return null; } });
            }
            return new List<NavSection> { s };
        }
    }
}
