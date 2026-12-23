using System;
using System.Collections.Generic;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using DeathAndTokens.Nav;
using DeathAndTokens.Speech;
using UnityEngine;

namespace DeathAndTokens.GameScreens
{
    /// <summary>
    /// Grim's desk. Sections by meaning: the day's work (letter, profiles, fax), the things on the desk, the drawers.
    /// Enter uses a thing as a click does; Left and Right move it between the left drawer, the desk and the right drawer,
    /// which a mouse player does by dragging.
    /// </summary>
    internal sealed class DeskScreen : RoomScreen
    {
        protected override EScene Room => EScene.Desktop;
        public override string Id => "desk";
        public override string Name => Loc.T("scr_desk");
        protected override string Message() => Status.Day();
        protected override string Context => Status.Day();
        private bool _news;

        public override bool IsActive() => base.IsActive() && !FaxMachine.instance.bIsFaxTransmitting;
        protected override void OnEnter() => _news = Phone.instance.bHasNotification;

        protected override void OnUpdate()
        {
            bool now = Phone.instance.bHasNotification;
            if (now && !_news) Say.Event(Loc.T("phone_new"));
            _news = now;
            var v = VoteCounter.instance;
            bool done = v != null && v.gameObject.activeInHierarchy && v.bVoteEnded;
            if (done && !_voted) Say.Event(Things.Label(v));
            _voted = done;
        }

        private bool _voted;

        protected override List<NavSection> BuildSections()
        {
            var work = new NavSection("work", () => Loc.T("sec_work"));
            if (!Hidden(LetterOfFate.instance)) work.Add(Letter());
            foreach (var p in PaperworkManager.instance.PaperworkList) if (!Hidden(p)) work.Add(Profile(p));
            if (!Hidden(FaxMachine.instance)) work.Add(Fax());

            var things = new NavSection("things", () => Loc.T("sec_things"));
            var left = Drawer(GrimDesk.instance.DrawerLeft, "drawer_left");
            var right = Drawer(GrimDesk.instance.DrawerRight, "drawer_right");
            if (!Hidden(PhoneTable.instance)) Place(PhoneTable.instance, things, left, right);
            foreach (var d in GrimDesk.instance.DeskObjects)
                if (d != null && d.gameObject.activeInHierarchy && !Hidden(d) && !(d is LetterOfFate) && !(d is FaxMachine) && !(d is PhoneTable)) Place(d, things, left, right);
            var votes = VoteCounter.instance;
            if (votes != null && votes.gameObject.activeInHierarchy && !Hidden(votes) && !GrimDesk.instance.DeskObjects.Contains(votes)) Place(votes, things, left, right);
            var coins = GrimDesk.instance.SalaryCoinList.FindAll(c => c != null && !Hidden(c));
            if (coins.Count > 0) things.Add(Coins(coins));
            if (PawPrints.instance.gameObject.activeInHierarchy)
                things.Add(new NavItem("paws", () => Loc.T("thing_paws")) { Details = () => new List<string> { TextClean.Clean(PawPrints.instance.GetHoverText()) } });
            return new List<NavSection> { work, things, left, right };
        }

        /// <summary>In a closed drawer: out of sight, so out of the list.</summary>
        private static bool Hidden(DeskItem d) => d == null || (d.IsInDrawer() && !d.GetDrawer().IsOpen());

        private static void Place(DeskItem d, NavSection desk, NavSection left, NavSection right)
        {
            var i = Things.Item(d);
            if (d.ItemStatus.DrawerStatus == ELeftOrRight.Left) left.Add(i);
            else if (d.ItemStatus.DrawerStatus == ELeftOrRight.Right) right.Add(i);
            else desk.Add(i);
        }

        private static NavSection Drawer(GrimDeskDrawer d, string name)
        {
            var s = new NavSection(name, () => Loc.T(name));
            s.Add(new NavItem(name, () => Loc.T(d.IsOpen() ? "drawer_open" : "drawer_closed", Loc.T(name)))
            {
                Activate = () => { d.Interact(); return Loc.T(d.IsOpen() ? "drawer_open" : "drawer_closed", Loc.T(name)); },
            });
            return s;
        }

        private static NavItem Letter()
        {
            var l = LetterOfFate.instance;
            return Things.Movable(l, new NavItem("letter", () => Loc.T(l.bIsOpen ? "letter_open" : "letter_closed", TextClean.Clean(l.TextLetterFront.text)))
            {
                Activate = () => { l.Interact(); return l.bIsOpen ? LetterText() : Loc.T("letter_shut"); },
                Details = () => l.bIsOpen ? LetterLines() : new List<string> { TextClean.Clean(l.GetHoverText()) },
            });
        }

