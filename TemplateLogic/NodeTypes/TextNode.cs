using System.Xml.Linq;
using UnityEngine;
using TMPro;

namespace EldenUI.Templates {
    public class TextNode : GUINode {
        protected TextMeshProUGUI textComponent;
        public string Text => TemplateVariables.GetVariableOrDefault<string>(TextContent);
        public TextWrappingModes Wrap => GetAttributeOrNull("wrap") switch {
            "none"   => TextWrappingModes.NoWrap,
            "normal" => TextWrappingModes.Normal,
            null     => TextWrappingModes.Normal,
            _ => LogAndFallback(TextWrappingModes.Normal, "wrap")
        };
        public TMP_FontAsset Font => TemplateVariables.GetVariableOrDefault<TMP_FontAsset>(GetAttributeOrNull("font"));
        public float FontSize {
            get {
                float defaultFontSize = 36;
                if (!HasAttribute("font-size")) return defaultFontSize;
                if (float.TryParse(GetAttributeOrNull("font-size"), out float value)) return value;
                else return LogAndFallback(fallbackValue: defaultFontSize, attributeName: "font-size");
            }
        }
        public TextAlignmentOptions TextAlign => GetAttributeOrNull("text-align") switch {
            "right"        => TextAlignmentOptions.Right,
            "left"         => TextAlignmentOptions.Left,
            "top-right"    => TextAlignmentOptions.TopRight,
            "top-left"     => TextAlignmentOptions.TopLeft,
            "bottom-right" => TextAlignmentOptions.BottomRight,
            "bottom-left"  => TextAlignmentOptions.BottomLeft,
            "top"          => TextAlignmentOptions.Top,
            "bottom"       => TextAlignmentOptions.Bottom,
            "center"       => TextAlignmentOptions.Center,
            null           => TextAlignmentOptions.Center,
            _ => LogAndFallback(TMPro.TextAlignmentOptions.Center, "text-align")
        };
        public Color TextColor {
            get {
                Color defaultColor = Color.white;
                if (!HasAttribute("color")) return defaultColor;
                if (ColorUtility.TryParseHtmlString(GetAttributeOrNull("color"), out Color color)) return color;
                return LogAndFallback(defaultColor, "color");
            }
        }

        public TextNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            GameObject.Disable(); // disabling this object before adding a textmeshpro component is necessary as the component in runtime starts looking for fonts that aren't included in the game's files. This prevents that from happening.

            textComponent = GameObject.AddComponent<TextMeshProUGUI>();
            textComponent.font = Font;
            textComponent.text = Text;
            textComponent.color = TextColor;
            textComponent.fontSize = FontSize;
            textComponent.alignment = TextAlign;
            textComponent.textWrappingMode = Wrap;

            GameObject.Enable();
        }

        public override void Update() {
            textComponent.text = Text;
        }
    }
}
