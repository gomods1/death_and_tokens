using System;
using System.Collections.Generic;
using Articy.Project_Of_Death;
using Articy.Project_Of_Death.GlobalVariables;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using DeathAndTokens.Nav;
using DeathAndTokens.Speech;
using UnityEngine;

namespace DeathAndTokens.GameScreens
{
    /// <summary>A room of the main game (one GameScene of ElevatorManager), once the black fade is over.</summary>
    internal abstract class RoomScreen : ModScreen
    {
        protected abstract EScene Room { get; }
        public override int Priority => 10;

        public static bool In(EScene s)
        {
            var e = ElevatorManager.instance;
            return e != null && e.CurrentScene != null && !e.bIsChangingScene && e.GetCurrentScene() == s
                && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Game";
        }

        public override bool IsActive() => In(Room);

        private bool _shown;

        /// <summary>The place itself is described once per session, after its name and the first item.</summary>
        protected override void Announce()
        {
            base.Announce();
            if (_shown || !ModConfig.Cinematic || !Loc.Has("room_" + Id)) return;
            _shown = true;
            Say.Story(Loc.T("room_" + Id));
        }

        /// <summary>The lift button of the shop, the mirror room and the bar.</summary>
        protected static NavSection Leave(ElevatorButton b)
        {
            var s = new NavSection("leave", () => Loc.T("sec_leave"));
            if (b != null) s.Add(new NavItem("leave", () => Loc.T("go_elevator")) { Activate = () => { b.Interact(); return null; } });
            return s;
        }
    }

    internal sealed class ElevatorScreen : RoomScreen
    {
        // The order of a working day, not of the building.
        private static readonly EScene[] Floors = { EScene.Desktop, EScene.Office, EScene.Shop, EScene.Bar, EScene.DressingRoom, EScene.Elevator };
        protected override EScene Room => EScene.Elevator;
        public override string Id => "elevator";
        public override string Name => Loc.T("scr_elevator");

        protected override string Message() => Status.Day();

        private static string _sky;

        /// <summary>The sky behind the tower, when it has changed: day, night, or on fire when the world goes badly.</summary>
        protected override void Announce()
        {
            base.Announce();
            var sky = Elevator.instance.BackgroundRenderer.sprite;
            if (!ModConfig.Cinematic || sky == null || sky.name == _sky) return;
            _sky = sky.name;
            if (Loc.Has("sky_" + _sky)) Say.Story(Loc.T("sky_" + _sky));
        }

        /// <summary>The next place that is open on the day's way.</summary>
        protected override string FirstFocus
        {
            get
            {
                foreach (var f in Floors) if (Elevator.instance.GetElevatorButtonBySceneType(f).bIsEnabled) return "floor" + f;
                return null;
            }
        }

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("floors", () => Loc.T("sec_floors"));
            foreach (var f in Floors)
            {
                var b = Elevator.instance.GetElevatorButtonBySceneType(f);
                var floor = f;
                s.Add(new NavItem("floor" + f, () => Label(floor, b)) { Activate = () => Go(floor, b) });
            }
            return new List<NavSection> { s };
        }

        private static string Label(EScene f, ElevatorButton b)
        {
            var p = new List<string> { TextClean.Clean(b.GetHoverText()) };
            if (!b.bIsEnabled) p.Add(Loc.T("floor_closed"));
            if (f == EScene.Desktop && ShopNotification.instanceOffice.gameObject.activeInHierarchy) p.Add(Loc.T("floor_parcel"));
            if (f == EScene.DressingRoom && ShopNotification.instanceMirror.gameObject.activeInHierarchy) p.Add(Loc.T("floor_parcel"));
            if (f == EScene.DressingRoom && MirrorNotification.instance != null && MirrorNotification.instance.gameObject.activeInHierarchy) p.Add(Loc.T("floor_cloud"));
            return string.Join(", ", p.ToArray());
        }

        private ElevatorButton _ride;
        private float _height;

        private string Go(EScene f, ElevatorButton b)
        {
            if (!b.bIsEnabled) return Loc.T("floor_refused");
            var e = Elevator.instance;
            if (e.bIsMovingToFloor) return Loc.T("floor_moving");
            var stop = e.FloorList.Find(x => x.DestinationType == f);
            if (stop == null || f == EScene.Elevator) { b.Interact(); return null; }
            _ride = b;
            _height = stop.DestinationHeight;
            return Loc.T("floor_going", TextClean.Clean(b.GetHoverText()));
        }

