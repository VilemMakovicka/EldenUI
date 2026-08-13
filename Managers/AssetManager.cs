using EldenUI.Attributes;
using System.IO;
using System.Reflection;
using UnityEngine;
using TMPro;
using EldenUI.Bridges;


namespace EldenUI.Managers {
    public class AssetManager {
        public static class Assets {
            public static AssetEntry<TMP_FontAsset> CrimsonTextFont;
            public static AssetEntry<Sprite> BarForeground;
            public static AssetEntry<Sprite> BarOverlayRight;
            public static AssetEntry<Sprite> BarOverlayLeft;
            public static AssetEntry<Sprite> GuardianPowerBackground;
            public static AssetEntry<Sprite> GuardianPowerOverlay;
            public static AssetEntry<Sprite> Logo;

            public static AssetEntry<Sprite> Guardian_Eikthyr;
            public static AssetEntry<Sprite> Guardian_Elder;
            public static AssetEntry<Sprite> Guardian_Bonemass;
            public static AssetEntry<Sprite> Guardian_Moder;
            public static AssetEntry<Sprite> Guardian_Yagluth;
            public static AssetEntry<Sprite> Guardian_Queen;
            public static AssetEntry<Sprite> Guardian_Fader;

            public static AssetEntry<Sprite> Missing;
        }

        [OnAwake]
        public static void LoadAssets() {
            string resourceName = "EldenUI.AssetBundles.eldenui";
            Assembly assembly = Assembly.GetExecutingAssembly();

            using (Stream stream = assembly.GetManifestResourceStream(resourceName)) {
                AssetBundle bundle = AssetBundle.LoadFromStream(stream);

                TMP_FontAsset font = bundle.LoadAsset<TMP_FontAsset>("assets/crimson_text_regular.asset");
                Material fontMaterial = bundle.LoadAsset<Material>("assets/crimson_text_regular_material.mat");
                if (font != null && fontMaterial != null) {
                    Shader tmproShader = Shader.Find("TextMeshPro/Mobile/Distance Field");
                    if (tmproShader == null) {
                        tmproShader = Shader.Find("TextMeshPro/Distance Field");
                    }

                    fontMaterial.shader = tmproShader;
                    fontMaterial.mainTexture = font.atlasTexture;

                    font.material = fontMaterial;
                    font.materialHashCode = TMP_TextUtilities.GetSimpleHashCode(fontMaterial.name);
                }

                Assets.CrimsonTextFont = new AssetEntry<TMP_FontAsset>(font);
                Assets.BarForeground = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/barforeground.png"));
                Assets.BarOverlayRight = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/barforegroundrightedge.png"));
                Assets.BarOverlayLeft = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/baroverlayleftedge.png"));
                Assets.GuardianPowerBackground = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/Rectangle1Background.png"));
                Assets.GuardianPowerOverlay = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/Rectangle1Overlay.png"));
                Assets.Logo = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/Logo.png"));

                Assets.Guardian_Eikthyr  = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/guardians/Eikthyr.png"));
                Assets.Guardian_Elder    = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/guardians/Elder.png"));
                Assets.Guardian_Bonemass = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/guardians/Bonemass.png"));
                Assets.Guardian_Moder    = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/guardians/Moder.png"));
                Assets.Guardian_Yagluth  = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/guardians/Yagluth.png"));
                Assets.Guardian_Queen    = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/guardians/Queen.png"));
                Assets.Guardian_Fader    = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/guardians/Fader.png"));

                Assets.Missing = new AssetEntry<Sprite>(bundle.LoadAsset<Sprite>("assets/missing.png"));
            }
        }

        public static Sprite GetCurrentGuardianIcon() {
            switch (PlayerBridge.GetGuardianType()) {
                case GuardianType.Eikthyr:
                    return Assets.Guardian_Eikthyr.Value;
                case GuardianType.Elder:
                    return Assets.Guardian_Elder.Value;
                case GuardianType.Bonemass:
                    return Assets.Guardian_Bonemass.Value;
                case GuardianType.Moder:
                    return Assets.Guardian_Moder.Value;
                case GuardianType.Yagluth:
                    return Assets.Guardian_Yagluth.Value;
                case GuardianType.Queen:
                    return Assets.Guardian_Queen.Value;
                case GuardianType.Fader:
                    return Assets.Guardian_Fader.Value;
                default:
                    LogManager.LogError("Failed to find an icon for this guardian!");
                    return Assets.Guardian_Eikthyr.Value;
            }
        }
    }
}
