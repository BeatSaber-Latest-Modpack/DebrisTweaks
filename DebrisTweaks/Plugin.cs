using BeatSaberMarkupLanguage.Util;
using HarmonyLib;
using IPA;
using IPALogger = IPA.Logging.Logger;

namespace DebrisTweaks
{
    [Plugin(RuntimeOptions.DynamicInit)]
    public class Plugin
    {
        public const string assemblyName = "DebrisTweaks";
        static Harmony harmPatcher;

        [Init]
        public Plugin(IPALogger logger)
        {
            Logger.log = logger;
        }

        [OnEnable]
        public void Enable()
        {
            _ = Settings.instance;
            MainMenuAwaiter.MainMenuInitializing += UISingleton.RegMenuButton;
            ApplyPatches();
        }

        public static void ApplyPatches() 
        {
            if (Settings.instance.EnableTweaks && harmPatcher == null)
            {
                harmPatcher = new Harmony(assemblyName);
                harmPatcher.PatchAll(typeof(Plugin).Assembly);
            }
        }

        public static void RemovePatches()
        {
            harmPatcher?.UnpatchSelf();
            harmPatcher = null;
        }

        [OnDisable]
        public void Disable()
        {
            MainMenuAwaiter.MainMenuInitializing -= UISingleton.RegMenuButton;
            UISingleton.RemoveMenuButton();
            RemovePatches();
        }

    }
}