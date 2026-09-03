using EldenUI.Attributes;
using System.IO;
using System.Reflection;
using UnityEngine;
using TMPro;
using EldenUI.Bridges;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace EldenUI.Managers {
    public class AssetManager {
        public static class Assets {
            /*public static AssetEntry<TMP_FontAsset> CrimsonTextFont;
            public static AssetEntry<TMP_FontAsset> CrimsonTextBoldFont;
            public static AssetEntry<TMP_FontAsset> JetBrainsMonoFont;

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

            public static AssetEntry<Sprite> GS_Background;
            public static AssetEntry<Sprite> HS_Background;
            public static AssetEntry<Sprite> HS_Bag;

            public static AssetEntry<Sprite> SB_KG_Square;
            public static AssetEntry<Sprite> SB_KG_X;
            public static AssetEntry<Sprite> SB_KG_Circle;
            public static AssetEntry<Sprite> SB_KG_Triangle;*/

            public static Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
            public static Dictionary<string, TMP_FontAsset> Fonts = new Dictionary<string, TMP_FontAsset>();

            public static string toString() {
                StringBuilder stringBuilder = new StringBuilder();

                foreach(var sprite in Sprites.Values) {
                    stringBuilder.AppendLine(sprite.name);
                }

                foreach(var font in Fonts.Values) {
                    stringBuilder.AppendLine(font.name);
                }

                return stringBuilder.ToString();
            }
        }

        /// <summary>
        /// Tries getting a font from the plugin's loaded assets. If the font isn't found, returns a fallback font.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static TMP_FontAsset GetFont(string name) {
            Assets.Fonts.TryGetValue(name, out var font);
            return font ?? Assets.Fonts["fallback"];
        }

        public static Dictionary<string, TMP_FontAsset> GetAllFonts() {
            return Assets.Fonts;
        }

        /// <summary>
        /// Tries getting a sprite from the plugin's loaded assets. If the font isn't found, returns a fallback sprite.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static Sprite GetSprite(string name) {
            Assets.Sprites.TryGetValue(name, out var sprite); 
            return sprite ?? Assets.Sprites["fallback"];
        }

        public static Dictionary<string, Sprite> GetAllSprites() {
            return Assets.Sprites;
        }

        [OnAwake]
        public static void LoadAssets() {
            Assembly assembly = Assembly.GetExecutingAssembly();

            foreach(var resourcePath in ProgramConfiguration.AssetBundlePaths) {
                using Stream stream = assembly.GetManifestResourceStream(resourcePath);
                AssetBundle assetBundle = AssetBundle.LoadFromStream(stream);

                string[] allAssetNames = assetBundle.GetAllAssetNames();

                foreach (string assetName in allAssetNames) {
                    ///A single sprite asset can hold multiple sprites which is why I'm making an array of all "Sub-Assets" 
                    Sprite[] allSpritesInAsset = assetBundle.LoadAssetWithSubAssets<Sprite>(assetName);
                    if (allSpritesInAsset == null) continue;

                    foreach (var sprite in allSpritesInAsset) {
                        Assets.Sprites[sprite.name] = sprite;
                    }
                }

                TMP_FontAsset[] allFonts = assetBundle.LoadAllAssets<TMP_FontAsset>();
                foreach (var font in allFonts) {
                    Assets.Fonts[font.name] = font;
                }
            }
            /*
            Assets.CrimsonTextFont = new AssetEntry<TMP_FontAsset>(LoadFont(assetBundle, "assets/crimson_text_regular"));
            Assets.CrimsonTextBoldFont = new AssetEntry<TMP_FontAsset>(LoadFont(assetBundle, "assets/crimson_text_bold"));
            Assets.JetBrainsMonoFont = new AssetEntry<TMP_FontAsset>(LoadFont(assetBundle, "assets/jetbrainsmono_regular"));

            Assets.BarForeground = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/barforeground.png"));
            Assets.BarOverlayRight = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/barforegroundrightedge.png"));
            Assets.BarOverlayLeft = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/baroverlayleftedge.png"));
            Assets.GuardianPowerBackground = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/Rectangle1Background.png"));
            Assets.GuardianPowerOverlay = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/Rectangle1Overlay.png"));
            Assets.Logo = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/Logo.png"));

            Assets.Guardian_Eikthyr = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/guardians/Eikthyr.png"));
            Assets.Guardian_Elder = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/guardians/Elder.png"));
            Assets.Guardian_Bonemass = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/guardians/Bonemass.png"));
            Assets.Guardian_Moder = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/guardians/Moder.png"));
            Assets.Guardian_Yagluth = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/guardians/Yagluth.png"));
            Assets.Guardian_Queen = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/guardians/Queen.png"));
            Assets.Guardian_Fader = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/guardians/Fader.png"));

            Assets.Missing = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/missing.png"));

            //Generic Sprite
            Assets.GS_Background = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/GS_Background.png"));

            Sprite[] SB_CC = assetBundle.LoadAssetWithSubAssets<Sprite>("assets/GS_CC.png");
            Assets.SB_KG_Circle = new AssetEntry<Sprite>(SB_CC.FirstOrDefault(s => s.name == "SB_KG_Circle"));
            Assets.SB_KG_X = new AssetEntry<Sprite>(SB_CC.FirstOrDefault(s => s.name == "SB_KG_X"));
            Assets.SB_KG_Square = new AssetEntry<Sprite>(SB_CC.FirstOrDefault(s => s.name == "SB_KG_Square"));
            Assets.SB_KG_Triangle = new AssetEntry<Sprite>(SB_CC.FirstOrDefault(s => s.name == "SB_KG_Triangle"));


            //Header Sprite
            Assets.HS_Background = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/HS_background.png"));
            Assets.HS_Bag = new AssetEntry<Sprite>(assetBundle.LoadAsset<Sprite>("assets/HS_bag.png"));*/
        }

        /*private static TMP_FontAsset LoadFont(AssetBundle bundle, string name) => bundle.LoadAsset<TMP_FontAsset>(name + ".asset");*/
        /*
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
        }*/
    }
}
