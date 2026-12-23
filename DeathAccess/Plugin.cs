using System;
using System.IO;
using BepInEx;
using HarmonyLib;
using DeathAccess.Core;
using DeathAccess.Speech;
using UnityEngine;

namespace DeathAccess
{
    [BepInPlugin(Guid, "Death and Access", Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "gomsen.deathandtaxes.access";
        public const string Version = "0.1.0";

        internal static Plugin Instance;
        internal static string Dir;
        internal static Harmony Harmony;

        private void Awake()
        {
            Instance = this;
            Dir = Path.GetDirectoryName(Info.Location);
            ModConfig.Init(Config);
            Log.Init(Logger, Dir);
            Log.Info("Death and Access " + Version + " starting.");
            BuildCheck.Run();
            Loc.Init();
            Buffers.Init();
            Say.Init(Dir);
            Harmony = new Harmony(Guid);
            Patches.PatchRegistry.ApplyAll(Harmony);

            var go = new GameObject("DeathAccess");
            DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<Controller>();
        }
    }

    /// <summary>Checks the game assembly against the build this mod was verified on, and says so if it differs.</summary>
    internal static class BuildCheck
    {
        // Assembly-CSharp.dll of the Steam build installed on 2026-12-23 (Unity 2019.4.41f1), SHA-256 82900098CFDC2C90...
        private const long KnownSize = 846336;
        public static bool Known = true;

        public static void Run()
        {
            try
            {
                long size = new FileInfo(typeof(GameManager).Assembly.Location).Length;
                Known = size == KnownSize && !ModConfig.DevUnknownBuild;
                Log.Info("Assembly-CSharp.dll size " + size + (Known ? " (verified build)" : " (UNVERIFIED build; hooks may fail)"));
            }
            catch (Exception ex) { Log.Warn("Build check failed: " + ex.Message); }
        }
    }
}
