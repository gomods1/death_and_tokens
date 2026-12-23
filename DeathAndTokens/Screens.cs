using DeathAndTokens.GameScreens;
using DeathAndTokens.Nav;

namespace DeathAndTokens
{
    /// <summary>Every screen handler, registered once at startup. The game's singletons are recreated when it returns to
    /// the menu, so handlers look them up each time and never keep them.</summary>
    internal static class Screens
    {
        public static void Register()
        {
            ModScreen[] all =
            {
                new Menus.SettingsScreen(),
                new ConfirmScreen("restart", () => RestartConfirm.instance, () => RestartConfirm.instance.TextConfirm, () => RestartConfirm.instance.ButtonYes, () => RestartConfirm.instance.ButtonNo),
                new ConfirmScreen("mark", () => MarkConfirm.instance, () => MarkConfirm.instance.TextPrompt, () => MarkConfirm.instance.ButtonYes, () => MarkConfirm.instance.ButtonNo, toggle: () => MarkConfirm.instance.ToggleOptOut),
                new ConfirmScreen("fax", () => FaxConfirm.instance, () => FaxConfirm.instance.TextConfirm, () => FaxConfirm.instance.ButtonYes, () => FaxConfirm.instance.ButtonNo, () => FaxConfirm.instance.ButtonOk),
                new ConfirmScreen("buy", () => BuyConfirm.instance, () => BuyConfirm.instance.TextConfirm, () => BuyConfirm.instance.ButtonYes, () => BuyConfirm.instance.ButtonNo, () => BuyConfirm.instance.ButtonOk),
                new ConfirmScreen("end_day", () => EndDayConfirm.instance, () => EndDayConfirm.instance.TextConfirm, () => EndDayConfirm.instance.ButtonYes, () => EndDayConfirm.instance.ButtonNo),
                new ConfirmScreen("end_comic", () => ComicEndConfirm.instance, () => ComicEndConfirm.instance.TextPrompt, () => ComicEndConfirm.instance.ButtonYes, () => ComicEndConfirm.instance.ButtonNo),
                new MainMenuScreen(), new OptionsScreen(), new GalleryView(), new PostGameScreen(), new CreditsScreen(),
                new TalkScreen(), new BubbleScreen(),
                new ComicScreen(), new DeskScreen(), new ProfileScreen(), new PhoneScreen(), new ElevatorScreen(), new ShopScreen(), new MirrorScreen(), new BarScreen(),
            };
            foreach (var s in all) ScreenRouter.Register(s);
        }
    }
}
