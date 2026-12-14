using System;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;

namespace DebrisTweaks
{
    public static class UISingleton
    {
        public static MenuButton dtButton = new MenuButton("Debris Tweaks", "Modify note debris settings!", OpenBGMenu);
        public static DTFlowCoordinator flowCoordinator;

        private static void OpenBGMenu()
        {
            if (flowCoordinator == null)
            {
                flowCoordinator = BeatSaberUI.CreateFlowCoordinator<DTFlowCoordinator>();
            }
            BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(flowCoordinator, null, HMUI.ViewController.AnimationDirection.Horizontal, false, false);
        }
        public static void RegMenuButton()
        {
            MenuButtons.Instance.RegisterButton(dtButton);
        }
        public static void RemoveMenuButton()
        {
            try
            {
                MenuButtons.Instance.UnregisterButton(dtButton);
            }
            catch (InvalidOperationException)
            {
                // Main menu not initialized yet; nothing to remove.
            }
        }
    }
}