        private static List<string> LetterLines()
        {
            var l = TextClean.Lines(LetterOfFate.instance.TextLetterTop.text);
            l.AddRange(TextClean.Lines(LetterOfFate.instance.TextLetterBottom.text));
            return l;
        }

        private static string LetterText() => TextClean.Sentences(LetterLines());

        private static NavItem Profile(Paperwork p) => Things.Movable(p, new NavItem("profile" + p.GetProfile().Id, () => ProfileScreen.Summary(p) + RowStart(p))
        {
            Activate = () => { ProfileScreen.Open(p); return null; },
            Details = () => { var l = ProfileScreen.Lines(p); l.Add(Place(p)); return l; },
        });

        // The game lays the day's profiles out in rows of four, and some letters give orders by row or side ("the bottom row").
        private const int PerRow = 4;
        private static int Rows => (PaperworkManager.instance.PaperworkList.Count + PerRow - 1) / PerRow;
        private static string RowStart(Paperwork p) =>
            Rows > 1 && p.OrderIndex % PerRow == 0 ? ", " + Loc.T("row_start", p.OrderIndex / PerRow + 1) : "";
        private static string Place(Paperwork p)
        {
            int all = PaperworkManager.instance.PaperworkList.Count, row = p.OrderIndex / PerRow;
            return Loc.T("row_place", row + 1, Rows, p.OrderIndex % PerRow + 1, Mathf.Min(PerRow, all - row * PerRow));
        }

        private static NavItem Fax()
        {
            var f = FaxMachine.instance;
            return Things.Movable(f, new NavItem("fax", () => Loc.T(PaperworkManager.instance.AreAllMarked() ? "fax_ready" : "fax_waiting"))
            {
                Activate = () => { f.Interact(); return null; },
                Details = () => new List<string> { Status.Marks(), TextClean.Clean(f.GetHoverText()) },
            });
        }

        private static NavItem Coins(List<SalaryCoin> coins) => new NavItem("coins", () => Loc.N("thing_coins", coins.Count))
        {
            Details = () => new List<string> { TextClean.Clean(coins[0].GetHoverText()) },
            Activate = () =>
            {
                if (!PiggyBank.instance.gameObject.activeInHierarchy) { coins[0].Interact(); return null; }
                PiggyBank.instance.DepositCoin(coins[0]);
                return Loc.T("coin_banked", SaveManager.instance.GetCurrentCarryoverPlayerState().AmountOfMoneyBanked);
            },
        };
    }

    /// <summary>The things on the desk: name, state, what Enter does, where Left and Right put them.</summary>
    internal static class Things
    {
        private static readonly Dictionary<Type, string> OwnNames = new Dictionary<Type, string>
        {
            { typeof(MarkerOfDeath), "thing_marker" }, { typeof(PhoneTable), "thing_phone" }, { typeof(Flyer), "thing_flyer" },
            { typeof(Egg), "thing_egg" }, { typeof(Piglet), "thing_piglet" }, { typeof(VoteCounter), "thing_votes" },
        };

        public static string Name(DeskItem d)
        {
            if (d is Spirit) return TextClean.Clean(d.GetHoverText());
            if (OwnNames.TryGetValue(d.GetType(), out string key)) return Loc.T(key);
            string n = TextClean.Clean(d.GetItemTemplate()?.Template.item_data.item_name);
            // The game's names are grand riddles ("Infernal illuminator"); the picture says plainly what the thing is.
            string kind = "kind_" + d.GetType().Name;
            string plain = Loc.Has(kind) ? Loc.T(kind) : null;
            if (string.IsNullOrEmpty(n)) return plain ?? d.name;
            return plain == null ? TextClean.Soft(n) : Loc.T("thing_named", TextClean.Soft(n), plain);
        }

        private static string State(DeskItem d)
        {
            switch (d)
            {
                case MarkerOfDeath m: return m.IsPickedUp() ? Loc.T("in_hand") : null;
                case Eraser e: return e.IsPickedUp() ? Loc.T("in_hand") : null;
                case DeskLamp l: return Loc.T(l.Light.gameObject.activeSelf ? "val_on" : "val_off");
                case Radio _: return Loc.T("radio_" + SaveManager.instance.GetCurrentCarryoverPlayerState().CurrentDesktopMusic);
                case PiggyBank _: return Loc.T("bank_holds", SaveManager.instance.GetCurrentCarryoverPlayerState().AmountOfMoneyBanked);
                case DecisionCoin c: return c.bIsSpinning ? null : CoinSide(c);
                case Calendar _: return Status.Day();
                case VoteCounter v:
                    if (v.bVoteEnded) return Loc.T("votes_done", TextClean.Clean(v.TextVoteResult.text), TextClean.Clean(v.TextLivePercentage.text), TextClean.Clean(v.TextDiePercentage.text));
                    return v.bVoteInProgress ? Loc.T("votes_running", Mathf.CeilToInt(v.CurrentVoteTimer)) : null;
                case PhoneTable _: return Phone.instance.bHasNotification ? Loc.T("phone_waiting") : null;
            }
            return null;
        }

