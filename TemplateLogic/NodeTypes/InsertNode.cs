using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UnityEngine;

namespace EldenUI.Templates {
    public class InsertNode : GUINode {
        public string Text => TextContent;
        public string Source => GetAttribute("source");
        public Dictionary<string, string> parameters;

        public InsertNode(XElement element) : base(element) {
        }

        public override void Build(GameObject parent) {
            base.Build(parent);

            if(Source != null) {
                Templates.TemplateManager.BuildTemplate(templatePath: Source + ".xml", parent: gameObject);
            }
        }
    }
}
