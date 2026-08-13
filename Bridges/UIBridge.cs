using System.Collections.Generic;
using UnityEngine;

namespace EldenUI.Bridges {
    class UIBridge {
        public static List<GameObject> FetchVanillaUIObjects() {
            List<GameObject> vanillaUIObjects = new List<GameObject>();

            switch (SceneBridge.GetCurrentSceneName()) {
                case SceneNames.MainMenu:
                    vanillaUIObjects.Add(GameObject.Find("Canvas Changelog"));
                    vanillaUIObjects.Add(GameObject.Find("TopRight"));
                    vanillaUIObjects.Add(GameObject.Find("modded_text"));
                    vanillaUIObjects.Add(GameObject.Find("showlog"));
                    break;
                case SceneNames.Game:
                    vanillaUIObjects.Add(GameObject.Find("healthpanel"));
                    vanillaUIObjects.Add(GameObject.Find("staminapanel"));
                    vanillaUIObjects.Add(GameObject.Find("eitrpanel"));
                    vanillaUIObjects.Add(GameObject.Find("HotKeyBar"));
                    break;
            }

            return vanillaUIObjects;
        }

        public static GameObject GetRootGameObject() {
            switch (SceneBridge.GetCurrentSceneName()) {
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
