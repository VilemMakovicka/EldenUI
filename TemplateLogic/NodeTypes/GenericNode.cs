using System.Xml.Linq;
using UnityEngine;

namespace EldenUI.Templates {
    public class GenericNode : GUINode {
        public GenericNode(XElement element) : base(element) { }
        public override void Build(GameObject parent) {
            base.Build(parent);
            if (NodeType != "generic") Managers.LogManager.LogWarning($"An undefined node <{NodeType}/> was built! If the creation of an generic object was intended please use \"<generic><generic/>\" or \"<generic/>\" to create a generic node.");
        }
    }
}
