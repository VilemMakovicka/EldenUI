using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using UnityEngine;
using EldenUI.Events;

namespace EldenUI.Templates {
    /// <summary>
    /// This class acts as a base class for all XML nodes for the program to understand => basically turns XML node into an object that is easy to work with in the code.
    /// </summary>
    public abstract class GUINode {
        public string NodeType { get; }
        public Dictionary<string, string> Attributes { get; }
        public List<GUINode> Children { get; }
        public string TextContent { get; }
        public GameObject GameObject { get; private set; }
        public RectTransform Transform { get; private set; }
        public string Name => GetAttributeOrNull("name") ?? NodeType;

        protected GUINode(XElement element) {
            NodeType = element.Name.LocalName;

            Attributes = element.Attributes()
                                .ToDictionary(a => a.Name.LocalName, a => a.Value);

            Children = element.Elements()
                              .Select(CreateNode)
                              .ToList();

            TextContent = element.Value;

            EventManager.Update.RegisterMethod(Update);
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
            GameObject = new GameObject(name: Name);
            Transform = GameObject.AddComponent<RectTransform>();
            if (parent != null) Transform.SetParent(parent.transform);
            Transform.anchoredPosition = Vector2.zero;


            //attributes
            if (Attributes.ContainsKey("size")) Transform.sizeDelta = GetAttributeOrNull("size").ToVector2();
            if (Attributes.ContainsKey("offset")) Transform.anchoredPosition = GetAttributeOrNull("offset").ToVector2();

            if (Attributes.ContainsKey("align")) switch (GetAttributeOrNull("align")) { // anchor
                case "bottom-right":
                    Transform.anchorMin = new Vector2(1, 0);
                    Transform.anchorMax = new Vector2(1, 0);
                    Transform.pivot = new Vector2(1, 0); break;
                case "bottom-left":
                    Transform.anchorMin = new Vector2(0, 0);
                    Transform.anchorMax = new Vector2(0, 0);
                    Transform.pivot = new Vector2(0, 0); break;
                case "top-center":
                    Transform.anchorMin = new Vector2(0.5f, 1);
                    Transform.anchorMax = new Vector2(0.5f, 1);
                    Transform.pivot = new Vector2(0.5f, 1); break;
                case "fill":
                    Transform.anchorMin = new Vector2(0, 0);
                    Transform.anchorMax = new Vector2(1, 1);
                    Transform.pivot = new Vector2(0.5f, 0.5f);
                    Transform.sizeDelta = new Vector2(0, 0); break;
                case "top-fill":
                    Transform.anchorMin = new Vector2(0, 1);
                    Transform.anchorMax = new Vector2(1, 1);
                    Transform.pivot = new Vector2(0.5f, 1);
                    Transform.sizeDelta = new Vector2(0, Transform.sizeDelta.y); break;
                case "bottom-fill":
                    Transform.anchorMin = new Vector2(0, 0);
                    Transform.anchorMax = new Vector2(1, 0);
                    Transform.pivot = new Vector2(0.5f, 0);
                    Transform.sizeDelta = new Vector2(0, Transform.sizeDelta.y); break;
                case "left-fill":
                    Transform.anchorMin = new Vector2(0, 0);
                    Transform.anchorMax = new Vector2(0, 1);
                    Transform.pivot = new Vector2(0, 0.5f);
                    Transform.sizeDelta = new Vector2(Transform.sizeDelta.x, 0); break;
                case "right-fill":
                    Transform.anchorMin = new Vector2(1, 0);
                    Transform.anchorMax = new Vector2(1, 1);
                    Transform.pivot = new Vector2(1, 0.5f);
                    Transform.sizeDelta = new Vector2(Transform.sizeDelta.x, 0); break;
                default:
                    Managers.LogManager.LogWarning($"Value {GetAttributeOrNull("align")} in attribute \"{NodeType}.align\" is not defined! reverting to defaults."); break;
                }

            //children
            foreach (var child in Children) child.Build(GameObject);
        }

        /// <summary>
        /// recursively calls for destruciton of every GameObject this node tree is a parent of and destroys itself afterwards.
        /// </summary>
        public void Destroy() {
            foreach (var child in Children) {
                child.Destroy();
            }

            Object.Destroy(GameObject);
        }

        /// <summary>
        /// Tries to get value of an attribute associated with the identification string. If the attribute is not defined in this node, returns the string "default"
        /// </summary>
        /// <param name="attributeName">identification string of the attribute. Example: text-align</param>
        /// <returns>Attribute value</returns>
        public string GetAttributeOrNull(string attributeName) {
            Attributes.TryGetValue(attributeName, out string value);
            return value;
        }

        public void LogAttributeError(string attributeID) {
            if (!HasAttribute(attributeID)) return;
            Managers.LogManager.LogError($"Value \"{GetAttributeOrNull(attributeID)}\" in attribute \"{NodeType}.{attributeID}\" is not defined!");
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
}
