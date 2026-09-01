using System.Xml.Linq;
using UnityEngine;

namespace EldenUI.Templates.a {
    public class ContainerNode : GUINode {
        public UnityEngine.UI.LayoutGroup Layout;

        public string Type => GetAttribute("type");
        public bool ExpandWidth => GetAttribute("expand-width") == "true" || GetAttribute("expand") == "true";
        public bool ExpandHeight => GetAttribute("expand-height") == "true" || GetAttribute("expand") == "true";
        public float Spacing => float.Parse(GetAttribute("spacing") ?? "0");
        public TextAnchor AlignContent => GetAttribute("align-content") switch {
            "top-left" => TextAnchor.UpperLeft,
            "top-center" => TextAnchor.UpperCenter,
            "top-right" => TextAnchor.UpperRight,
            "left-center" => TextAnchor.MiddleLeft,
            "center" => TextAnchor.MiddleCenter,
            "right-center" => TextAnchor.MiddleRight,
            "bottom-left" => TextAnchor.LowerLeft,
            "bottom-center" => TextAnchor.LowerCenter,
            "bottom-right" => TextAnchor.LowerRight,
            null => TextAnchor.MiddleCenter,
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

        private void ConfigureLayout(UnityEngine.UI.LayoutGroup layoutGroup) {
            if (layoutGroup is UnityEngine.UI.HorizontalOrVerticalLayoutGroup VHLayoutGroup) {
                VHLayoutGroup.childAlignment = AlignContent;
                VHLayoutGroup.spacing = Spacing;

                VHLayoutGroup.childForceExpandWidth = ExpandWidth;
                VHLayoutGroup.childControlWidth = ExpandWidth;
                VHLayoutGroup.childScaleWidth = ExpandWidth;

                VHLayoutGroup.childForceExpandHeight = ExpandHeight;
                VHLayoutGroup.childControlHeight = ExpandHeight;
                VHLayoutGroup.childScaleHeight = ExpandHeight;
            }
            if (layoutGroup is UnityEngine.UI.GridLayoutGroup GridLayoutGroup) {
                GridLayoutGroup.spacing = Vector2.one * Spacing;
            }
        }
    }
}
