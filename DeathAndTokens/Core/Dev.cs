#if DEV
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Articy.Project_Of_Death.GlobalVariables;
using DeathAndTokens.Nav;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeathAndTokens.Core
{
    /// <summary>
    /// Development builds only: tools/dev.py writes dev-cmd.txt, the mod runs its lines in order (one per frame) and writes
    /// dev-done.txt with the first line's id when the last one has finished. Works without window focus. Commands:
    /// key ctrl+up | wait MS | screen ID [SECONDS] (until that mod screen is active) | dump NAME [all] | state | scene ESCENE | unity SCENE (wait for a Unity scene) | shot NAME | focus ITEM-ID-PREFIX | comic PANEL DX |
    /// call METHOD (InputManager.Debug...) | skiptalk | type TEXT | var SET.NAME VALUE | stage DIRECTIONS | speed N | day N | sprites
    /// </summary>
    internal static class Dev
    {
        private static readonly Queue<string> Queue = new Queue<string>();
        private static string _id;
        private static float _until;
        private static string _screen, _unity;

        private static string At(string f) => Path.Combine(Plugin.Dir, f);

        public static void Tick()
        {
            Application.runInBackground = true;
            SkipLogo();
            Keys.Injected.Clear();
            if (_id == null) Load();
            if (_id == null) return;
            if (_screen != null)
            {
                if (ScreenRouter.Active?.Id == _screen) { _screen = null; _until = 0f; }
                else if (Time.unscaledTime < _until) return;
                else { Log.Speech("dev", "TIMEOUT waiting for screen " + _screen + ", now " + (ScreenRouter.Active?.Id ?? "none")); _screen = null; Queue.Clear(); }
            }
            if (_unity != null)
            {
                if (SceneManager.GetActiveScene().name == _unity) { _unity = null; _until = 0f; }
                else if (Time.unscaledTime < _until) return;
                else { Log.Speech("dev", "TIMEOUT waiting for scene " + _unity); _unity = null; Queue.Clear(); }
            }
            if (Time.unscaledTime < _until) return;
            if (Queue.Count == 0) { File.WriteAllText(At("dev-done.txt"), _id); _id = null; return; }
            string line = Queue.Dequeue();
            try { Run(line); }
            catch (Exception ex) { Log.Speech("dev", "FAILED " + line + ": " + (ex.InnerException ?? ex).Message); Log.Error("dev " + line + ": " + ex); }
        }

        private static void Load()
        {
            string p = At("dev-cmd.txt");
            if (!File.Exists(p)) return;
            string[] lines;
            try { lines = File.ReadAllLines(p); File.Delete(p); } catch (IOException) { return; }
            if (lines.Length == 0) return;
            _id = lines[0];
            for (int i = 1; i < lines.Length; i++) if (lines[i].Trim().Length > 0) Queue.Enqueue(lines[i].Trim());
        }

        private static void Run(string line)
        {
            string[] a = line.Split(' ');
            switch (a[0])
            {
                case "key":
                    foreach (var n in a[1].Split('+')) Keys.Injected.Add(Code(n));
                    Log.Speech("key", a[1]);
                    _until = Time.unscaledTime + 0.06f;
                    break;
                case "wait": _until = Time.unscaledTime + float.Parse(a[1]) / 1000f; break;
                case "screen": _screen = a[1]; _until = Time.unscaledTime + (a.Length > 2 ? float.Parse(a[2]) : 15f); break;
                case "dump": DevDump.Inactive = a.Length > 2; File.WriteAllText(At("dump_" + a[1] + ".txt"), DevDump.Build(), Encoding.UTF8); break;
                case "sprites": DevDump.ExportSprites(); break;
                case "speed": Time.timeScale = float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture); break;
                case "scene": ElevatorManager.instance.SwitchScene((EScene)Enum.Parse(typeof(EScene), a[1])); break;
                case "skiptalk":
                    // Ends the running conversation as soon as it can be ended.
                    if (DialogueManager.instance.IsDialogueActive() && !DialogueScreen.instance.IsDialogueStarting()) DialogueManager.instance.EndDialogueInstantly();
                    else if (DialogueScreen.instance.gameObject.activeInHierarchy) { var rest = Queue.ToArray(); Queue.Clear(); Queue.Enqueue(line); foreach (var r in rest) Queue.Enqueue(r); _until = Time.unscaledTime + 0.1f; }
                    break;
                case "type":
                {
                    // Characters through the text field's own event handling, as IMGUI hands them over ("<" is Backspace).
                    var f = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject?.GetComponent<TMPro.TMP_InputField>();
                    if (f == null || !f.isFocused) { Log.Speech("dev", "no text field is being typed in"); break; }
                    char c = a[1][0];
                    f.ProcessEvent(c == '<' ? new Event { type = EventType.KeyDown, keyCode = KeyCode.Backspace } : new Event { type = EventType.KeyDown, character = c });
                    f.ForceLabelUpdate();
                    if (a[1].Length > 1) { var rest = Queue.ToArray(); Queue.Clear(); Queue.Enqueue("type " + a[1].Substring(1)); foreach (var r in rest) Queue.Enqueue(r); }
                    _until = Time.unscaledTime + 0.08f;
                    break;
                }
                case "var":
                {
                    // var bar.janitor_off_switch true: one of the story's variables.
                    var p = a[1].Split('.');
                    object set = typeof(ArticyGlobalVariables).GetProperty(p[0]).GetValue(ArticyGlobalVariables.Default, null);
                    var v = set.GetType().GetProperty(p[1]);
                    v.SetValue(set, Convert.ChangeType(a[2], v.PropertyType), null);
                    Log.Speech("dev", a[1] + " = " + v.GetValue(set, null));
                    break;
                }
                case "lang": OptionsManager.instance.SetLanguage((ESupportedLanguageCode)Enum.Parse(typeof(ESupportedLanguageCode), a[1])); break;
                case "conscience":
                {
                    // One of the conscience's talks at the mirror, by number, whatever its condition.
                    var talks = Mirror.instance.DialogueList;
                    int n = int.Parse(a[1]);
                    if (n >= talks.Count) { Log.Speech("dev", "there are " + talks.Count + " talks"); break; }
                    Log.Speech("dev", "talk " + n + " " + talks[n].TechnicalName);
                    SpeechBubbleManager.instance.StartBubbleCascadeFromDialogue(talks[n]);
                    break;
                }
                case "stage": DialogueManager.instance.ProcessStageDirections(line.Substring(6)); break;
                case "ending":
                    // The ending comic for the story variables as they are now; may be repeated.
                    SaveManager.instance.GetCurrentCarryoverPlayerState().SetGameFinished(true);
                    ElevatorManager.instance.SwitchScene(EScene.Comic);
                    break;
                case "lines":
                {
                    // Every dialogue line of one speaker entity (a field of DialogueManager), with its stage directions.
                    var who = typeof(DialogueManager).GetField(a[1]).GetValue(DialogueManager.instance);
                    var sb = new StringBuilder();
                    foreach (var d in Articy.Unity.ArticyDatabase.GetAllOfType<Articy.Project_Of_Death.DialogueFragment>())
                        if (ReferenceEquals(d.Speaker, who)) sb.Append(d.StageDirections).Append('\t').Append((d.Text ?? "").Replace("\n", " ")).Append('\n');
                    File.WriteAllText(At("dump_lines_" + a[1] + ".txt"), sb.ToString(), Encoding.UTF8);
                    break;
                }
                case "bank": SaveManager.instance.GetCurrentCarryoverPlayerState().AmountOfMoneyBankedTotal = SaveManager.instance.GetCurrentCarryoverPlayerState().AmountOfMoneyBanked = int.Parse(a[1]); break;
                case "special":
                {
                    // One of GameManager's special profiles (FatePaperworkProfile, GrimReaperPaperworkProfile) or red (a story profile) on the desk.
                    var gm = GameManager.instance;
                    var prof = a[1] == "red" ? ProfileManager.instance.SubplotProfiles[0] : (Articy.Project_Of_Death.template_profile)typeof(GameManager).GetField(a[1]).GetValue(gm);
                    var paper = UnityEngine.Object.Instantiate(PaperworkManager.instance.PaperworkTemplate);
                    var spot = GrimDesk.instance.PaperWorkSpawnMarker.transform;
                    paper.InitFromProfile(prof, spot.position, spot.rotation, false, PaperworkManager.instance.PaperworkList.Count, false);
                    PaperworkManager.instance.PaperworkList.Add(paper);
                    break;
                }
                case "pause": IntroController.instance.Toggle(); break;
                case "votes": VoteCounter.instance.gameObject.SetActive(true); if (a.Length > 1) VoteCounter.instance.RegisterVote(a[1], a[2] == "die"); break;
                case "day":
                {
                    // As the game's own debug start does: count the days up, then begin that day.
                    var ps = SaveManager.instance.GetCurrentPlayerState();
                    PaperworkManager.instance.NotifyEndDay();
                    PaperworkManager.instance.CleanUpPaperwork();
                    while (ps.GetCurrentDayNumberNotIndexThisHasOneAddedToIt() < int.Parse(a[1])) ps.IncrementDayIndex();
                    DesktopManager.instance.StartDay();
                    break;
                }
                case "call": typeof(InputManager).GetMethod(a[1]).Invoke(InputManager.instance, null); break;
                case "focus": if (!ScreenRouter.Active.Nav.FocusPrefix(a[1])) Log.Speech("dev", "nothing to focus: " + a[1]); break;
                case "shot": ScreenCapture.CaptureScreenshot(At("shot_" + a[1] + ".png")); break;
                case "unity": _unity = a[1]; _until = Time.unscaledTime + 30f; break;
                case "comic": Comic(int.Parse(a[1]), float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture)); break;
                case "state": Log.Speech("dev", State()); break;
                default: throw new ArgumentException("unknown command");
            }
        }

        private static string State()
        {
            var p = SaveManager.instance.GetCurrentPlayerState();
            return "unity scene " + SceneManager.GetActiveScene().name + ", game scene " + ElevatorManager.instance.GetCurrentScene()
                + ", mod screen " + (ScreenRouter.Active?.Id ?? "none") + ", day " + p.GetCurrentDayNumberNotIndexThisHasOneAddedToIt()
                + ", fax sent " + p.IsFaxSent() + ", day done " + p.IsDayDone() + ", money " + ArticyGlobalVariables.Default.inventory.money
                + ", language " + Loc.LangCode + ", time scale " + Time.timeScale;
        }

        /// <summary>Puts the comic camera on the n-th panel of the page (0-based), offset sideways in world units.</summary>
        private static void Comic(int n, float dx)
        {
            var cm = ComicManager.instance;
            int i = 0;
            var lines = cm.GetCurrentComicPage().PanelLineList;
            for (int l = 0; l < lines.Count; l++)
                foreach (var p in lines[l].PanelList)
                    if (i++ == n)
                    {
                        cm.bIsSwitchingLine = false; cm.ScrollVelocity = 0f;
                        cm.SetCurrentPanelLine(l, EPanelDirection.MAX);
                        cm.SetCameraPosition(p.transform.position + new Vector3(dx, 0f));
                        Log.Speech("dev", "comic panel " + n + " line " + l + " object " + p.name + " width " + (p.Mask != null ? p.Mask.bounds.size.x : 0f));
                        return;
                    }
            Log.Speech("dev", "no comic panel " + n + ", there are " + i);
        }

        private static KeyCode Code(string n)
        {
            switch (n)
            {
                case "ctrl": return KeyCode.LeftControl;
                case "shift": return KeyCode.LeftShift;
                case "up": return KeyCode.UpArrow;
                case "down": return KeyCode.DownArrow;
                case "left": return KeyCode.LeftArrow;
                case "right": return KeyCode.RightArrow;
                case "enter": return KeyCode.Return;
                case "esc": return KeyCode.Escape;
                default: return (KeyCode)Enum.Parse(typeof(KeyCode), n, true);
            }
        }

        /// <summary>The start-up logo cannot be skipped in the game; tests do not wait for it.</summary>
        private static void SkipLogo()
        {
            var c = IntroController.instance;
            if (c == null || !c.gameObject.activeInHierarchy || !c.LogoPlayer.isPlaying) return;
            c.LogoPlayer.Stop();
            c.LogoPlayer_loopPointReached(c.LogoPlayer);
        }
    }
}
#endif
