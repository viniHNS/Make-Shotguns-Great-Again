using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

namespace makeshotgunsgreatagain.Patches
{
    internal static class AA12Sounds
    {
        private const string BundleFolder = "makeshotgunsgreatagain";
        private const string BundleFile = "aa12_sounds.bundle";
        private const string VanillaBody = "aa12_main";
        private const string VanillaTail = "aa12_tail";
        private const string VanillaSilenced = "aa12_main_silenced";
        private const string NewBody = "msga_aa12_main";
        private const string NewSilenced = "msga_aa12_main_silenced";
        private const string NewTailSilenced = "msga_aa12_tail_silenced";

        private static SoundBank _body, _silenced, _tailSilenced;
        private static bool _gaveUp;

        internal static void Apply(WeaponSoundPlayer wsp)
        {
            try
            {
                if (wsp == null) return;
                bool body = wsp.Body != null && wsp.Body.name == VanillaBody && wsp.Tail != null && wsp.Tail.name == VanillaTail;
                bool silenced = wsp.BodySilenced != null && wsp.BodySilenced.name == VanillaSilenced;
                if (!body && !silenced) return;                         // not an AA-12, or already swapped
                if (!TryLoad()) return;

                if (body) wsp.Body = _body;
                if (silenced)
                {
                    wsp.BodySilenced = _silenced;
                    wsp.TailSilenced = _tailSilenced;
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[AA12Sound] {ex}");
            }
        }

        /// Loaded on the first AA-12 that reaches Init: its container is loaded by then, and so is its dependency
        /// audio/blendoptions/assets.bundle, which the banks reference (BlendOptions).
        private static bool TryLoad()
        {
            if (_body != null && _silenced != null && _tailSilenced != null) return true;
            if (_gaveUp) return false;
            _gaveUp = true;                                              // one attempt, one warning

            string dir = Path.GetDirectoryName(typeof(Plugin).Assembly.Location) ?? "";
            string path = Path.Combine(dir, BundleFolder, BundleFile);
            if (!File.Exists(path))
            {
                Plugin.LogSource.LogWarning($"[AA12Sound] {path} not found; AA-12 keeps the vanilla sounds.");
                return false;
            }
            AssetBundle bundle = AssetBundle.LoadFromFile(path);
            if (bundle == null)
            {
                Plugin.LogSource.LogWarning($"[AA12Sound] could not load {path}; AA-12 keeps the vanilla sounds.");
                return false;
            }
            SoundBank[] banks = bundle.LoadAllAssets<SoundBank>();
            _body = banks.FirstOrDefault(b => b.name == NewBody);
            _silenced = banks.FirstOrDefault(b => b.name == NewSilenced);
            _tailSilenced = banks.FirstOrDefault(b => b.name == NewTailSilenced);
            if (_body == null || _silenced == null || _tailSilenced == null)
            {
                Plugin.LogSource.LogWarning($"[AA12Sound] {BundleFile} has {banks.Length} banks, expected {NewBody}, {NewSilenced}, {NewTailSilenced}; vanilla kept.");
                _body = _silenced = _tailSilenced = null;
                return false;
            }
            foreach (SoundBank b in new[] { _body, _silenced, _tailSilenced })
            {
                b.hideFlags |= HideFlags.DontUnloadUnusedAsset;
                foreach (AudioClip clip in Clips(b))
                {
                    clip.hideFlags |= HideFlags.DontUnloadUnusedAsset;
                    clip.LoadAudioData();                                // clips have no preload (as in the game): avoids a late first shot
                }
            }
            if (_body.BlendOptions == null)
                Plugin.LogSource.LogWarning("[AA12Sound] BlendOptions not resolved: only the close clips will play.");
            _gaveUp = false;
            Plugin.LogSource.LogInfo($"[AA12Sound] loaded {NewBody} ({_body.ClipLength:0.####} s loop), {NewSilenced} ({_silenced.ClipLength:0.####} s), {NewTailSilenced}.");
            return true;
        }

        // Environments[env][distance][i]: EnvironmentVariety / DistanceVarity indexers and Length
        private static IEnumerable<AudioClip> Clips(SoundBank bank)
        {
            if (bank.Environments == null) yield break;
            foreach (EnvironmentVariety env in bank.Environments)
            {
                if (env == null) continue;
                for (int d = 0; d < env.Length; d++)
                {
                    DistanceVarity v = env[d];
                    if (v == null) continue;
                    for (int i = 0; i < v.Length; i++)
                        if (v[i] != null) yield return v[i];
                }
            }
        }
    }

    internal class AA12SoundInitPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WeaponSoundPlayer), nameof(WeaponSoundPlayer.Init), new[] { typeof(BifacialTransform) });
        }

        [PatchPrefix]
        private static void Prefix(WeaponSoundPlayer __instance) => AA12Sounds.Apply(__instance);
    }


    internal class AA12SoundSilencedSetterPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertySetter(typeof(WeaponSoundPlayer), nameof(WeaponSoundPlayer.IsSilenced));
        }

        [PatchPrefix]
        private static void Prefix(WeaponSoundPlayer __instance) => AA12Sounds.Apply(__instance);
    }
}
