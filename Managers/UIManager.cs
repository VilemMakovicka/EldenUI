using UnityEngine;
using System.Collections.Generic;
using EldenUI.Bridges;

namespace EldenUI.Managers {
    class UIManager {
        private static List<GameObject> VanillaElements => UIBridge.FetchVanillaUIObjects();

        public static void EnableVanillaHUD() => VanillaElements.EnableAll();
        public static void DisableVanillaHUD() => VanillaElements.DisableAll();

        public static GameObject GetRootObject() {
            return UIBridge.GetRootGameObject();
        }
    }
}
