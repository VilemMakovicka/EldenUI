using System.Xml.Linq;
using UnityEngine;
using TMPro;

namespace EldenUI.Templates {
    public class TextNode : GUINode {
        protected TextMeshProUGUI textComponent;

        public string Text => TextContent.Contains("{") && TextContent.Contains("}") ? TemplateVariables.GetVariableOrDefault<string>(TextContent)  : TextContent;
        public TextWrappingModes Wrap => GetAttribute("wrap") switch {
            "none"   => TextWrappingModes.NoWrap,
            "normal" => TextWrappingModes.Normal,
            null     => TextWrappingModes.Normal,
            _ => LogAndFallback(TextWrappingModes.Normal, "wrap")
        };
        public TMP_FontAsset Font => TemplateVariables.GetVariableOrDefault<TMPro.TMP_FontAsset>(GetAttribute("font"));
        public float FontSize {
            get {
                float defaultFontSize = 36;
                if (!HasAttribute("font-size")) return defaultFontSize;
                if (float.TryParse(GetAttribute("font-size"), out float value)) return value;
                else return LogAndFallback(fallbackValue: defaultFontSize, attributeName: "font-size");
            }
        }
        public TextAlignmentOptions TextAlign => GetAttribute("text-align") switch {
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
                if (ColorUtility.TryParseHtmlString(GetAttribute("color"), out Color color)) return color;
                return LogAndFallback(defaultColor, "color");
            }
        }

        public TextNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            gameObject.Disable(); // disabling this object before adding a textmeshpro component is necessary as the component in runtime starts looking for fonts that aren't included in the game's files. This prevents that from happening.

            textComponent = gameObject.AddComponent<TextMeshProUGUI>();
            textComponent.font = Font;
            textComponent.text = Text;
            textComponent.color = TextColor;
            textComponent.fontSize = FontSize;
            textComponent.alignment = TextAlign;
            textComponent.textWrappingMode = Wrap;

            gameObject.Enable();
        }

        public override void Update() {
            textComponent.text = Text;
        }
    }
}
