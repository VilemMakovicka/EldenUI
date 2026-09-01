using System.Xml.Linq;
using UnityEngine;

namespace EldenUI.Templates {
    public class GenericNode : GUINode {
        public GenericNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);
            if (nodeType != "generic") Managers.LogManager.LogWarning($"An undefined node <{nodeType}/> was built! If the creation of an generic object was intended please use \"<generic><generic/>\" or \"<generic/>\" to create a generic node.");
        }
    }
}
