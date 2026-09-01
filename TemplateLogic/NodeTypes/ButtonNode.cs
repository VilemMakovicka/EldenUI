using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using UnityEngine;
using System.Text.RegularExpressions;
using System;

namespace EldenUI.Templates {
    public class ButtonNode : GUINode {
        protected UnityEngine.UI.Button ButtonComponent;
        protected UnityEngine.UI.Image ImageComponent;

        public string Text => TextContent;

        public ButtonNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);

            ImageComponent = gameObject.AddComponent<UnityEngine.UI.Image>();
            ButtonComponent = gameObject.AddComponent<UnityEngine.UI.Button>();

            ButtonComponent.targetGraphic = ImageComponent;
            //attributes

            string[] actions = GetAttribute("on-click").Split(';');
            foreach (string action in actions) {
                string actionID = Regex.Replace(action.Replace(" ", ""), @"\(.+\)", String.Empty);
                string[] parameters = Regex.Replace(action.Replace(" ", "").Replace(")", ""), @".+\(", String.Empty).Split(',');

                ButtonComponent.onClick.AddListener(TemplateVariables.GetVariableOrDefault<UnityEngine.Events.UnityAction>(action));
            }
        }
    }
}
