using UnityEngine;
using System.Collections.Generic;

namespace EldenUI {
    public static class GameObjectExtensions {
        public static void Disable(this GameObject gameObject) => gameObject.SetActive(false);
        public static void Enable(this GameObject gameObject) => gameObject.SetActive(true);

        public static void DisableAll(this List<GameObject> gameObjectList) { 
            foreach(GameObject gameObject in gameObjectList) gameObject.SetActive(false); 
        }
        public static void EnableAll(this List<GameObject> gameObjectList) { 
            foreach (GameObject gameObject in gameObjectList) gameObject.SetActive(true); 
        }
    }
}