        public static string Label(DeskItem d)
        {
            string s = State(d);
            return s == null ? Name(d) : Name(d) + ", " + s;
        }

        public static NavItem Item(DeskItem d) => Movable(d, new NavItem("thing" + d.name, () => Label(d))
        {
            Details = () => Details(d),
            Activate = () => Use(d),
        });

        private static List<string> Details(DeskItem d)
        {
            var l = new List<string>();
            if (d is ChaosGlobe) l.AddRange(Globe());
            var t = d.GetItemTemplate();
            string text = t != null ? t.Template.item_data.item_description : null;
            l.Add(TextClean.Clean(string.IsNullOrEmpty(text) ? d.GetHoverText() : text));
            l.Add(UiText.Picture(d.GetComponent<SpriteRenderer>()));
            return l;
        }

        private static string Use(DeskItem d)
        {
            if (d is DecisionCoin spun)
            {
                if (d.IsInDrawer()) return Loc.T("use_on_desk");
                if (spun.bIsSpinning) return Loc.T("coin_flips");
            }
            ((Interactable)d).Interact();
            switch (d)
            {
                case DecisionCoin c: Deferred.Run(() => WhenLanded(c, Time.unscaledTime + 4f), 0.3f); return Loc.T("coin_flips");
                case Spiritometer s: Deferred.Say(() => Breath(s), 1.7f); return null;
                case ChaosGlobe _: return TextClean.Sentences(Globe());
                case PhoneTable _: return null;
                case MarkerOfDeath m: return Loc.T(m.IsPickedUp() ? "picked_up" : "put_down", Name(d));
                case Eraser e: return Loc.T(e.IsPickedUp() ? "picked_up" : "put_down", Name(d));
            }
            // Things that do nothing answer with their text; the others answer with their own sound.
            return d is Plaque || d is Flyer ? TextClean.Clean(d.GetHoverText()) : State(d);
        }

        private static string CoinSide(DecisionCoin c) => Loc.T(c.CoinRenderer.sprite == c.SpriteAnkh ? "coin_ankh" : "coin_skull");

        private static void WhenLanded(DecisionCoin c, float until)
        {
            if (c == null) return;
            if (c.bIsSpinning && Time.unscaledTime < until) Deferred.Run(() => WhenLanded(c, until));
            else Say.Text(CoinSide(c));
        }

        private static string Breath(Spiritometer s)
        {
            var l = new List<string>();
            if (s.IndicatorEcologyPos.gameObject.activeSelf) l.Add(Loc.T("stat_ecology"));
            if (s.IndicatorPeacePos.gameObject.activeSelf) l.Add(Loc.T("stat_peace"));
            if (s.IndicatorHealthPos.gameObject.activeSelf) l.Add(Loc.T("stat_health"));
            if (s.IndicatorProsperityPos.gameObject.activeSelf) l.Add(Loc.T("stat_prosperity"));
            return l.Count == 0 ? Loc.T("breath_none") : Loc.T("breath", string.Join(", ", l.ToArray()));
        }

        /// <summary>The globe's four quarters and its middle: the picture each one shows now, worst to best in five steps.</summary>
        private static List<string> Globe()
        {
            var g = ChaosGlobe.instance;
            var p = SaveManager.instance.GetCurrentPlayerState();
            string One(string name, EStat s)
            {
                int i = g.GetParameterThresholdIndex(s, p.GetStat(s));
                return Loc.T("globe_part", Loc.T(name), Loc.T("globe_" + i), Loc.T("globe_" + s + "_" + i));
            }
            return new List<string>
            {
                One("stat_ecology", EStat.ECOLOGY), One("stat_peace", EStat.PEACE), One("stat_health", EStat.HEALTH), One("stat_prosperity", EStat.PROSPERITY),
            };
        }

        /// <summary>Left and Right move a thing one place along left drawer, desk, right drawer, as dragging does.</summary>
        public static NavItem Movable(DeskItem d, NavItem i)
        {
            if (d is Draggable g && g.CanDrag()) i.Adjust = dir => Move(d, g, dir);
            return i;
        }

