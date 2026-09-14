using System.Collections.Generic;
using EldenUI.Managers;
using UnityEngine;

namespace EldenUI.Bridges {
    class UIBridge {
        private static readonly List<string> MenuObjectNames = new() { 
            "GUI/StartGui/Menu/Canvas Changelog",
            "GUI/StartGui/Menu/TopRight",
            "GUI/StartGui/Menu/modded_text",
            "GUI/StartGui/Menu/showlog",
            "GUI/StartGui/Menu/version_text",
            "GUI/StartGui/Menu/Logo",
            "GUI/StartGui/Menu"
        };

        private static readonly List<string> GameObjectNames = new() {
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
                    MenuObjectNames.ForEach(objectName => {
                        var gameObject = GameObject.Find(objectName);

                        if(gameObject == null) {
                            LogManager.LogWarning($"Failed to find an object with the name \"{objectName}\" when trying to fetch all vanilla ui objects! Check if object names for the main menu correspond with the ones in the main menu. File: UIBridge.cs");
                            return;
                        }

                        vanillaUIObjects.Add(GameObject.Find(objectName)); 
                    });
                    break;
                case SceneNames.Game:
                    GameObjectNames.ForEach(objectName => {
                        var gameObject = GameObject.Find(objectName);

                        if(gameObject == null) {
                            LogManager.LogWarning($"Failed to find an object with the name \"{objectName}\" when trying to fetch all vanilla ui objects! Check if object names for the in-game UI correspond with the ones in-game. File: UIBridge.cs");
                            return;
                        }

                        vanillaUIObjects.Add(GameObject.Find(objectName)); 
                    });
                    break;
            }

            return vanillaUIObjects;
        }

        public static GameObject GetRootGameObject() {
            return SceneBridge.CurrentSceneName switch {
                SceneNames.MainMenu => GameObject.Find("Menu"),
                SceneNames.Game     => GameObject.Find("HUD/hudroot").gameObject,
                _ => null,
            };
        }
    }
}
