using UnityEditor;
using UnityEngine;

namespace ParcelRush.Editor
{
    public static class ParcelRushProjectSetup
    {
        public static void Apply()
        {
            PlayerSettings.productName = "Parcel Rush";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToPortrait = true;

            AssetDatabase.SaveAssets();
            Debug.Log("Parcel Rush project settings applied: product name and portrait orientation.");
        }
    }
}
