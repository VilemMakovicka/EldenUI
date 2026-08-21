using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using UnityEngine;

namespace EldenUI.Templates {
    /// <summary>
    /// This class acts as a base class for all XML nodes for the program to understand => basically turns XML node into an object that is easy to work with in the code.
    /// </summary>
    public abstract class GUINode {
        public string TagName { get; }
        public Dictionary<string, string> Attributes { get; }
        public List<GUINode> Children { get; }
        public string TextContent { get; }
        public GameObject gameObject { get; private set; }
        public RectTransform transform { get; private set; }

        protected GUINode(XElement element) {
            TagName = element.Name.LocalName;

            Attributes = element.Attributes()
                                .ToDictionary(a => a.Name.LocalName, a => a.Value);

            Children = element.Elements()
                              .Select(CreateNode)
                              .ToList();

            TextContent = element.Value;

            EldenUI_Plugin.OnUpdate += Update;
        }

        public static GUINode CreateNode(XElement element) => element.Name.LocalName switch {
            "container" => new ContainerNode(element),
            "image" => new ImageNode(element),
            "button" => new ButtonNode(element),
            "text" => new TextNode(element),
            _ => new GenericNode(element)
        };

        /// <summary>
        /// What happens when this node is called to build itself.
        /// </summary>
        /// <param name="parent">the game object under which this node will be built</param>
        public virtual void Build(GameObject parent = null) {
            if(parent == null) parent = Managers.UIManager.GetRootObject();

            gameObject = new GameObject(TagName);
            transform = gameObject.AddComponent<RectTransform>();
            transform.SetParent(parent.transform);
            transform.anchoredPosition = Vector2.zero;

            foreach (var child in Children) child.Build(gameObject);
        }

        public void Destroy() {
            foreach (var child in Children) child.Destroy();
            if (gameObject == null) return;
            Object.Destroy(gameObject);
        }
        
        /// <summary>
        /// What happens every single frame
        /// </summary>
        public virtual void Update() { }
    }


    /// ~~~~~~~~~~~~~~~~~~
    /// |   Node types   |
    /// V                V
    /// ~~~~~~~~~~~~~~~~~~

    public class ContainerNode : GUINode {
        public string Type => Attributes["type"];

        public ContainerNode(XElement element) : base(element) { }

        public override void Build(GameObject parent) {
            base.Build(parent);
        }
    }

    public class TextNode : GUINode {
        public string Text => TextContent;
        public TMPro.TextMeshProUGUI TextComponent;

        public TextNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);
            TextComponent = gameObject.AddComponent<TMPro.TextMeshProUGUI>();
            TextComponent.text = TextContent;

            if(!Attributes.ContainsKey("font")) TextComponent.font = Managers.AssetManager.Assets.CrimsonTextFont.Value;
        }

        public override void Update() {
            TextComponent.text = TextContent;
        }
    }

    public class ImageNode : GUINode {
        public string Source => Attributes["source"];
        public UnityEngine.UI.Image ImageComponent;

        public ImageNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            ImageComponent = gameObject.AddComponent<UnityEngine.UI.Image>();
            ImageComponent.sprite = TemplateVariables.GetVariableOrDefault<Sprite>(Source);

            //defaults (if the node does not contain said attribute)
            if (!Attributes.ContainsKey("size")) transform.sizeDelta = ImageComponent.sprite.rect.size;
        }

        public override void Update() {
            ImageComponent.sprite = TemplateVariables.GetVariableOrDefault<Sprite>("game.logo");
        }
    }

    public class ButtonNode : GUINode {
        public string Text => Attributes["text"];
        public string Style => Attributes["style"];

        public ButtonNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);
        }
    }

    public class GenericNode : GUINode {
        public GenericNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);
        }
    }
}
