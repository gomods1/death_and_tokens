using System;
using System.Collections.Generic;
using Articy.Unity;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using DeathAndTokens.Nav;
using DeathAndTokens.Speech;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeathAndTokens.GameScreens
{
    /// <summary>
    /// The game's six question boxes (start again, mark, fax, buy, end the day, end the comic). All are a text with
    /// Yes / No or OK buttons on a singleton, so one handler serves them: the question is spoken when the box opens and is
    /// the first detail of every answer. Escape and Backspace answer No (or OK when that is the only answer).
    /// </summary>
    internal sealed class ConfirmScreen : ModScreen
    {
        private readonly string _id;
        private readonly Func<MonoBehaviour> _box;
        private readonly Func<TMP_Text> _text;
        private readonly Func<Button> _yes, _no, _ok;
        private readonly Func<Toggle> _toggle;
        private MonoBehaviour _seen;
        private float _since;
        private int _frame;

        public ConfirmScreen(string id, Func<MonoBehaviour> box, Func<TMP_Text> text, Func<Button> yes, Func<Button> no, Func<Button> ok = null, Func<Toggle> toggle = null)
        {
            _id = id; _box = box; _text = text; _yes = yes; _no = no; _ok = ok; _toggle = toggle;
        }

        public override string Id => "confirm_" + _id;
        public override string Name => Loc.T("scr_confirm");
        public override int Priority => 80;
        public override bool OwnsEscape => true;

        public override bool IsActive()
        {
            // The game creates its boxes visible and hides them a moment later (returning to the menu): a box counts only once
            // it has stayed open, or its question would be announced, and could be answered, without having been asked.
            var b = _box();
            if (b == null || !b.gameObject.activeInHierarchy) { _seen = null; return false; }
            if (!ReferenceEquals(b, _seen)) { _seen = b; _since = Time.unscaledTime; _frame = Time.frameCount; }
            return Time.unscaledTime - _since > 0.1f && Time.frameCount - _frame > 3;
        }

        /// <summary>
        /// The game shows its marking question translated only the first time; afterwards it writes the English text into the box.
        /// Its own translation is still attached to the text, so that is what is said.
        /// </summary>
        protected override string Message()
        {
            var t = _text();
            var m = MarkConfirm.instance;
            if (m != null && t == m.TextPrompt && t.text == m.TextDefault)
            {
                var c = t.GetComponent<ArticyLocaCaretaker>();
                string own = c == null || string.IsNullOrEmpty(c.LocaKey) ? null : TextClean.Clean(ArticyDatabase.Localization.Localize(c.LocaKey));
                if (!string.IsNullOrEmpty(own) && own != c.LocaKey) return own;
            }
            return UiText.Of(t);
        }

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("answers", () => Loc.T("sec_answers"));
            s.Add(UiItems.Button("yes", _yes()));
            s.Add(UiItems.Button("ok", _ok?.Invoke()));
            s.Add(UiItems.Button("no", _no()));
            s.Add(UiItems.Toggle("toggle", _toggle?.Invoke()));
            foreach (var i in s.Items) i.Details = () => new List<string> { Message() };
            return new List<NavSection> { s };
        }

        protected override bool HandleScreenKeys()
        {
            if (!Keys.Pressed(KeyCode.Escape) && !Keys.Pressed(KeyCode.Backspace)) return false;
            Keys.Claim(KeyCode.Escape); Keys.Claim(KeyCode.Backspace);
            var b = _no();
            if (b == null || !b.gameObject.activeInHierarchy) b = _ok?.Invoke();
            if (b != null && b.gameObject.activeInHierarchy) b.onClick.Invoke();
            return true;
        }
    }
}
