using UnityEngine;
using System.Collections.Generic;
using EldenUI.Bridges;
using EldenUI.UI;

namespace EldenUI.Managers {
    class UIManager {
        private static List<GameObject> VanillaElements => UIBridge.FetchVanillaUIObjects();

        public static void EnableVanillaHUD() => VanillaElements.EnableAll();
        public static void DisableVanillaHUD() => VanillaElements.DisableAll();

        public static GameObject GetRootObject() {
            return UIBridge.GetRootGameObject();
        }

        public static UIElement GetRootUIElement() {
            try {
                GameObject root = UIBridge.GetRootGameObject();
                UIElement element = root.GetComponent<UIElement>();
                if (element == null) {
                    element = root.AddComponent<UIElement>();
                }

                return element;
            }
            catch {
                LogManager.LogError("Could not find a root object!");
                return null;
            }
        }
    }
}
