using UnityEngine;
using System.Collections.Generic;
using EldenUI.Bridges;
using EldenUI.UI;

namespace EldenUI.Managers {
    class UIManager {
        private static List<GameObject> s_vanillaElements = new List<GameObject>();
        private static List<GameObject> s_eldenUIElements = new List<GameObject>();

        private static List<GameObject> VanillaElements {
            get {
                if (s_vanillaElements.Count == 0 || s_vanillaElements[0] == null) {
                    s_vanillaElements = UIBridge.FetchVanillaUIObjects();
                }
                return s_vanillaElements;
            }
        }

        private static List<GameObject> EldenUIObjects {
            get {
                return s_eldenUIElements;
            }
        }

        public static void AddEldenUIElement(GameObject gameObject) {
            s_eldenUIElements.Add(gameObject);
        }

        public static void ClearEldenUIElements() {
            s_eldenUIElements = new List<GameObject>();
        }

        public static void EnableVanillaHUD() {
            foreach (GameObject gameObject in VanillaElements) {
                gameObject.Enable();
            }
        }

        public static void DisableVanillaHUD() {
            foreach (GameObject gameObject in VanillaElements) {
                gameObject.Disable();
            }
        }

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
