using System;
using UnityEngine;
using System.Collections.Generic;
using EldenUI.Bridges;
using EldenUI.Bridges.Items;
using EldenUI.Managers;
using UnityEngine.Events;
using TMPro;

namespace EldenUI.Templates {
    public static class TemplateVariables {
        /// <summary>
        /// Variable containing all variables accessible to templates during runtime. All variables are accessible using simple id path strings such as "fonts.fallback". Possible variables can be shown during runtime using the command "eldenui variables"
        /// </summary>
        public static HierarchicalDictionary Variables = new HierarchicalDictionary {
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
            }

            return Variables.GetValueOrDefault(identificationPath, typeof(T) switch {
                Type t when t == typeof(string)        => (T)(object)$"?{identificationPath ?? "null" }?",
                Type t when t == typeof(Sprite)        => (T)Variables["sprites.fallback"],
                Type t when t == typeof(TMP_FontAsset) => (T)Variables["fonts.fallback"],
                Type t when t == typeof(UnityAction)   => (T)(object)new UnityAction(() => { 
                    LogManager.LogWarning("This action was not defined! => " + identificationPath ?? "null"); 
                }),
                _ => default
            });
        }
    }
}
