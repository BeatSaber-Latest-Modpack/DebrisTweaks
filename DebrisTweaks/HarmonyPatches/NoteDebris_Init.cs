using BeatSaberMarkupLanguage;
using HarmonyLib;
using UnityEngine;

namespace DebrisTweaks.HarmonyPatches
{
    [HarmonyPatch(typeof(NoteDebris), "Init")]
    internal class NoteDebris_Init
    {
        internal static void Prefix(NoteDebris __instance, ref ColorType colorType, ref Vector3 noteScale, ref Vector3 force, ref float lifeTime)
        {
            var config = Settings.instance;
            lifeTime = config.OverrideLifespan ? config.DebrisLifespan : lifeTime;
            colorType = config.MonochromeColors ? ColorType.None : colorType;
            force *= config.Velocity;
            noteScale *= config.Scale;
        }
        internal static void Postfix(NoteDebris __instance)
        {
            var config = Settings.instance;
            Rigidbody rbody = __instance.GetComponentInChildren<Rigidbody>();
            if (rbody == null) return;
            rbody.useGravity = config.EnableGravity;
            rbody.freezeRotation = config.FreezeRotations;
            rbody.linearDamping = config.Drag;
        }
    }

}