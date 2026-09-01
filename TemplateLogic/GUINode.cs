using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using UnityEngine;
using System.Text.RegularExpressions;
using System;

namespace EldenUI.Templates {
    /// <summary>
    /// This class acts as a base class for all XML nodes for the program to understand => basically turns XML node into an object that is easy to work with in the code.
    /// </summary>
    public abstract class GUINode {
        public string nodeType { get; }
        public Dictionary<string, string> Attributes { get; }
        public List<GUINode> Children { get; }
        public string TextContent { get; }
        public GameObject gameObject { get; private set; }
        public RectTransform transform { get; private set; }
        public string Name => Attributes.ContainsKey("name") ? Attributes["name"] : nodeType;

        protected GUINode(XElement element) {
            nodeType = element.Name.LocalName;

            Attributes = element.Attributes()
                                .ToDictionary(a => a.Name.LocalName, a => a.Value);

            Children = element.Elements()
                              .Select(CreateNode)
                              .ToList();

            TextContent = element.Value;

            EldenUI_Plugin.OnUpdate += Update;
        }

        /// <summary>
        /// Selects and calls the constructor of the specific GUINode type based off of the XElement's type
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static GUINode CreateNode(XElement element) => element.Name.LocalName switch {
            "container" => new ContainerNode(element),
            "image" => new ImageNode(element),
            "button" => new ButtonNode(element),
            "text" => new TextNode(element),
            "canvas" => new CanvasNode(element),
            _ => new GenericNode(element)
        };

        /// <summary>
        /// Builds this Node/Tree as game objects by recursively calling Build() to its children. Each node has its build method defined based off of its type.
        /// </summary>
        /// <param name="parent">the game object under which this node will be built</param>
        public virtual void Build(GameObject parent = null) {

            //basic initialization
            gameObject = new GameObject(name: Name);
            transform = gameObject.AddComponent<RectTransform>();
            if (parent != null) transform.SetParent(parent.transform);
            transform.anchoredPosition = Vector2.zero;

            //attributes
            if (Attributes.ContainsKey("size")) transform.sizeDelta = GetAttribute("size").ToVector2();
            if (Attributes.ContainsKey("offset")) transform.anchoredPosition = GetAttribute("offset").ToVector2();

            if (Attributes.ContainsKey("align")) switch (GetAttribute("align")) { // anchor
                case "bottom-right":
                    transform.anchorMin = new Vector2(1, 0);
                    transform.anchorMax = new Vector2(1, 0);
                    transform.pivot = new Vector2(1, 0); break;
                case "bottom-left":
                    transform.anchorMin = new Vector2(0, 0);
                    transform.anchorMax = new Vector2(0, 0);
                    transform.pivot = new Vector2(0, 0); break;
                 case "fill":
                    transform.anchorMin = new Vector2(0, 0);
                    transform.anchorMax = new Vector2(1, 1);
                    transform.pivot = new Vector2(0.5f, 0.5f);
                    transform.sizeDelta = new Vector2(0, 0); break;
                case "top-fill":
                    transform.anchorMin = new Vector2(0, 1);
                    transform.anchorMax = new Vector2(1, 1);
                    transform.pivot = new Vector2(0.5f, 1);
                    transform.sizeDelta = new Vector2(0, transform.sizeDelta.y); break;
                case "bottom-fill":
                    transform.anchorMin = new Vector2(0, 0);
                    transform.anchorMax = new Vector2(1, 0);
                    transform.pivot = new Vector2(0.5f, 0);
                    transform.sizeDelta = new Vector2(0, transform.sizeDelta.y); break;
                case "left-fill":
                    transform.anchorMin = new Vector2(0, 0);
                    transform.anchorMax = new Vector2(0, 1);
                    transform.pivot = new Vector2(0, 0.5f);
                    transform.sizeDelta = new Vector2(transform.sizeDelta.x, 0); break;
                case "right-fill":
                    transform.anchorMin = new Vector2(1, 0);
                    transform.anchorMax = new Vector2(1, 1);
                    transform.pivot = new Vector2(1, 0.5f);
                    transform.sizeDelta = new Vector2(transform.sizeDelta.x, 0); break;
                default:
                    Managers.LogManager.LogWarning($"Value {GetAttribute("align")} in attribute \"{nodeType}.align\" is not defined! reverting to defaults."); break;
                }

            //children
            foreach (var child in Children) child.Build(gameObject);
        }

        /// <summary>
        /// recursively calls "Object.Destroy(gameObject)" for every GameObject this node tree contains including its root
        /// </summary>
        public void Destroy() {
            foreach (var child in Children) child.Destroy();
            UnityEngine.Object.Destroy(gameObject);
        }