        protected override void OnEnter() => _ride = null;

        /// <summary>
        /// The automatic ride is slow (up to 14 seconds). A mouse player scrolls the tower at up to MaxScrollVelocity and clicks
        /// the floor once it is in view, so the mod does the same: scroll, then the game's own ride for the last stretch.
        /// Choosing another floor meanwhile simply turns round.
        /// </summary>
        protected override void OnUpdate()
        {
            if (_ride == null) return;
            var e = Elevator.instance;
            float y = Mathf.MoveTowards(e.ScrollPosition.y, _height, e.MaxScrollVelocity * Time.deltaTime);
            e.SetElevatorPosition(new Vector3(e.ScrollPosition.x, y));
            if (Mathf.Abs(y - _height) > 2f) return;
            var b = _ride;
            _ride = null;
            b.Interact();
        }
    }

    internal sealed class ShopScreen : RoomScreen
    {
        protected override EScene Room => EScene.Shop;
        public override string Id => "shop";
        public override string Name => Loc.T("scr_shop");
        protected override string Message() => Status.Money();
        protected override string Context => Status.Day();

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("goods", () => Loc.T("sec_goods"));
            foreach (var it in ShopManager.instance.SpawnedItems)
            {
                var item = it;
                s.Add(new NavItem("goods" + it.ItemData.Id, () => Label(item))
                {
                    Details = () => new List<string>
                    {
                        TextClean.Clean(item.GetHoverText()),
                        Loc.T(item.ItemData.Template.item_data.item_type_category == item_type_category.ItemVisualAccessory ? "goods_clothes" : "goods_desk"),
                        UiText.Picture(item.Renderer),
                        // What would remain only makes sense for something you can pay.
                        SaveManager.instance.GetCurrentPlayerState().CanAfford(item.GetPrice()) ? Loc.T("goods_left", ArticyGlobalVariables.Default.inventory.money - item.GetPrice()) : Loc.T("goods_too_dear", item.GetPrice(), ArticyGlobalVariables.Default.inventory.money),
                    },
                    OnFocus = () => item.Hover(),
                    Activate = () =>
                    {
                        if (!SaveManager.instance.GetCurrentPlayerState().CanAfford(item.GetPrice()))
                            return Loc.T("goods_too_dear", item.GetPrice(), ArticyGlobalVariables.Default.inventory.money);
                        item.Interact();
                        return null;
                    },
                });
            }
            return new List<NavSection> { s, Leave(Shop.instance.GetComponentInChildren<ElevatorButton>()) };
        }

        private static string Label(ShopItem i)
        {
            string l = Loc.T("goods", TextClean.Soft(i.ItemData.Template.item_data.item_name), i.GetPrice());
            return SaveManager.instance.GetCurrentPlayerState().CanAfford(i.GetPrice()) ? l : l + ", " + Loc.T("goods_dear");
        }
    }

    internal sealed class MirrorScreen : RoomScreen
    {
        protected override EScene Room => EScene.DressingRoom;
        public override string Id => "mirror";
        public override string Name => Loc.T("scr_mirror");
        private static CarryoverPlayerState C => SaveManager.instance.GetCurrentCarryoverPlayerState();

        protected override List<NavSection> BuildSections()
        {
            var s = new NavSection("look", () => Loc.T("sec_look"));
            s.Add(Part("hat", HatName, d => { if (d > 0) Mirror.instance.NextHat(); else Mirror.instance.PreviousHat(); }, () => Mirror.instance.LookRendererHat));
            s.Add(Part("head", () => TextClean.Clean(C.GetCurrentHeadItem().Template.item_accessory_variation.item_variation_name), d => { if (d > 0) Mirror.instance.NextHead(); else Mirror.instance.PreviousHead(); }, () => Mirror.instance.LookRendererHead));
            s.Add(Part("body", () => TextClean.Clean(C.GetCurrentBodyItem().Template.item_accessory_variation.item_variation_name), d => { if (d > 0) Mirror.instance.NextBody(); else Mirror.instance.PreviousBody(); }, () => Mirror.instance.LookRendererBody));
            return new List<NavSection> { s, Leave(Mirror.instance.GetComponentInChildren<ElevatorButton>()) };
        }

        private static NavItem Part(string id, Func<string> value, Action<int> change, Func<SpriteRenderer> pic) => new NavItem(id, () => Loc.T("ui_selector", Loc.T("look_" + id), value()))
        {
            Adjust = d => { AudioManager.instance.PlayButtonClickMenu(); change(d); return value(); },
            Details = () => new List<string> { UiText.Picture(pic()) },
        };

        /// <summary>Hats have no name in the game: the mod's description of the picture, or its number.</summary>
        private static string HatName()
        {
            if (C.CurrentHatIndex < 0) return Loc.T("look_no_hat");
            var plain = ShopManager.instance.HatListGeneral;
            string key = "hat_" + (C.CurrentHatIndex < plain.Count ? plain[C.CurrentHatIndex].name : "");
            return Loc.Has(key) ? Loc.T(key) : Loc.T("look_hat_n", C.CurrentHatIndex + 1);
        }
    }

    internal sealed class BarScreen : RoomScreen
    {
        protected override EScene Room => EScene.Bar;
        public override string Id => "bar";
        public override string Name => Loc.T("scr_bar");
        public override bool IsActive() => base.IsActive() && !DialogueScreen.instance.gameObject.activeInHierarchy;

        protected override List<NavSection> BuildSections()
        {
            var b = Bar.instance;
            var s = new NavSection("people", () => Loc.T("sec_people"));
            var keeper = b.GetComponentInChildren<Bartender>();
            if (keeper != null) s.Add(new NavItem("bartender", () => Loc.T("spk_bartender")) { Details = () => new List<string> { UiText.Picture("DialogueCerri") }, Activate = () => { keeper.Interact(); return null; } });
            Patron(s, b.PatronMortimer, "spk_shopkeeper", "DialogueMortimer"); Patron(s, b.PatronJanitor, "spk_janitor", "DialogueGus"); Patron(s, b.PatronArchivist, "spk_archivist", "DialogueArchivist");
            Patron(s, b.PatronPlantGrim, "spk_plant", "DialogueHerbert"); Patron(s, b.PatronAnxietyGrim, "spk_anxiety", "DialogueFrank"); Patron(s, b.PatronAggressiveGrim, "spk_aggressive", "DialogueFlorian"); Patron(s, b.PatronNihilistGrim, "spk_nihilist", "DialoguePatronReaper");
            return new List<NavSection> { s, Leave(b.BarElevatorButton) };
        }

        private static void Patron(NavSection s, BarPatron p, string name, string picture)
        {
            if (p == null || !p.gameObject.activeInHierarchy) return;
            s.Add(new NavItem(name, () => p.bCanTalk ? Loc.T(name) : Loc.T(name) + ", " + Loc.T("bar_silent"))
            {
                Details = () => new List<string> { UiText.Picture(picture) },
                Activate = () => { if (!p.bCanTalk) return Loc.T("bar_silent"); p.Interact(); return null; },
            });
        }
    }

    /// <summary>The standing facts a sighted player sees or counts at a glance: the Status buffer.</summary>
    internal static class Status
    {
        public static string Day() => Loc.T("st_day", SaveManager.instance.GetCurrentPlayerState().GetCurrentDayNumberNotIndexThisHasOneAddedToIt());
        public static string Money() => Loc.T("st_money", ArticyGlobalVariables.Default.inventory.money);

        public static List<string> Lines()
        {
            var l = new List<string>();
            if (SaveManager.instance == null || ElevatorManager.instance == null || ElevatorManager.instance.CurrentScene == null || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Game") return l;
            l.Add(Day()); l.Add(Money());
            string m = Marks(); if (m != null) l.Add(m);
            return l;
        }

        /// <summary>The fax machine's two counters, and what is still open.</summary>
        public static string Marks()
        {
            var all = PaperworkManager.instance.PaperworkList;
            if (all.Count == 0) return null;
            int live = 0, die = 0;
            foreach (var p in all) { if (p.MarkStatus == EPaperworkMarkType.Live) live++; else if (p.MarkStatus == EPaperworkMarkType.Die) die++; }
            return Loc.T("st_marks", live, die, all.Count - live - die);
        }
    }
}
