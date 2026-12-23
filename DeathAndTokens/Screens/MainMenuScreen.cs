using System.Collections.Generic;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using DeathAndTokens.Nav;
using UnityEngine.SceneManagement;

namespace DeathAndTokens.GameScreens
{
    /// <summary>IntroController is both the main menu (scene "Intro") and the pause menu (every other scene).</summary>
    internal sealed class MainMenuScreen : ModScreen
    {
        private static IntroController C => IntroController.instance;

        public static bool Paused
        {
            get { string s = SceneManager.GetActiveScene().name; return s != "Intro" && s != "World"; }
        }

        /// <summary>The outro video plays after New Game or Continue was chosen; the buttons do nothing more by then.</summary>
        private static bool Leaving => !Paused && C.MainMenuPlayer != null && (C.MainMenuPlayer.url ?? "").Contains(IntroController.OutroClipName);

        public override string Id => Paused ? "pause" : "main_menu";
        public override string Name => Loc.T(Paused ? "scr_pause" : "scr_main_menu");
        public override int Priority => 50;

        public override bool IsActive() =>
            C != null && C.gameObject.activeInHierarchy && !C.Blackness.gameObject.activeInHierarchy && !Leaving
            // While a game loads the menu is still there for a moment; as a pause menu it always offers the way back.
            && (!Paused || C.ButtonExit.gameObject.activeSelf);

        private static bool _shown;

        /// <summary>The buttons get the game's language a frame after they appear.</summary>
        protected override bool ReadyToAnnounce() => UnityEngine.Time.unscaledTime - EnteredAt > 0.08f;

        /// <summary>The title picture, once per start.</summary>
        protected override void Announce()
        {
            base.Announce();
            if (_shown || Paused || !ModConfig.Cinematic) return;
            _shown = true;
            // After a certain choice in the story the title is painted over.
            var over = C.ImageNameOverlay;
            string other = over != null && over.isActiveAndEnabled && over.color.a > 0.5f ? UiText.Picture(over) : null;
            Speech.Say.Story(other ?? Loc.T("room_main_menu"));
        }

        protected override List<NavSection> BuildSections()
        {
            // Playing first, then looking around, then settings, links out of the game, and leaving last.
            var s = new NavSection("menu", () => Name);
            s.Add(UiItems.Button("resume", C.ButtonExit));
            s.Add(UiItems.Button("continue", C.ButtonContinue));
            s.Add(UiItems.Button("new", C.ButtonNewGame));
            s.Add(UiItems.Button("new_plus", C.ButtonNewGamePlus));
            s.Add(UiItems.Button("gallery", C.ButtonGallery, () =>
            {
                string l = UiText.Label(C.ButtonGallery.gameObject);
                return GalleryNotification.instance != null && GalleryNotification.instance.gameObject.activeInHierarchy ? l + ", " + Loc.T("val_new") : l;
            }));
            s.Add(UiItems.Button("options", C.ButtonOptions));
            s.Add(Menus.SettingsScreen.EntryItem());
            s.Add(UiItems.Button("discord", C.ButtonWishlist, () => Loc.T("opens_browser", UiText.Label(C.ButtonWishlist.gameObject))));
            s.Add(UiItems.Button("craftcraft", C.ButtonWishlistCraftCraft, () => Loc.T("opens_browser", Loc.T("menu_craftcraft"))));
            s.Add(UiItems.Button("to_menu", C.ButtonMainMenu));
            s.Add(UiItems.Button("quit", C.ButtonQuit));
            return new List<NavSection> { s };
        }
    }
}
