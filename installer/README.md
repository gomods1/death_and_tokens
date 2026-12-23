# Installer

`DeathAndTaxesAccessibilityInstaller.exe` is attached to every GitHub release. It finds the game through Steam (with a Browse fallback),
downloads the latest release zip of this repository, extracts it into the game folder, checks that every file landed, records the installed
version, and uninstalls cleanly. It works with a screen reader, and `--cli` gives a terminal flow.

It is built from the shared installer codebase of the accessibility mods (one `Game` entry per game in `src/games.rs`, entry point
`src/bin/deathandtaxes.rs`). It reads the release list at run time, so it only needs rebuilding when the zip's layout or the uninstall list changes.

## Making a release

1. Set the version in `DeathAndTokens/DeathAndTokens.csproj` and `DeathAndTokens/Plugin.cs`, and commit.
2. `python tools/check_lang.py` must pass: a release ships the mod's texts in all eight languages of the game.
3. `.\package.ps1` writes `dist\DeathAndTokens-vX.Y.Z.zip`, laid out as the game folder: BepInEx 5.4.23.5 x64, the plugin, `prism.dll` with its
   licences, the README.
4. `git tag vX.Y.Z`, `git push origin main vX.Y.Z`, then `gh release create` with the zip and the installer.

The plugin is built against the game's own DLLs, which may not be redistributed, so releases are built locally rather than in CI. The installer
takes the first `.zip` of a release: attach exactly one.
