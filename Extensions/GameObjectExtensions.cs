using UnityEngine;

namespace EldenUI {
    public static class GameObjectExtensions {
        public static void Disable(this GameObject gameObject) => gameObject.SetActive(false);
        public static void Enable(this GameObject gameObject) => gameObject.SetActive(true);
    }
}
