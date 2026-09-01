using System.Collections.Generic;
using UnityEngine;

namespace EldenUI.Bridges {
    class UIBridge {
        private static List<string> MenuObjectNames = new List<string> { 
            "GUI/StartGui/Menu/Canvas Changelog",
            "GUI/StartGui/Menu/TopRight",
            "GUI/StartGui/Menu/modded_text",
            "GUI/StartGui/Menu/showlog",
            "GUI/StartGui/Menu/version_text",
            "GUI/StartGui/Menu/Logo",
            "GUI/StartGui/Menu"
        };

        private static List<string> GameObjectNames = new List<string> {
            "HUD/hudroot/healthpanel",
            "HUD/hudroot/staminapanel",
            "HUD/hudroot/eitrpanel",
            "HUD/hudroot/HotKeyBar",
            "HUD/hudroot/crosshair"
        };

        public static List<GameObject> FetchVanillaUIObjects() {
            List<GameObject> vanillaUIObjects = new List<GameObject>();

            switch (SceneBridge.CurrentSceneName) {
                case SceneNames.MainMenu:
                    foreach (string name in MenuObjectNames) vanillaUIObjects.Add(GameObject.Find(name)); break;
                case SceneNames.Game:
                    foreach (string name in GameObjectNames) vanillaUIObjects.Add(GameObject.Find(name)); break;
            }

            return vanillaUIObjects;
        }

        public static GameObject GetRootGameObject() {
            switch (SceneBridge.CurrentSceneName) {
                case SceneNames.MainMenu:
                    return GameObject.Find("Menu");
                case SceneNames.Game:
                    return GameObject.Find("HUD/hudroot").gameObject;
                default:
                    return null;
            }
        }
    }
}
