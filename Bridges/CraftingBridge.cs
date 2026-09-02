using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenUI.Bridges {
    public static class CraftingBridge {
        /// <returns>A list of all available recipes to the client player.</returns>
        public static List<Recipe> GetAvailableRecipes() {
            if (SceneBridge.GetCurrentScene() != Scenes.Game) {
                return new List<Recipe>();
            }

            List<Recipe> output = new List<Recipe>();
            PlayerBridge.GetPlayer().GetAvailableRecipes(ref output);
            return output;
        }

        public static Recipe GetFirstAvailableRecipe() {
            List<Recipe> availableRecipes = GetAvailableRecipes();

            if (availableRecipes.Count() > 0) {
                return availableRecipes[0];
            }

            return null;
        }
    }
}
