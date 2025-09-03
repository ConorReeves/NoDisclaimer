using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(NoDisclaimer.NoDisclaimer), "NoDisclaimer", "1.0.0", "CREEVES")]
[assembly: MelonGame("TVGS", "Schedule I")]

namespace NoDisclaimer
{
    public class NoDisclaimer : MelonMod
    {

        private bool _ran = false;

        public override void OnInitializeMelon()
        {
            Debug.Log("Polymer: NoDisclaimer Loaded!");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (sceneName != "Menu" || _ran) return;

            if (GameObject.Find("DisclaimerCanvas") != null && !_ran)
            {
                _ran = true;
                MelonLogger.Msg("Disclaimer Found.");
                Object.Destroy(GameObject.Find("DisclaimerCanvas"));
                MelonLogger.Msg("Skipped to Main Menu.");
            }
            else
            {
                Debug.Log("No Disclaimer Detected. It may have already been removed.");
            }
        }
    }
}
