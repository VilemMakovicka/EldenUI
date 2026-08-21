using System.Collections.Generic;
using EldenUI.Attributes;
using EldenUI.Bridges;

namespace EldenUI.Templates {
    public static class TemplateVariables {
        public static Dictionary<string, object> Variables { get; private set; } = new Dictionary<string, object>();

        [OnUpdate]
        private static void OnUpdate() {
            Variables["player.health"] = PlayerBridge.GetHealth();
            Variables["player.stamina"] = PlayerBridge.GetStamina();
            Variables["player.eitr"] = PlayerBridge.GetEitr();
            Variables["game.logo"] = Managers.AssetManager.Assets.Logo.Value;
        }

        /// <summary>
        /// Tries to get a value from the variables list based off of an identifiaction path - Example: "player.health". 
        /// If the value is not found, a predefined default value is returned instead.
        /// </summary>
        /// <typeparam name="T">Wanted return type of the variable</typeparam>
        /// <param name="identificationPath">Identification path of the variable. Example: "player.health"</param>
        /// <returns>Either the value associated with the identificaiton path or a default value assigned to the wanted return type.</returns>
        public static T GetVariableOrDefault<T>(string identificationPath) {
            identificationPath = identificationPath.Replace("{", "");
            identificationPath = identificationPath.Replace("}", "");

            if (Variables.ContainsKey(identificationPath) && Variables[identificationPath].GetType() == typeof(T)) {
                return (T)Variables[identificationPath];
            }

            // If variable doesn't exist, return the type's default value.
            return typeof(T) switch {
                System.Type t when t == typeof(string) => (T)(object)identificationPath,
                System.Type t when t == typeof(UnityEngine.Sprite) => (T)(object)Managers.AssetManager.Assets.Missing.Value,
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

            if (Variables.ContainsKey(identificationPath) && Variables[identificationPath].GetType() is T) {
                return (T)Variables[identificationPath];
            }

            // If variable doesn't exist, return the type's default value.
            return customDefaultValue;
        }
    }
}
