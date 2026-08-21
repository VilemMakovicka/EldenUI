using UnityEngine;
using EldenUI.Managers;
using EldenUI.Templates;

namespace EldenUI.UI {
    public static class MainMenu {
        public static void Create() {
            UIFactory.CreateEmptyElement(out var root);
            root.AnchorMin = AnchorPoints.BottomLeft;
            root.AnchorMax = AnchorPoints.TopRight;
            root.Size = Vector2.zero;

            TemplateManager.TemplateToNodeTree("Templates.MainMenu.xml").Build();
        }
    }
}