        private static string Move(DeskItem d, Draggable g, int dir)
        {
            int at = !d.IsInDrawer() ? 0 : d.ItemStatus.DrawerStatus == ELeftOrRight.Left ? -1 : 1;
            int to = Mathf.Clamp(at + dir, -1, 1);
            if (to != at)
            {
                if (d is Paperwork && MarkerOfDeath.instance.IsPickedUp()) MarkerOfDeath.instance.Drop();
                if (at != 0) { g.HandleDragOutOfDrawer(); if (to == 0) d.transform.position = d.OriginPosition; }
                if (to != 0)
                {
                    var drawer = to < 0 ? GrimDesk.instance.DrawerLeft : GrimDesk.instance.DrawerRight;
                    if (!drawer.IsOpen()) drawer.Interact();
                    g.HandleDropIntoDrawer(drawer);
                    d.transform.localPosition = new Vector3(5f * to, 0f, d.transform.localPosition.z);
                }
                SaveManager.instance.MarkSavegameDirty();
            }
            return Loc.T(!d.IsInDrawer() ? "at_desk" : d.ItemStatus.DrawerStatus == ELeftOrRight.Left ? "at_left" : "at_right");
        }
    }

    /// <summary>One profile taken up from the desk (also the developers' profiles of the credits): read it, then choose.</summary>
    internal sealed class ProfileScreen : ModScreen
    {
        private static Paperwork _p;
        public override string Id => "profile";
        public override string Name => Summary(_p);
        public override int Priority => 20;
        public override bool OwnsEscape => true;

        public override bool IsActive() => _p != null && _p.gameObject.activeInHierarchy && _p.Status == EPaperworkStatus.FOCUS && !_p.bFadingOut;

        public static void Open(Paperwork p)
        {
            if (Eraser.instance != null && Eraser.instance.IsPickedUp()) Eraser.instance.Drop();
            _p = p;
            if (p.Status == EPaperworkStatus.DESK) p.Interact();
        }

        public static string Summary(Paperwork p)
        {
            var facts = new List<string>();
            foreach (var t in new[] { p.TextName, p.TextAge, p.TextPosition }) { string f = TextClean.Clean(t.text); if (!string.IsNullOrEmpty(f)) facts.Add(f); }
            // The people of the hidden story are printed on red paper; the colour is all the game shows, so it is all that is said.
            if (ProfileManager.instance.SubplotProfiles.Contains(p.GetProfile())) facts.Add(Loc.T("red_paper"));
            string s = string.Join(", ", facts.ToArray());
            return p.MarkStatus == EPaperworkMarkType.Unmarked ? s : s + ", " + Loc.T(p.MarkStatus == EPaperworkMarkType.Live ? "marked_live" : "marked_die");
        }

        public static List<string> Lines(Paperwork p) => new List<string> { TextClean.Clean(p.TextSituation.text), Photo(p) };

        private static string Photo(Paperwork p)
        {
            string d = Portraits.Describe(p.ImagePhoto);
            return d == null ? null : Loc.T("photo", d);
        }

        protected override string Message() => TextClean.Clean(_p.TextSituation.text);
        protected override string Context => "profile" + _p.GetProfile().Id;
        protected override string Hint() => _p.bIsCreditsProfile ? null : Loc.T("hint_profile");

        protected override List<NavSection> BuildSections()
        {
            var c = new NavSection("choice", () => Loc.T("sec_choice"));
            c.Add(Mark(EPaperworkMarkType.Live)); c.Add(Mark(EPaperworkMarkType.Die));
            if (_p.IsMarked() && Eraser.instance != null && Eraser.instance.gameObject.activeInHierarchy)
                c.Add(new NavItem("erase", () => Loc.T("erase")) { Activate = Erase });
            if (!_p.bIsCreditsProfile) c.Add(new NavItem("back", () => Loc.T("profile_back")) { Activate = () => { Close(); return null; } });

            var r = new NavSection("read", () => Loc.T("sec_profile"));
            r.Add(NavItem.Text("who", () => Summary(_p)));
            r.Add(NavItem.Text("story", () => TextClean.Clean(_p.TextSituation.text)));
            string pic = Photo(_p);
            if (pic != null) r.Add(NavItem.Text("photo", () => pic));
            return new List<NavSection> { c, r };
        }

