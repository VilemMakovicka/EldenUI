using EldenUI.Attributes;
using System.IO;
using System.Reflection;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Text;

namespace EldenUI.Managers {
    public class AssetManager {
        public static class Assets {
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
        }
    }
}
