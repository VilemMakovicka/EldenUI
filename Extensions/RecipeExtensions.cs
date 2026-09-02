using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace EldenUI {
    public static class RecipeExtensions {
        /// <returns>Name of the associated item with this recipe</returns>
        public static string GetName(this Recipe recipe) {
            return Localization.instance.Localize(recipe.GetItemData().GetName());
        }

        public static Sprite GetIcon(this Recipe recipe) {
            return recipe.GetItemData().GetIcon();
        }

        public static string GetDescription(this Recipe recipe) { //refactor this wth is this (mostly copied over from the game's assembly)
            int amountToCraft = recipe.m_amount;
            int altAmountMultiplier = 5;
            int itemQuality = recipe.GetItemData().GetQuality() + 1;

            if (ZInput.GetButton("AltPlace") || ZInput.GetButton("JoyLStick")) amountToCraft *= altAmountMultiplier;

            return Localization.instance.Localize(ItemDrop.ItemData.GetTooltip(recipe.GetItemData(), itemQuality, crafting: true, Game.m_worldLevel, amountToCraft));
        }

        public static ItemDrop.ItemData GetItemData(this Recipe recipe) {
            return recipe.m_item.m_itemData;
        }

        public static List<ItemDrop.ItemData> AsItems(this List<Recipe> recipes) {
            List<ItemDrop.ItemData> items = new List<ItemDrop.ItemData>();
            foreach (var recipe in recipes) items.Add(recipe.GetItemData());
            return items;
        }
    }
}
