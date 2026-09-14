using System.Collections.Generic;
using System.Linq;

namespace EldenUI.Bridges {
    public static class CraftingBridge {
        /// <returns>A list of all available recipes to the client player.</returns>
        public static List<Recipe> GetAvailableRecipes() {
            if (SceneBridge.GetCurrentScene() != Scenes.Game) {
                return new List<Recipe>();
            }

            List<Recipe> output = new();
            PlayerBridge.GetPlayer().GetAvailableRecipes(ref output);
            return output;
        }

        /// <returns>The first recipe in the available recipes list. If no recipes are available returns null.</returns>
        public static Recipe GetFirstAvailableRecipe() {
            List<Recipe> availableRecipes = GetAvailableRecipes();

            if (availableRecipes.Count() > 0) {
                return availableRecipes[0];
            }

            return null;
        }
    }
}