        /// <summary>
        /// Tries to get value of an attribute associated with the identification string. If the attribute is not defined in this node, returns the string "default"
        /// </summary>
        /// <param name="id">identification string of the attribute. Example: text-align</param>
        /// <returns>Attribute value</returns>
        public string GetAttribute(string id) {
            if (Attributes.ContainsKey(id)) return Attributes[id];
            else return null;
        }

        public void LogAttributeError(string attributeID) {
            if (!HasAttribute(attributeID)) return;
            Managers.LogManager.LogError($"Value \"{GetAttribute(attributeID)}\" in attribute \"{nodeType}.{attributeID}\" is not defined!");
        }

        protected T LogAndFallback<T>(T fallbackValue, string attributeName) {
            LogAttributeError(attributeName);
            return fallbackValue;
        }

        /// <summary>
        /// Checks if this node has a certain attribute by its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool HasAttribute(string id) => Attributes.ContainsKey(id);

        /// <summary>
        /// What happens every single frame
        /// </summary>
        public virtual void Update() { }
    }


    /// ~~~~~~~~~~~~~~~~~~
    /// |   Node types   |
    /// V                V
    /// ~~~~~~~~~~~~~~~~~~

    public class CanvasNode : GUINode {
        public Canvas CanvasComponent;
        public UnityEngine.UI.CanvasScaler CanvasScalerComponent;

        public CanvasNode(XElement element) : base(element) { }

        public override void Build(GameObject parent) {
            base.Build(parent);

            CanvasComponent = gameObject.AddComponent<Canvas>();
            CanvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScalerComponent = gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            CanvasScalerComponent.scaleFactor = PlatformPrefs.GetFloat("GuiScale", 1f);

            gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }

        public override void Update() {
            CanvasScalerComponent.scaleFactor = PlatformPrefs.GetFloat("GuiScale", 1f);
        }
    }

    public class ContainerNode : GUINode {
        public UnityEngine.UI.LayoutGroup Layout;

        public string Type => GetAttribute("type");
        public bool ExpandWidth => GetAttribute("expand-width") == "true" || GetAttribute("expand") == "true";
        public bool ExpandHeight => GetAttribute("expand-height") == "true" || GetAttribute("expand") == "true";
        public float Spacing => float.Parse(GetAttribute("spacing") ?? "0");
        public TextAnchor AlignContent => GetAttribute("align-content") switch {
            "top-left"      => TextAnchor.UpperLeft,
            "top-center"    => TextAnchor.UpperCenter,
            "top-right"     => TextAnchor.UpperRight,
            "left-center"   => TextAnchor.MiddleLeft,
            "center"        => TextAnchor.MiddleCenter,
            "right-center"  => TextAnchor.MiddleRight,
            "bottom-left"   => TextAnchor.LowerLeft,
            "bottom-center" => TextAnchor.LowerCenter,
            "bottom-right"  => TextAnchor.LowerRight,
            null            => TextAnchor.MiddleCenter,
            _ => LogAndFallback(TextAnchor.MiddleCenter, "align-content")
        };

        public ContainerNode(XElement element) : base(element) { }

        public override void Build(GameObject parent) {
            base.Build(parent);

            Layout = CreateLayout(Type);
            ConfigureLayout(Layout);
        }

        private UnityEngine.UI.LayoutGroup CreateLayout(string type) {
            return Type switch {
                "vertical" => gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>(),
                "horizontal" => gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>(),
                "grid" => gameObject.AddComponent<UnityEngine.UI.GridLayoutGroup>(),
                null => null,
                _ => LogAndFallback<UnityEngine.UI.LayoutGroup>(fallbackValue: null, attributeName: "type")
            };
        }

        private void ConfigureLayout(UnityEngine.UI.LayoutGroup layoutGroup ) {
            if(layoutGroup is UnityEngine.UI.HorizontalOrVerticalLayoutGroup VHLayoutGroup) {
                VHLayoutGroup.childAlignment = AlignContent;
                VHLayoutGroup.spacing = Spacing;
                
                VHLayoutGroup.childForceExpandWidth = ExpandWidth;
                VHLayoutGroup.childControlWidth = ExpandWidth;
                VHLayoutGroup.childScaleWidth = ExpandWidth;
                
                VHLayoutGroup.childForceExpandHeight = ExpandHeight;
                VHLayoutGroup.childControlHeight = ExpandHeight;
                VHLayoutGroup.childScaleHeight = ExpandHeight;
            }
            if(layoutGroup is UnityEngine.UI.GridLayoutGroup GridLayoutGroup) {
                GridLayoutGroup.spacing = Vector2.one * Spacing;
            }
        }
    }

