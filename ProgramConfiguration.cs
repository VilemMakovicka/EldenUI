using UnityEngine;
using System.Reflection;
using System.Linq;

namespace EldenUI {
    public static class ProgramConfiguration {
        public static string
            Platform = Application.platform == RuntimePlatform.LinuxPlayer ? "Linux" : "Windows",
            BuildNumber = Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "BuildNumber").Value;

        public static string[]
            AssetBundlePaths = { $"EldenUI.AssetBundles.{Platform}.eldenui", $"EldenUI.AssetBundles.{Platform}.eldenui_fonts" };
    }
}
