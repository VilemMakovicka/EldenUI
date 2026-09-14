using UnityEngine;
using System.Collections.Generic;

namespace EldenUI {
    public static class GameObjectExtensions {
        public static void Disable(this GameObject gameObject) {
            gameObject.SetActive(false);
        }
        public static void Enable(this GameObject gameObject) {
            gameObject.SetActive(true);
        }
        public static void DisableAll(this List<GameObject> gameObjects) { 
            gameObjects.ForEach(go => go.SetActive(false));
        }
        public static void EnableAll(this List<GameObject> gameObjects) { 
            gameObjects.ForEach(go => go.SetActive(true));
        }
    }
}
