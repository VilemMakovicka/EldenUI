using System;
using UnityEngine;
using System.Collections.Generic;
using EldenUI.Attributes;
using EldenUI.Bridges;
using EldenUI.Bridges.Items;
using EldenUI.Managers;

namespace EldenUI.Templates {
    public static class TemplateVariables {
        public static Dictionary<string, object> Variables { get; private set; } = new Dictionary<string, object>();
        public static HierarchicalDictionary Vars = new HierarchicalDictionary {
            ["game"] = new HierarchicalDictionary {
                ["version"] = "0.221.12"
            },
            ["player"] = new HierarchicalDictionary {
                ["health"] = (Func<float>)(() => PlayerBridge.GetHealth()),
                ["eitr"] = (Func<float>)(() => PlayerBridge.GetEitr()),
                ["stamina"] = (Func<float>)(() => PlayerBridge.GetStamina()),
                ["inventory"] = new HierarchicalDictionary {
                    ["contents"] = (Func<List<ItemInfo>>)(() => PlayerBridge.GetInventoryContents().AsItemInfoList())
                }
            },
            ["fonts"] = AssetManager.GetAllFonts().AsHierarchicalDictionary(),
            ["sprites"] = AssetManager.GetAllSprites().AsHierarchicalDictionary()
        };

        [OnUpdate]
        private static void OnUpdate() {

            /*Variables["player.health"] = PlayerBridge.GetHealth();
            Variables["player.stamina"] = PlayerBridge.GetStamina();
            Variables["player.eitr"] = PlayerBridge.GetEitr();
            Variables["player.inventory.contents"] = PlayerBridge.GetInventoryContents();

            Variables["game.logo"] = //Managers.AssetManager.Assets.Logo.Value AssetManager.GetSprite("Logo");
            Variables["game.version"] = "ver. 0.221.12";

            //Generic Sprite
            Variables["assets.GS_Background"] = //Managers.AssetManager.Assets.GS_Background.Value AssetManager.GetSprite("GS_background");

            //Header Sprite
            Variables["assets.HS_Bag"] = //Managers.AssetManager.Assets.HS_Bag.Value AssetManager.GetSprite("");
            Variables["assets.HS_Background"] = Managers.AssetManager.Assets.HS_Background.Value;

            Variables["actions.template.destroy"] = new UnityEngine.Events.UnityAction(() => {  });
            Variables["actions.template.build"] = new UnityEngine.Events.UnityAction(() => { });

            //Font
            Variables["assets.F_crimson_regular"]       = Managers.AssetManager.Assets.CrimsonTextFont.Value;
            Variables["assets.F_crimson_bold"]          = Managers.AssetManager.Assets.CrimsonTextBoldFont.Value;
            Variables["assets.F_jetbrainsmono_regular"] = Managers.AssetManager.Assets.JetBrainsMonoFont.Value;

            //Workbench
            Variables["workbench.title"]                    = Localization.instance.Localize("$hud_crafting");
            Variables["workbench.selecteditem.name"]        = CraftingBridge.GetAvailableRecipes().Count > 0 ? ItemInfo.GatherInfoAboutItem(CraftingBridge.GetFirstAvailableRecipe().GetItemData()).GetName() : "No recipe found";
            Variables["workbench.selecteditem.description"] = CraftingBridge.GetAvailableRecipes().Count > 0 ? ItemInfo.GatherInfoAboutItem(CraftingBridge.GetFirstAvailableRecipe().GetItemData()).GetDescription() : "No recipe found";
            Variables["workbench.selecteditem.icon"]        = CraftingBridge.GetAvailableRecipes().Count > 0 ? CraftingBridge.GetFirstAvailableRecipe().GetIcon() : Managers.AssetManager.Assets.Missing.Value;
            Variables["workbench.availablerecipes"] = CraftingBridge.GetAvailableRecipes();
            Variables["workbench.availablerecipes.items"] = CraftingBridge.GetAvailableRecipes().AsItems();

            Variables["keybind.workbench.select"] = Managers.AssetManager.Assets.SB_KG_X.Value;
            Variables["keybind.workbench.back"] = Managers.AssetManager.Assets.SB_KG_Circle.Value;*/
        }

        /// <summary>
        /// Tries to get a value from the variables list based off of an identifiaction path - Example: "player.health". 
        /// If the value is not found, a predefined default value is returned instead.
        /// </summary>
        /// <typeparam name="T">Wanted return type of the variable</typeparam>
        /// <param name="identificationPath">Identification path of the variable. Example: "player.health"</param>
        /// <returns>Either the value associated with the identificaiton path or a default value assigned to the wanted return type.</returns>
        public static T GetVariableOrDefault<T>(string identificationPath) {
            if (identificationPath != null) {
                identificationPath = identificationPath.Replace("{", "");
                identificationPath = identificationPath.Replace("}", "");

                try { if (Variables.ContainsKey(identificationPath) && Variables[identificationPath].GetType() == typeof(T)) return (T)Variables[identificationPath]; }
                catch (System.NullReferenceException) { Managers.LogManager.LogError($"{typeof(T)} \"{identificationPath}\" not found in variable list!"); }
                catch (System.InvalidCastException) { Managers.LogManager.LogError($"Variable \"{identificationPath}\" is not of type \"{typeof(T)}\"!"); }
            }

            return typeof(T) switch {
                System.Type t when t == typeof(string) => (T)(object)("<Missing text " + identificationPath ?? "null" + ">"),                       //string
                System.Type t when t == typeof(Sprite) => (T)(object)AssetManager.GetSprite("fallback"), //Managers.AssetManager.Assets.Missing.Value,              //sprite
                System.Type t when t == typeof(TMPro.TMP_FontAsset) => (T)(object)AssetManager.GetFont("fallback"), //Managers.AssetManager.Assets.CrimsonTextFont.Value,     //font
                System.Type t when t == typeof(UnityEngine.Events.UnityAction) => (T)(object)new UnityEngine.Events.UnityAction(() => { Managers.LogManager.LogWarning("This action was not defined! => " + identificationPath ?? "null"); }),
                _ => default
            };
        }

        /// <summary>
        /// Tries to get a value from the variables list based off of an identifiaction path - Example: "player.health". 
        /// If the value is not found, a custom default value is returned instead.
        /// </summary>
        /// <typeparam name="T">Wanted return type of the variable</typeparam>
        /// <param name="identificationPath">Identification path of the variable. Example: "player.health"</param>
        /// <param name="customDefaultValue">custom default value that gets returned when the identifiaction path does not have any associated values.</param>
        /// <returns>Either the value associated with the identificaiton path or a default value assigned to the wanted return type.</returns>
        public static T GetVariableOrDefault<T>(string identificationPath, T customDefaultValue) {
            identificationPath = identificationPath.Replace("{", "");
            identificationPath = identificationPath.Replace("}", "");

            if (Variables.ContainsKey(identificationPath) && Variables[identificationPath].GetType() == typeof(T)) {
                return (T)Variables[identificationPath];
            }

            // If variable doesn't exist, return the type's default value.
            return customDefaultValue;
        }
    }
}