        private static NavItem Mark(EPaperworkMarkType t) => new NavItem("mark" + t, () =>
            TextClean.Soft((t == EPaperworkMarkType.Live ? _p.LabelLive : _p.LabelDie).text) + (_p.MarkStatus == t ? ", " + Loc.T("val_chosen") : ""))
        {
            Details = () => Effects(t),
            Activate = () =>
            {
                if (_p.IsMarked()) return Loc.T(_p.MarkStatus == t ? "already_marked" : "needs_eraser");
                if (!MarkerOfDeath.instance.IsPickedUp()) MarkerOfDeath.instance.Interact();
                (t == EPaperworkMarkType.Live ? _p.MarkLive : _p.MarkDie).Interact();
                return null;
            },
        };

        private static string Erase()
        {
            if (!Eraser.instance.IsPickedUp()) Eraser.instance.Interact();
            (_p.MarkStatus == EPaperworkMarkType.Live ? _p.MarkLive : _p.MarkDie).Interact();
            return Loc.T("erased");
        }

        /// <summary>
        /// What the choice does to the world, as far as the game shows it: the symbols beside the mark while the mouse is over it,
        /// drawn by the game itself (HoverMark) and visible only in the light of the sin bulb.
        /// </summary>
        private static List<string> Effects(EPaperworkMarkType t)
        {
            var l = new List<string>();
            var lamp = Articy.Project_Of_Death.GlobalVariables.ArticyGlobalVariables.Default.inventory;
            if (!lamp.sin_bulb || !lamp.desklamp || _p.bIsCreditsProfile) return l;
            _p.HoverMark(t);
            void One(string name, SpriteRenderer plus, SpriteRenderer minus)
            {
                bool up = plus.gameObject.activeSelf, down = minus.gameObject.activeSelf;
                string v = (up && plus.sprite == _p.SpriteUnknown) || (down && minus.sprite == _p.SpriteUnknown) ? "effect_unknown" : up ? "effect_plus" : down ? "effect_minus" : "effect_none";
                l.Add(Loc.T(v, Loc.T(name)));
            }
            One("stat_ecology", _p.SpriteSinEcoPlus, _p.SpriteSinEcoMinus); One("stat_peace", _p.SpriteSinPeacePlus, _p.SpriteSinPeaceMinus);
            One("stat_health", _p.SpriteSinHealthPlus, _p.SpriteSinHealthMinus); One("stat_prosperity", _p.SpriteSinProsperityPlus, _p.SpriteSinProsperityMinus);
            _p.UnHoverMark();
            return l;
        }

        private static void Close()
        {
            if (_p.bIsCreditsProfile) return;
            if (Eraser.instance.IsPickedUp()) Eraser.instance.Drop();
            if (_p.Status == EPaperworkStatus.FOCUS) _p.Interact();
        }

        protected override bool HandleScreenKeys()
        {
            if (!Keys.Pressed(KeyCode.Escape) && !Keys.Pressed(KeyCode.Backspace)) return false;
            Keys.Claim(KeyCode.Escape); Keys.Claim(KeyCode.Backspace);
            Close();
            return true;
        }
    }

    /// <summary>The phone in Grim's hand: the news of the day, newest page first as shown, one message per item.</summary>
    internal sealed class PhoneScreen : ModScreen
    {
        private int _count;
        public override string Id => "phone";
        public override string Name => Loc.T("thing_phone");
        public override int Priority => 25;
        public override bool OwnsEscape => true;
        public override bool IsActive() => RoomScreen.In(EScene.Desktop) && Phone.instance.bIsFocused;

        private static List<string> News()
        {
            var l = new List<string>();
            foreach (var part in (Phone.instance.TextNews.text ?? "").Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                string s = TextClean.Clean(part);
                if (!string.IsNullOrEmpty(s)) l.Add(s);
            }
            return l;
        }

        protected override void OnEnter() => _count = News().Count;

        protected override void OnUpdate()
        {
            int n = News().Count;
            if (n > _count) Say.Event(Loc.N("phone_more", n - _count));
            _count = n;
        }

        protected override string Message() => Loc.N("phone_count", _count);

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("news", () => Loc.T("sec_news"));
            var news = News();
            for (int i = 0; i < news.Count; i++) { string t = news[i]; s.Add(NavItem.Text("news" + i, () => t)); }
            var c = new NavSection("close", () => Loc.T("sec_leave"));
            c.Add(new NavItem("close", () => Loc.T("phone_close")) { Activate = () => { Phone.instance.Interact(); return null; } });
            return new List<NavSection> { s, c };
        }

        protected override bool HandleScreenKeys()
        {
            if (!Keys.Pressed(KeyCode.Escape) && !Keys.Pressed(KeyCode.Backspace)) return false;
            Keys.Claim(KeyCode.Escape); Keys.Claim(KeyCode.Backspace);
            Phone.instance.Interact();
            return true;
        }
    }
}
