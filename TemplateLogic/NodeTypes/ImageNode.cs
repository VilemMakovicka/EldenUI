using System.Xml.Linq;
using UnityEngine;

namespace EldenUI.Templates {
    public class ImageNode : GUINode {
        protected UnityEngine.UI.Image ImageComponent;

        public string Source => GetAttributeOrNull("source");
        public Sprite ImageSprite => TemplateVariables.GetVariableOrDefault<Sprite>(Source);

        public ImageNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            ImageComponent = GameObject.AddComponent<UnityEngine.UI.Image>();
            ImageComponent.sprite = ImageSprite;

            if (!Attributes.ContainsKey("size") && Transform.sizeDelta == new Vector2(100, 100)) Transform.sizeDelta = ImageComponent.sprite.rect.size;
        }

        public override void Update() {
            ImageComponent.sprite = ImageSprite;
        }
    }
}
