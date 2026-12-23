using System.Collections.Generic;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using DeathAndTokens.Nav;
using DeathAndTokens.Speech;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeathAndTokens.GameScreens
{
    /// <summary>
    /// The three comics. Every panel is an item with its description; focusing it scrolls the camera across it the way a player
    /// would, so its animation and sounds play. The introductions end with the choice of the reaper's head and clothes. The
    /// ending scrolls by itself: each panel is told as it comes into view, with the epilogue text under it.
    /// </summary>
    internal sealed class ComicScreen : ModScreen
    {
        private static ComicManager M => ComicManager.instance;
        private static bool Ending => M.CurrentComicPage is ComicPageEnd;
        private float _from, _to, _t = -1f;
        private int _told;

        public override string Id => "comic";
        public override string Name => Loc.T(Ending ? "scr_comic_end" : "scr_comic");
        public override int Priority => 10;
        protected override string Hint() => Loc.T(Ending ? "hint_comic_end" : "hint_comic");

        public override bool IsActive() => M != null && M.CurrentComicPage != null && !ElevatorManager.instance.bIsChangingScene
            && SceneManager.GetActiveScene().name.Contains("Comic");

        protected override void OnEnter() { _t = -1f; _told = 0; }

        private static List<ComicPanel> Panels()
        {
            var l = new List<ComicPanel>();
            foreach (var line in M.CurrentComicPage.PanelLineList) foreach (var p in line.PanelList) l.Add(p);
            return l;
        }

        private static bool Doomed
        {
            get
            {
                var v = Articy.Project_Of_Death.GlobalVariables.ArticyGlobalVariables.Default.profile;
                return v.evil_ecology_trigger || v.evil_health_trigger || v.evil_peace_trigger || v.evil_prosperity_trigger;
            }
        }

        private static string Text(ComicPanel p, int i)
        {
            string key = Ending ? "img_" + EndPicture(p.name.Replace("(Clone)", "").Trim()) : "comic_" + (SceneManager.GetActiveScene().name == "AltIntroComic" ? "alt_" : "intro_") + (i + 1);
            // The last panel is drawn with another sky when the world came out well.
            if (Ending && !Doomed && Loc.Has(key + "_good")) key += "_good";
            string d = ModConfig.Cinematic && Loc.Has(key) ? Loc.T(key) : Loc.T("comic_panel", i + 1);
            if (!Ending)
            {
                // Words painted into the panel come from the game, in its language.
                var parts = new List<string> { d };
                foreach (var w in p.GetComponentsInChildren<TMPro.TMP_Text>(false)) if (w.enabled) parts.Add(TextClean.Clean(w.text)?.Trim('(', ')'));
                return TextClean.Sentences(parts);
            }
            if (!Loc.Has(key)) Log.Debug("No description for ending panel " + p.name);
            var e = (ComicPageEnd)M.CurrentComicPage;
            // The text belongs to the place on the page, not to the count: a picture can be missing.
            for (int m = 0; m < e.PanelMarkerList.Length; m++)
                if ((p.transform.localPosition - e.PanelMarkerList[m].transform.localPosition).sqrMagnitude < 0.01f) i = m;
            var t = i == 0 ? e.TextEpilogueOne : i == 1 ? e.TextEpilogueTwo : i == 2 ? e.TextEpilogueThree : e.TextEpilogueFour;
            return TextClean.Sentences(new[] { d, TextClean.Clean(t.text) });
        }

        /// <summary>The ending's panels are the gallery's pictures; which prefab is which is known from the page's own fields.</summary>
        private static string EndPicture(string prefab)
        {
            var e = (ComicPageEnd)M.CurrentComicPage;
            foreach (var pair in new[]
            {
                (e.PanelPeaceGood, "1APeaceHigh"), (e.PanelProsperityGood, "1BProsperityHigh"), (e.PanelEcologyGood, "1CEcologyHigh"), (e.PanelHealthGood, "1DHealthHigh"),
                (e.PanelPeaceBad, "2APeaceLow"), (e.PanelProsperityBad, "2BProsperityLow"), (e.PanelEcologyBad, "2CEcologyLow"), (e.PanelHealthBad, "2DHealthLow"),
                (e.PanelOverallBad, "3AChaos"), (e.PanelOverallGood, "3BNoChaos"), (e.PanelOverallNeutral, "3CNormalChaos"),
                (e.PanelPersonalFatePet, "4AFatesPet"), (e.PanelPersonalFateFired, "4BFired"), (e.PanelPersonalFateTakeover, "4CGoodKarma"), (e.PanelPersonalFateMurder, "4DHostile"),
            }) if (pair.Item1 != null && pair.Item1.name == prefab) return pair.Item2;
            return prefab;
        }

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("panels", () => Loc.T("sec_panels"));
            var all = Panels();
            for (int i = 0; i < all.Count; i++)
            {
                int n = i;
                var p = all[i];
                s.Add(new NavItem("panel" + i, () => Text(p, n))
                {
                    OnFocus = () => { if (!Ending) Scroll(p); },
                    Activate = () =>
                    {
                        if (Nav.FocusId("panel" + (n + 1)) || Nav.FocusSection("look") || Nav.FocusSection("end")) Nav.AnnounceCurrent(n + 1 >= all.Count);
                        return null;
                    },
                });
            }
            var look = new NavSection("look", () => Loc.T("sec_look"));
            var a = ComicAppearance.instance;
            if (a != null && !Ending)
            {
                look.Add(Part("head", d => { if (d > 0) a.NextHead(); else a.PreviousHead(); }));
                look.Add(Part("body", d => { if (d > 0) a.NextBody(); else a.PreviousBody(); }));
            }
            var end = new NavSection("end", () => Loc.T("sec_leave"));
            end.Add(new NavItem("finish", () => Loc.T(Ending ? "comic_leave" : "comic_finish")) { Activate = () => { M.EndComic(); return null; } });
            return new List<NavSection> { s, look, end };
        }

        private NavItem Part(string id, System.Action<int> change)
        {
            string Value()
            {
                var c = SaveManager.instance.GetCurrentCarryoverPlayerState();
                return TextClean.Clean((id == "head" ? c.GetCurrentHeadItem() : c.GetCurrentBodyItem()).Template.item_accessory_variation.item_variation_name);
            }
            return new NavItem(id, () => Loc.T("ui_selector", Loc.T("look_" + id), Value()))
            {
                OnFocus = () => { var all = Panels(); Show(all[all.Count - 1]); },
                Adjust = d => { AudioManager.instance.PlayButtonClickMenu(); change(d); return Value(); },
            };
        }

        /// <summary>Makes the panel's line the current one, so its triggers run, and returns the camera's limits on it.</summary>
        private static void Line(ComicPanel p, out float min, out float max)
        {
            var lines = M.CurrentComicPage.PanelLineList;
            for (int l = 0; l < lines.Count; l++) if (lines[l].PanelList.Contains(p) && M.CurrentPanelLine != l) M.SetCurrentPanelLine(l, EPanelDirection.MAX);
            M.bIsSwitchingLine = false;
            M.ScrollVelocity = 0f;
            M.SetEndOfLineReached(false);
            min = M.CurrentFirstPanel.transform.position.x - M.PanelOffset;
            max = M.CurrentLastPanel.transform.position.x + M.PanelOffset;
        }

        private void Scroll(ComicPanel p)
        {
            Line(p, out float min, out float max);
            float x = p.transform.position.x;
            _from = Mathf.Clamp(x - 4f, min, max); _to = Mathf.Clamp(x + 4f, min, max); _t = 0f;
            Place(p.transform.position, _from);
        }

        private void Show(ComicPanel p) { Line(p, out _, out _); _t = -1f; Place(p.transform.position, p.transform.position.x); }

        private static void Place(Vector3 row, float x) => M.SetCameraPosition(new Vector3(x, row.y, 0f));

        protected override void OnUpdate()
        {
            if (Ending) { Tell(); return; }
            if (_t < 0f || _t >= 1f) return;
            _t = Mathf.Min(1f, _t + Time.unscaledDeltaTime / 3.5f);
            Place(Camera.main.transform.position, Mathf.Lerp(_from, _to, _t));
        }

        private void Tell()
        {
            var all = Panels();
            if (_told >= all.Count || Time.timeScale == 0f || Camera.main.transform.position.x < all[_told].transform.position.x - 5f) return;
            Say.Story(Text(all[_told], _told));
            Nav.FocusId("panel" + _told);
            Nav.FillCurrentBuffer();
            _told++;
        }

        protected override void Announce()
        {
            if (!Ending) { base.Announce(); return; }
            Say.Event(ModConfig.Hints ? TextClean.Sentences(new[] { Name, Hint() }) : Name);
        }
    }
}
