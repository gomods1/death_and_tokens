# Hooked game functions (Harmony, by name, fail-soft) - build with Assembly-CSharp.dll of 846,336 bytes

| Target | Kind | Used for |
|---|---|---|
| UnityEngine.Input.GetKeyDown(KeyCode), GetKey(KeyCode), GetKeyUp(KeyCode) | prefix | hide the mod's keys from the game (Core/Keys.Hidden) |
| AudioManager.PlayVoiceClip(string, Entity) | postfix | whether the line just shown has an actor's voice |
| MoneyNotification.MoneyNotificationRoutine(float, int) | postfix on the iterator's start | say pay and payments when they are shown |

Everything else is read from the game's singletons each frame or when a screen is built.
