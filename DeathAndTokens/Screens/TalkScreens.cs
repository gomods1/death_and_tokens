using System.Collections.Generic;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using DeathAndTokens.Nav;
using DeathAndTokens.Speech;
using UnityEngine;

namespace DeathAndTokens.GameScreens
{
    /// <summary>Full-screen conversations: Fate's office and the bar. The line is spoken when it appears; the answers are
    /// the items, announced once the line's voice has finished (or at once when the player moves).</summary>
    internal sealed class TalkScreen : ModScreen
    {
        private static DialogueScreen S => DialogueScreen.instance;
        private string _text;
        private bool _answersDue, _sent;
        private float _sentAt;

        public override string Id => "talk";
        public override string Name => Loc.T("scr_talk");
        public override int Priority => 40;
        protected override float RebuildInterval => 0.2f;
        public override bool IsActive() => S != null && S.gameObject.activeInHierarchy;

        private Sprite _drink;
        private static readonly Dictionary<string, float> Seen = new Dictionary<string, float>();

        /// <summary>Who sits there, told while the picture fades in, before the first line; not again within ten minutes.</summary>
        private static void Scene()
        {
            // The finale: the armchair without Fate, and then you in it.
            if (S.ImageSpeakerGrimHead.color.a > 0.15f) { Once("FinaleSit"); return; }
            if (S.ImageChair.color.a > 0.15f) { Once("FinaleChair"); return; }
            var i = S.ImageSpeaker;
            if (i.sprite == null || i.color.a < 0.15f) return;
            Once(i.sprite.name);
        }

        private static void Once(string n)
        {
            if (Voice.Playing) return;
            if (Seen.TryGetValue(n, out float t) && Time.unscaledTime - t < 600f) return;
            Seen[n] = Time.unscaledTime;
            string d = UiText.Picture(n);
            if (d != null) Say.Story(d);
        }

        protected override void OnEnter() { _text = null; _drink = null; _answersDue = _sent = false; Nav.EmptyKey = "talk_wait"; }
        protected override string Hint() => Loc.T("hint_talk");

        protected override void OnUpdate()
        {
            Scene();
            string t = S.TextCurrent.text;
            if (t != _text)
            {
                _text = t;
                if (string.IsNullOrEmpty(t)) return;
                _sent = false;
                Speakers.Line(DialogueManager.instance.CurrentDialogueFragment, t, Voice.JustStarted);
                _answersDue = true;
                Rebuild(false);
            }
            var glass = S.ImageDrink.enabled && S.ImageDrink.color.a > 0.3f ? S.ImageDrink.sprite : null;
            if (glass != _drink && !Voice.Playing)
            {
                _drink = glass;
                string d = glass == null ? null : UiText.Picture(glass.name);
                if (d != null) Say.Story(Loc.T("drink_served", d));
            }
            if (_sent && Time.unscaledTime - _sentAt > 3f) _sent = false;
            if (!_answersDue || S.IsBusy() || Voice.Playing) return;
            _answersDue = false;
            Rebuild(true);
            int n = S.ButtonChoiceList.Count;
            if (n > 0 && Nav.Current != null) Say.Text(TextClean.Sentences(new[] { Loc.N("talk_answers", n), Nav.CurrentLabel() }));
            Nav.FillCurrentBuffer();
        }

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("answers", () => Loc.T("sec_answers"));
            for (int i = 0; i < S.ButtonChoiceList.Count; i++)
            {
                var b = S.ButtonChoiceList[i];
                string text = b.TextChoice.text;
                s.Add(Answer("answer" + i + text, () => Speakers.Words(text), () => { if (b != null) b.OnChoiceClicked(); }));
            }
            var c = S.ButtonContinue;
            if (s.Items.Count == 0 && c.gameObject.activeSelf) s.Add(Answer("continue", () => TextClean.Soft(c.TextContinue.text), () => c.OnContinueClicked()));
            return new List<NavSection> { s };
        }

        private NavItem Answer(string id, System.Func<string> label, System.Action click) => new NavItem(id, label)
        {
            Details = () => new List<string> { TextClean.Clean(_text) },
            Activate = () =>
            {
                // One answer per line: the old buttons stay on screen while the line fades out.
                if (_sent) { S.RequestSkipDialogue(); return null; }
                _sent = true; _sentAt = Time.unscaledTime; _answersDue = false;
                if (S.IsBusy()) S.RequestSkipDialogue();
                WhenFree(click, Time.unscaledTime + 2f);
                return null;
            },
        };

        private static void WhenFree(System.Action act, float until)
        {
            if (S == null || !S.gameObject.activeInHierarchy) return;
            if (!S.IsBusy()) act();
            else if (Time.unscaledTime < until) Deferred.Run(() => WhenFree(act, until));
        }
    }

    /// <summary>Speech bubbles in the shop, at the mirror and after the ending. Without answers they move on by themselves
    /// (Enter goes to the next one); with answers they wait.</summary>
    internal sealed class BubbleScreen : ModScreen
    {
        private static SpeechBubbleManager M => SpeechBubbleManager.instance;
        private object _fragment, _hub;

        public override string Id => "bubbles";
        public override string Name => Loc.T("scr_bubbles");
        public override int Priority => 35;
        protected override float RebuildInterval => 0.2f;
        public override bool IsActive() => M != null && M.IsBubbleSpeechActive() && M.CurrentDialogueFragment != null;

        protected override void OnEnter() { _fragment = _hub = null; }
        protected override void Announce() { }

        protected override void OnUpdate()
        {
            if (!ReferenceEquals(M.CurrentDialogueFragment, _fragment))
            {
                _fragment = M.CurrentDialogueFragment;
                Speakers.Line(M.CurrentDialogueFragment, M.CurrentDialogueFragment.Text, Voice.JustStarted);
                Rebuild(false);
                Nav.FillCurrentBuffer();
            }
            if (ReferenceEquals(M.CurrentHub, _hub) || (M.CurrentHub != null && Voice.Playing)) return;
            _hub = M.CurrentHub;
            Rebuild(false);
            if (_hub != null && Nav.Current != null) Say.Text(TextClean.Sentences(new[] { Loc.N("talk_answers", M.SpawnedBubbles.Count), Nav.CurrentLabel() }));
            Nav.FillCurrentBuffer();
        }

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("answers", () => Loc.T("sec_answers"));
            string line = TextClean.Clean(M.CurrentDialogueFragment.Text);
            if (M.CurrentHub == null)
                s.Add(new NavItem("next", () => Loc.T("talk_next")) { Details = () => new List<string> { line }, Activate = () => { M.SkipBubble(); return null; } });
            else
                foreach (var b in M.SpawnedBubbles)
                {
                    var bubble = b;
                    string text = Speakers.Words(b.CurrentFragment != null ? b.CurrentFragment.Text : "");
                    s.Add(new NavItem("bubble" + text, () => text)
                    {
                        Details = () => new List<string> { line },
                        Activate = () => { if (bubble != null && bubble.CurrentFragment != null) bubble.OnBubbleClicked(); return null; },
                    });
                }
            return new List<NavSection> { s };
        }
    }
}
