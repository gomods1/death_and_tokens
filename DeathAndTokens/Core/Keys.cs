using System.Collections.Generic;
using UnityEngine;

namespace DeathAndTokens.Core
{
    /// <summary>
    /// The mod's keyboard reading, and which keys the game may not see (Patches/InputPatches asks <see cref="Hidden"/>).
    /// The game reads keys only through UnityEngine.Input, in InputManager.Update and CreditsController.Update, and either
    /// may run before the mod in a frame: navigation keys are therefore hidden by rule while a mod screen is active, not
    /// only once the mod has claimed them.
    /// </summary>
    internal static class Keys
    {
        /// <summary>True while the mod itself reads a key: the patches let that read through.</summary>
        public static bool ModReading;

        private static readonly HashSet<KeyCode> Claimed = new HashSet<KeyCode>();

        private enum Kind { Down, Held, Up }

#if DEV
        /// <summary>Keys pressed by the dev command channel for exactly one frame.</summary>
        public static readonly HashSet<KeyCode> Injected = new HashSet<KeyCode>();
#endif

        private static bool Read(KeyCode k, Kind kind)
        {
#if DEV
            if (Injected.Contains(k)) return kind != Kind.Up;
#endif
            bool before = ModReading;
            ModReading = true;
            try { return kind == Kind.Down ? Input.GetKeyDown(k) : kind == Kind.Held ? Input.GetKey(k) : Input.GetKeyUp(k); }
            finally { ModReading = before; }
        }

        public static bool Down(KeyCode k) => Read(k, Kind.Down);
        public static bool Held(KeyCode k) => Read(k, Kind.Held);

        public static bool Ctrl => Held(KeyCode.LeftControl) || Held(KeyCode.RightControl);
        public static bool Shift => Held(KeyCode.LeftShift) || Held(KeyCode.RightShift);
        public static bool Alt => Held(KeyCode.LeftAlt) || Held(KeyCode.RightAlt);

        /// <summary>Key pressed with exactly the given modifiers.</summary>
        public static bool Pressed(KeyCode k, bool ctrl = false, bool shift = false, bool alt = false) =>
            Down(k) && Ctrl == ctrl && Shift == shift && Alt == alt;

        /// <summary>A mod modal (help, settings) is open or closed this frame: Escape must not reach the game.</summary>
        public static int ModalFrame = -10;
        public static bool ModalActive => Time.frameCount - ModalFrame <= 1;

        private static int _escFrame = -10;
        /// <summary>The active mod screen handles Escape itself (one frame of memory: closing a window must not pause too).</summary>
        public static bool EscapeOwned { get => Time.frameCount - _escFrame <= 1; set { if (value) _escFrame = Time.frameCount; } }

        /// <summary>A mod screen drives the keyboard focus; set every frame by the controller.</summary>
        public static bool NavActive;
        /// <summary>That screen also uses letters to jump, so W A S D must not scroll the game.</summary>
        public static bool LettersActive;

        /// <summary>The mod used this key: the game does not see it until it is released.</summary>
        public static void Claim(KeyCode k) => Claimed.Add(k);

        public static void Tick() => Claimed.RemoveWhere(k => !Held(k) && !Read(k, Kind.Up));

        private static bool IsNav(KeyCode k)
        {
            switch (k)
            {
                case KeyCode.UpArrow: case KeyCode.DownArrow: case KeyCode.LeftArrow: case KeyCode.RightArrow:
                case KeyCode.Tab: case KeyCode.Return: case KeyCode.KeypadEnter: case KeyCode.Backspace:
                case KeyCode.Home: case KeyCode.End:
                    return true;
            }
            return false;
        }

        public static bool Hidden(KeyCode k)
        {
            if (ModReading) return false;
            if (Claimed.Contains(k)) return true;
            if (k == KeyCode.Escape || k == KeyCode.F10) return ModalActive || EscapeOwned;
            if (NavActive || ModalActive)
            {
                if (IsNav(k)) return true;
                if ((LettersActive || ModalActive) && k >= KeyCode.A && k <= KeyCode.Z) return true;
            }
            return false;
        }
    }
}
