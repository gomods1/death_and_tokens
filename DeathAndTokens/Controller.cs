using System;
using DeathAndTokens.Core;
using DeathAndTokens.Help;
using DeathAndTokens.Nav;
using DeathAndTokens.Patches;
using DeathAndTokens.Speech;
using UnityEngine;

namespace DeathAndTokens
{
    /// <summary>The mod's per-frame driver on a persistent GameObject. Everything that touches the game runs here.</summary>
    internal sealed class Controller : MonoBehaviour
    {
        private bool _greeted;
        private float _readyAt = -1f;

        private void Start()
        {
            Screens.Register();
            Buffers.Status.Refresher = GameScreens.Status.Lines;
        }

        private void Update()
        {
            try
            {
                Keys.Tick();
#if DEV
                Dev.Tick();
#endif
                if (!_greeted)
                {
                    // The language is known only once the game has loaded its options.
                    if (!Loc.Ready) return;
                    if (_readyAt < 0f) _readyAt = Time.unscaledTime;
                    if (Time.unscaledTime - _readyAt < 0.5f) return;
                    _greeted = true;
                    Say.Event(Loc.T("mod_loaded", Plugin.Version));
                    if (!BuildCheck.Known) Say.Event(Loc.T("mod_unknown_build"));
                }
                if (HelpMode.Open || Menus.SettingsScreen.Open) Keys.ModalFrame = Time.frameCount;
                if (GameScreens.Typing.Tick() || HelpMode.HandleKeys() || GlobalKeys()) ScreenRouter.UpdateNoInput();
                else ScreenRouter.Update();

                var active = ScreenRouter.Active;
                Keys.EscapeOwned = active != null && active.OwnsEscape;
                Keys.NavActive = active != null && active.OwnsNavigation;
                Keys.LettersActive = Keys.NavActive && active.Nav.LetterSearch;
                InputPatches.Tick();
                Deferred.Tick();
                Say.Tick();
            }
            catch (Exception ex)
            {
                Log.Error("Controller.Update: " + ex);
            }
        }

        /// <summary>Keys that work everywhere. Returns true when one was used this frame.</summary>
        private static bool GlobalKeys()
        {
            if (Keys.Ctrl)
            {
                if (Keys.Down(KeyCode.UpArrow)) { Keys.Claim(KeyCode.UpArrow); Buffers.Deeper(); return true; }
                if (Keys.Down(KeyCode.DownArrow)) { Keys.Claim(KeyCode.DownArrow); Buffers.TowardTop(); return true; }
                if (Keys.Down(KeyCode.LeftArrow)) { Keys.Claim(KeyCode.LeftArrow); Buffers.Switch(-1); return true; }
                if (Keys.Down(KeyCode.RightArrow)) { Keys.Claim(KeyCode.RightArrow); Buffers.Switch(1); return true; }
                return false;
            }
            if (Keys.Pressed(KeyCode.F1)) { Keys.Claim(KeyCode.F1); HelpMode.Toggle(); return true; }
            if (Keys.Pressed(KeyCode.F2)) { Keys.Claim(KeyCode.F2); Say.Text(Say.Last); return true; }
            return false;
        }

        private void OnApplicationQuit()
        {
            Say.Shutdown();
            Log.Close();
        }
    }
}
