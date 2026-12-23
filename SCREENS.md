# Screens (verified = heard in the running game)

| Screen | Game class | Mod handler | Status |
|---|---|---|---|
| Logo video | IntroController (Blackness) | none, silent for some seconds | announced by nothing: the mod's greeting plays before it |
| Main menu, pause menu | IntroController | MainMenuScreen | verified, pause with real keys |
| Start again, mark, fax, buy, end day, end comic | RestartConfirm, MarkConfirm, FaxConfirm, BuyConfirm, EndDayConfirm, ComicEndConfirm | ConfirmScreen | verified; the fax box with OK only (profiles left) not seen |
| Options, streamer page | OptionsManager | OptionsScreen, Typing | verified, typing with real keys; resolution and screen mode not changed |
| Gallery | GalleryScreen | GalleryView | verified locked; unlocked entries not seen |
| Mod settings, help | (mod) | SettingsScreen, HelpMode | verified |
| Intro, alternative and ending comics | ComicManager, ComicPage, ComicPageEnd | ComicScreen | verified |
| Conversations (Fate, cat, bar) | DialogueScreen | TalkScreen | verified |
| Speech bubbles (shop, mirror, post game) | SpeechBubbleManager | BubbleScreen | verified in the shop and post game |
| Desk | GameScene Desktop, GrimDesk | DeskScreen, Things | verified |
| Profile | Paperwork | ProfileScreen | verified, red paper, Fate's and your own included |
| Phone | Phone | PhoneScreen | verified |
| Elevator | Elevator | ElevatorScreen | verified |
| Shop | Shop, ShopManager | ShopScreen | verified |
| Mirror | Mirror | MirrorScreen | verified, all 22 talks of the conscience |
| Bar | Bar | BarScreen | verified, all guests |
| Mortimer's offer | MortimerPostGame | PostGameScreen | verified, both coins |
| Credits | CreditsController | CreditsScreen, ProfileScreen | verified |
| Demo end screen | DemoEndScreen | none | only in the demo build |
| Debug panel | DebugPanelHUD | none | developers only |
