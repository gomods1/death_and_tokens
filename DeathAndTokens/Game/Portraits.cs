using System.Collections.Generic;
using System.IO;
using System.Reflection;
using DeathAndTokens.Core;

namespace DeathAndTokens.Game
{
    /// <summary>The photos on the profiles, described by a few facts each (Data/portraits.txt), worded by Lang keys "pt_*".</summary>
    internal static class Portraits
    {
        private static Dictionary<string, string[]> _all;

        private static void Load()
        {
            _all = new Dictionary<string, string[]>();
            var asm = Assembly.GetExecutingAssembly();
            foreach (var res in asm.GetManifestResourceNames())
            {
                if (!res.EndsWith("portraits.dat")) continue;
                using (var r = new StreamReader(asm.GetManifestResourceStream(res)))
                {
                    string l;
                    while ((l = r.ReadLine()) != null)
                    {
                        if (l.Length == 0 || l[0] == '#') continue;
                        var p = l.Split(' ');
                        var facts = new string[p.Length - 1];
                        System.Array.Copy(p, 1, facts, 0, facts.Length);
                        _all[p[0].Normalize()] = facts;
                    }
                }
            }
            Log.Info("Portraits described: " + _all.Count);
        }

        public static string Describe(UnityEngine.UI.Image photo)
        {
            if (photo == null || photo.sprite == null || !ModConfig.Cinematic) return null;
            if (_all == null) Load();
            string name = photo.sprite.name.Replace("(Clone)", "").Trim().Normalize();
            if (!_all.TryGetValue(name, out var facts)) { Log.Debug("No description for portrait " + name); return null; }
            var words = new List<string>();
            foreach (var f in facts) words.Add(Loc.T("pt_" + f));
            return string.Join(", ", words.ToArray());
        }
    }
}
