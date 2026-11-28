using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

namespace makeshotgunsgreatagain.Patches
{
    /// <summary>
    /// Any full-auto weapon built on the TTI Dracarys GEN-12 container shares the same WeaponSoundPlayer prefab
    /// (and its pooled instances) as the semi-auto GEN-12. When a weapon using this container supports full-auto
    /// fire, swap in the 600 rpm firing banks; when the same pooled instance is reused for a semi-only GEN-12,
    /// restore the container's original banks.
    /// </summary>
    internal static class Gen12FaSounds
    {
        private const string Gen12ContainerFile = "weapon_tti_dracarys_gen12_12g_container.bundle";
        private const string BundleFolder = "makeshotgunsgreatagain";
        private const string BundleFile = "gen12fa_sounds.bundle";
        private const string NewBody = "msga_gen12fa_main";
        private const string NewTail = "msga_gen12fa_tail";
        private const string NewBodySilenced = "msga_gen12fa_main_silenced";
        private const string NewTailSilenced = "msga_gen12fa_tail_silenced";

        private static readonly AccessTools.FieldRef<BaseSoundPlayer, BaseSoundPlayer.IObserverToPlayerBridge> Bridge =
            AccessTools.FieldRefAccess<BaseSoundPlayer, BaseSoundPlayer.IObserverToPlayerBridge>("playersBridge");

        private sealed class ContainerBanks
        {
            public SoundBank Body, Tail, BodySilenced, TailSilenced;
        }

        private static readonly ConditionalWeakTable<WeaponSoundPlayer, ContainerBanks> Saved = new ConditionalWeakTable<WeaponSoundPlayer, ContainerBanks>();
        private static SoundBank _body, _tail, _bodySilenced, _tailSilenced;
        private static bool _gaveUp;

        private static bool IsFullAutoGen12(WeaponSoundPlayer wsp)
        {
            WeaponTemplate tpl = Bridge(wsp)?.Weapon?.WeaponTemplate;
            if (tpl == null) return false;
            string prefabPath = tpl.Prefab?.path;
            if (string.IsNullOrEmpty(prefabPath) ||
                !prefabPath.EndsWith(Gen12ContainerFile, StringComparison.OrdinalIgnoreCase))
                return false;
            Weapon.EFireMode[] modes = tpl.weapFireType;
            return modes != null && Array.IndexOf(modes, Weapon.EFireMode.fullauto) >= 0;
        }

        internal static void Apply(WeaponSoundPlayer wsp)
        {
            try
            {
                if (wsp == null) return;
                if (IsFullAutoGen12(wsp))
                {
                    if (wsp.Body != null && wsp.Body == _body) return;           // already swapped (IsSilenced after Init)
                    if (!TryLoad()) return;
                    Saved.Remove(wsp);
                    Saved.Add(wsp, new ContainerBanks { Body = wsp.Body, Tail = wsp.Tail, BodySilenced = wsp.BodySilenced, TailSilenced = wsp.TailSilenced });
                    wsp.Body = _body;
                    wsp.Tail = _tail;
                    wsp.BodySilenced = _bodySilenced;
                    wsp.TailSilenced = _tailSilenced;
                }
                else if (Saved.TryGetValue(wsp, out ContainerBanks banks))
                {
                    wsp.Body = banks.Body;                                         // pooled instance reused by the semi
                    wsp.Tail = banks.Tail;
                    wsp.BodySilenced = banks.BodySilenced;
                    wsp.TailSilenced = banks.TailSilenced;
                    Saved.Remove(wsp);
                }
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"[Gen12FaSound] {ex}");
            }
        }

        /// Loaded on the first GEN-12 FA that reaches Init: by then its container is loaded, and so is the container's
        /// dependency audio/blendoptions/assets.bundle, which the banks reference (BlendOptions).
        private static bool TryLoad()
        {
            if (_body != null && _tail != null && _bodySilenced != null && _tailSilenced != null) return true;
            if (_gaveUp) return false;
            _gaveUp = true;                                                      // one attempt, one warning

            string dir = Path.GetDirectoryName(typeof(Plugin).Assembly.Location) ?? "";
            string path = Path.Combine(dir, BundleFolder, BundleFile);
            if (!File.Exists(path))
            {
                Plugin.LogSource.LogWarning($"[Gen12FaSound] {path} not found; the GEN-12 FA keeps the GEN-12 sounds.");
                return false;
            }
            AssetBundle bundle = AssetBundle.LoadFromFile(path);
            if (bundle == null)
            {
                Plugin.LogSource.LogWarning($"[Gen12FaSound] could not load {path}; the GEN-12 FA keeps the GEN-12 sounds.");
                return false;
            }
            SoundBank[] banks = bundle.LoadAllAssets<SoundBank>();
            _body = banks.FirstOrDefault(b => b.name == NewBody);
            _tail = banks.FirstOrDefault(b => b.name == NewTail);
            _bodySilenced = banks.FirstOrDefault(b => b.name == NewBodySilenced);
            _tailSilenced = banks.FirstOrDefault(b => b.name == NewTailSilenced);
            if (_body == null || _tail == null || _bodySilenced == null || _tailSilenced == null)
            {
                Plugin.LogSource.LogWarning($"[Gen12FaSound] {BundleFile} has {banks.Length} banks, expected {NewBody}, {NewTail}, {NewBodySilenced}, {NewTailSilenced}; GEN-12 sounds kept.");
                _body = _tail = _bodySilenced = _tailSilenced = null;
                return false;
            }
            foreach (SoundBank b in new[] { _body, _tail, _bodySilenced, _tailSilenced })
            {
                b.hideFlags |= HideFlags.DontUnloadUnusedAsset;
                foreach (AudioClip clip in Clips(b))
                {
                    clip.hideFlags |= HideFlags.DontUnloadUnusedAsset;
                    clip.LoadAudioData();                                        // clips have no preload (as in the game): avoids a late first shot
                }
            }
            if (_body.BlendOptions == null)
                Plugin.LogSource.LogWarning("[Gen12FaSound] BlendOptions not resolved: only the close clips will play.");
            _gaveUp = false;
            Plugin.LogSource.LogInfo($"[Gen12FaSound] loaded {NewBody} ({_body.ClipLength:0.####} s loop, {960f / _body.ClipLength:0.#} rpm), {NewTail}, {NewBodySilenced}, {NewTailSilenced}.");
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

    internal class Gen12FaSoundInitPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WeaponSoundPlayer), nameof(WeaponSoundPlayer.Init), new[] { typeof(BifacialTransform) });
        }

        [PatchPrefix]
        private static void Prefix(WeaponSoundPlayer __instance) => Gen12FaSounds.Apply(__instance);
    }

    internal class Gen12FaSoundSilencedSetterPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertySetter(typeof(WeaponSoundPlayer), nameof(WeaponSoundPlayer.IsSilenced));
        }

        [PatchPrefix]
        private static void Prefix(WeaponSoundPlayer __instance) => Gen12FaSounds.Apply(__instance);
    }
}
