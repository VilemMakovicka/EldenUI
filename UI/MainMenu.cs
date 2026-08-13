using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using EldenUI.Managers;

namespace EldenUI.UI {
    public static class MainMenu {
        public static void Create() {
            UIFactory.CreateEmptyElement(out var root);

            root.AddChildren(
                UIFactory.CreateImage(AssetManager.Assets.Missing.Value, AnchorPoints.Center, AnchorPoints.Center, Vector2.zero, new Vector2(100, 100), ImageType.Simple)
                UIFactory.CreateImage(AssetManager.Assets.Logo.Value, AnchorPoints.Center, AnchorPoints.Center, Vector2.zero, new Vector2(100, 100), ImageType.Simple)
            );
        }
    }
}
