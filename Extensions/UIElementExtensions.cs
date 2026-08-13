using EldenUI.UI;
using UnityEngine;

namespace EldenUI {
    public static class UIElementExtensions {
        public static TSelf AddChildren<TSelf>(this TSelf parent, params UIElement[] children) where TSelf : UIElement {
            foreach (UIElement child in children) {
                child.SetParent(parent);
                child.transform.anchoredPosition = Vector2.zero;
            }
            return parent;
        }
    }
}
