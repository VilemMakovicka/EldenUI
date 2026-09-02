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
                case "top-center":
                    transform.anchorMin = new Vector2(0.5f, 1);
                    transform.anchorMax = new Vector2(0.5f, 1);
                    transform.pivot = new Vector2(0.5f, 1); break;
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
}
