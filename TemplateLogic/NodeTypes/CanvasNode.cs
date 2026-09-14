using System.Xml.Linq;
using UnityEngine;

namespace EldenUI.Templates {
    public class CanvasNode : GUINode {
        protected Canvas CanvasComponent;
        protected UnityEngine.UI.CanvasScaler CanvasScalerComponent;

        public CanvasNode(XElement element) : base(element) { }

        public override void Build(GameObject parent) {
            base.Build(parent);

            CanvasComponent = GameObject.AddComponent<Canvas>();
            CanvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScalerComponent = GameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            GameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            CanvasScalerComponent.scaleFactor = PlatformPrefs.GetFloat("GuiScale", defaultValue: 1);
        }

        public override void Update() {
            CanvasScalerComponent.scaleFactor = PlatformPrefs.GetFloat("GuiScale", defaultValue: 1);
        }
    }
}
