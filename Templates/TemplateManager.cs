using System.Xml.Linq;
using System.IO;
using System.Reflection;
using System.Collections.Generic;

namespace EldenUI.Templates {
    public static class TemplateManager {
        public static Dictionary<string, GUINode> ExistingNodeTrees = new Dictionary<string, GUINode>();

        /// <summary>
        /// Reads the contents of a template in this assembly and turns it into a comprehensible tree of objects as GUINode
        /// </summary>
        /// <param name="relativeTemplatePath">path from the "EldenUI" namespace in this assembly</param>
        /// <returns>The root node of the entire node tree</returns>
        public static GUINode TemplateToNodeTree(string relativeTemplatePath) {
            try {
                Assembly executingAssembly = Assembly.GetExecutingAssembly();
                using Stream stream = executingAssembly.GetManifestResourceStream("EldenUI." + relativeTemplatePath);
                XElement rootXMLElement = XElement.Load(stream);

                GUINode rootNode = GUINode.CreateNode(rootXMLElement);

                if (ExistingNodeTrees.ContainsKey(relativeTemplatePath)) ExistingNodeTrees[relativeTemplatePath].Destroy();
                ExistingNodeTrees[relativeTemplatePath] = rootNode;

                return rootNode;
            }
            catch (System.Exception e) {
                Managers.LogManager.LogError("Failed to read and convert an XML template to a node tree!\n" + e.Message);
                return null;
            }
        }
    }
}
