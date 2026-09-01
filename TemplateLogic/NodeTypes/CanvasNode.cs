using System.Xml.Linq;
using UnityEngine;

namespace EldenUI.Templates.a {
    public class CanvasNode : GUINode {
        protected Canvas CanvasComponent;
        protected UnityEngine.UI.CanvasScaler CanvasScalerComponent;

        public CanvasNode(XElement element) : base(element) { }

        public override void Build(GameObject parent) {
            base.Build(parent);

            CanvasComponent = gameObject.AddComponent<Canvas>();
            CanvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScalerComponent = gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            CanvasScalerComponent.scaleFactor = PlatformPrefs.GetFloat("GuiScale", defaultValue: 1);
        }

        public override void Update() {
            CanvasScalerComponent.scaleFactor = PlatformPrefs.GetFloat("GuiScale", defaultValue: 1);
        }
    }
}
