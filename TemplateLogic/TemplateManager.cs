using System.Xml.Linq;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;

namespace EldenUI.Templates {
    public static class TemplateManager {
        public static Dictionary<string, GUINode> ExistingNodeTrees = new Dictionary<string, GUINode>();

        public static void BuildTemplate(string templatePath) => TemplateToNodeTree(templatePath).Build();
        public static void BuildTemplate(string templatePath, GameObject parent) => TemplateToNodeTree(templatePath).Build(parent);
        public static void DestroyTemplate(string templatePath) => GetNodeTree(templatePath).Destroy();
        public static bool TemplateExists(string templatePath) => ExistingNodeTrees.ContainsKey(templatePath);

        public static GUINode GetNodeTree(string templatePath) => ExistingNodeTrees[templatePath];

        /// <summary>
        /// Reads the contents of a template in this assembly and turns it into a comprehensible tree of objects as GUINode
        /// </summary>
        /// <param name="templatePath">path from the "EldenUI" namespace in this assembly</param>
        /// <returns>The root node of the entire node tree</returns>
        public static GUINode TemplateToNodeTree(string templatePath) {
            try {
                Assembly executingAssembly = Assembly.GetExecutingAssembly();
                using Stream stream = executingAssembly.GetManifestResourceStream("EldenUI.Template." + templatePath);
                XElement rootXMLElement = XElement.Load(stream);

                GUINode rootNode = GUINode.CreateNode(rootXMLElement);

                if (TemplateExists(templatePath)) DestroyTemplate(templatePath);
                ExistingNodeTrees[templatePath] = rootNode;

                return rootNode;
            }
            catch (System.Exception e) {
                Managers.LogManager.LogError("Failed to read and convert an XML template to a node tree!\n" + e.Message);
                return null;
            }
        }
    }
}