    public class TextNode : GUINode {
        public string Text => TextContent;
        public TMPro.TextMeshProUGUI TextComponent;

        public TextNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);
            
            TextComponent = gameObject.AddComponent<TMPro.TextMeshProUGUI>();

            if(Text.Contains("{")) TextComponent.text = TemplateVariables.GetVariableOrDefault<string>(Text);
            else TextComponent.text = Text;

            TextComponent.font = TemplateVariables.GetVariableOrDefault<TMPro.TMP_FontAsset>(GetAttribute("font"));
            if(Attributes.ContainsKey("font-size") && float.TryParse(GetAttribute("font-size"), out float value)) {
                TextComponent.fontSize = value;
            }

            if (ColorUtility.TryParseHtmlString(GetAttribute("color"), out Color color)) TextComponent.color = color;
            else Managers.LogManager.LogWarning($"Failed to convert value {GetAttribute("color")} in attribute \"text.color\" to a color! reverting to defaults.");

            if (Attributes.ContainsKey("text-align")) switch (GetAttribute("text-align")) {
                case "right":
                    TextComponent.alignment = TMPro.TextAlignmentOptions.Right; break;
                case "left":
                    TextComponent.alignment = TMPro.TextAlignmentOptions.Left; break;
                case "bottom-right":
                TextComponent.alignment = TMPro.TextAlignmentOptions.BottomRight; break;
                case "bottom-left":
                    TextComponent.alignment = TMPro.TextAlignmentOptions.BottomLeft; break;
                case "center":
                    TextComponent.alignment = TMPro.TextAlignmentOptions.Center; break;
                default:
                    Managers.LogManager.LogWarning($"Value {GetAttribute("text-align")} in attribute \"{nodeType}.text-align\" is not defined! reverting to defaults.");
                    TextComponent.alignment = TMPro.TextAlignmentOptions.Center; break;
            }

            if (Attributes.ContainsKey("wrap")) switch (GetAttribute("wrap")) {
                case "none":
                    TextComponent.textWrappingMode = TMPro.TextWrappingModes.NoWrap; break;
                default:
                    Managers.LogManager.LogWarning($"Value {GetAttribute("wrap")} in attribute \"{nodeType}.wrap\" is not defined! reverting to defaults."); break;
            }
        }

        public override void Update() {
            if (Text.Contains("{")) TextComponent.text = TemplateVariables.GetVariableOrDefault<string>(Text);
            else TextComponent.text = Text;
        }
    }

    public class ImageNode : GUINode {
        public string Source => Attributes.ContainsKey("source") ? Attributes["source"] : null;
        public UnityEngine.UI.Image ImageComponent;

        public ImageNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            //if (Attributes["source"] == null) Attributes["source"] = "";

            ImageComponent = gameObject.AddComponent<UnityEngine.UI.Image>();
            ImageComponent.sprite = TemplateVariables.GetVariableOrDefault<Sprite>(Source);

            //defaults (if the node does not contain said attribute)
            if (!Attributes.ContainsKey("size") && transform.sizeDelta == new Vector2(100, 100)) transform.sizeDelta = ImageComponent.sprite.rect.size;
        }

        public override void Update() {
            ImageComponent.sprite = TemplateVariables.GetVariableOrDefault<Sprite>(Source);
        }
    }

    public class ButtonNode : GUINode {
        public string Text => TextContent;
        public UnityEngine.UI.Button ButtonComponent;
        public UnityEngine.UI.Image ImageComponent;

        public ButtonNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            ImageComponent = gameObject.AddComponent<UnityEngine.UI.Image>();
            ButtonComponent = gameObject.AddComponent<UnityEngine.UI.Button>();

            ButtonComponent.targetGraphic = ImageComponent;
            //attributes

            string[] actions = GetAttribute("on-click").Split(';');
            foreach(string action in actions) {
                string actionID = Regex.Replace(action.Replace(" ", ""), @"\(.+\)", String.Empty);
                string[] parameters = Regex.Replace(action.Replace(" ", "").Replace(")", ""), @".+\(", String.Empty).Split(',');

                ButtonComponent.onClick.AddListener(TemplateVariables.GetVariableOrDefault<UnityEngine.Events.UnityAction>(action));
            }
        }
    }

    public class GenericNode : GUINode {
        public GenericNode(XElement element) : base(element) {}
        public override void Build(GameObject parent) {
            base.Build(parent);
            if(nodeType != "generic") Managers.LogManager.LogWarning($"An undefined node <{nodeType}/> was built! If the creation of an generic object was intended please use \"<generic><generic/>\" or \"<generic/>\" to create a generic node.");
        }
    }
}
