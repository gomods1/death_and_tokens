using System;
using DeathAndTokens.Core;
using DeathAndTokens.Game;
using UnityEngine.UI;

namespace DeathAndTokens.Nav
{
    /// <summary>Navigator items for the game's uGUI controls. They are operated through their own handlers, never by the mouse.</summary>
    internal static class UiItems
    {
        /// <summary>A button, or null when it is not on screen. The label is the button's text unless a name is given.</summary>
        public static NavItem Button(string id, Button b, Func<string> name = null)
        {
            if (b == null || !b.gameObject.activeInHierarchy) return null;
            Func<string> label = () => name?.Invoke() ?? UiText.Label(b.gameObject) ?? b.name;
            return new NavItem(id, () => b.IsInteractable() ? label() : label() + ", " + Loc.T("val_unavailable"))
            {
                Activate = () =>
                {
                    if (b == null || !b.IsInteractable()) return Loc.T("val_unavailable");
                    b.onClick.Invoke();
                    return null;
                },
            };
        }

        public static NavItem Toggle(string id, Toggle t, Func<string> name = null)
        {
            if (t == null || !t.gameObject.activeInHierarchy) return null;
            Func<string> state = () => Loc.T(t.isOn ? "ui_checked" : "ui_unchecked");
            return new NavItem(id, () => Loc.T("ui_checkbox", name?.Invoke() ?? UiText.Label(t.gameObject) ?? t.name, state()))
            {
                Activate = () =>
                {
                    if (!t.IsInteractable()) return Loc.T("val_unavailable");
                    t.isOn = !t.isOn;
                    return state();
                },
            };
        }
    }
}
