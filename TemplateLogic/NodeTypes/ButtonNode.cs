using System.Xml.Linq;
using UnityEngine;
using System.Text.RegularExpressions;
using UnityEngine.UI;

namespace EldenUI.Templates {
    public class ButtonNode : GUINode {
        public string Text => TextContent;
        protected Button ButtonComponent;
        protected Image ImageComponent;

        public ButtonNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            ImageComponent = GameObject.AddComponent<Image>();
            ButtonComponent = GameObject.AddComponent<Button>();
            ButtonComponent.targetGraphic = ImageComponent;

            string[] actions = GetAttributeOrNull("on-click").Split(';');
            foreach (string action in actions) {
                string actionID = Regex.Replace(action.Replace(" ", ""), @"\(.+\)", string.Empty);
                string[] parameters = Regex.Replace(action.Replace(" ", "").Replace(")", ""), @".+\(", string.Empty).Split(',');

                ButtonComponent.onClick.AddListener(TemplateVariables.GetVariableOrDefault<UnityEngine.Events.UnityAction>(action));
            }
        }
    }
}
