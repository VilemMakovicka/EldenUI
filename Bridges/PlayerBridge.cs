using System.Collections.Generic;

namespace EldenUI.Bridges {
    /// <summary>
    /// This class acts as a bridge between the mod and all the player variables like health, stamina, eitr etc...
    /// </summary>
    public static class PlayerBridge {
        /// <returns>Player's player component</returns>
        public static Player GetPlayer() {
            return Player.m_localPlayer;
        }
        /// <returns>Player's maximum eitr amount</returns>
        public static float GetMaxEitr() {
            if (GetPlayer() == null || SceneBridge.CurrentScene != Scenes.Game) {
                return 0;
            }
            return GetPlayer().GetMaxEitr();
        }
        /// <returns>Player's current eitr amount</returns>
        public static float GetEitr() {
            if (GetPlayer() == null || SceneBridge.CurrentScene != Scenes.Game) {
                return 0;
            }
            return GetPlayer().GetEitr();
        }
        /// <returns>Player's maximum health amount</returns>
        public static float GetMaxHealth() {
            if (GetPlayer() == null || SceneBridge.CurrentScene != Scenes.Game) {
                return 0;
            }
            return GetPlayer().GetMaxHealth();
        }
        /// <returns>Player's health amount</returns>
        public static float GetHealth() {
            if(GetPlayer() == null || SceneBridge.CurrentScene != Scenes.Game) {
                return 0;
            }
            return GetPlayer().GetHealth();
        }
        /// <returns>Player's maximum health amount</returns>
        public static float GetMaxStamina() {
            if (GetPlayer() == null || SceneBridge.CurrentScene != Scenes.Game) {
                return 0;
            }
            return GetPlayer().GetMaxStamina();
        }
        /// <returns>Player's maximum health amount</returns>
        public static float GetStamina() {
            if (GetPlayer() == null || SceneBridge.CurrentScene != Scenes.Game) {
                return 0;
            }
            return GetPlayer().GetStamina();
        }
        /// <returns>Player's player status effects</returns>
        public static List<StatusEffect> GetStatusEffects() {
            return GetPlayer().GetSEMan().GetStatusEffects();
        }
        /// <returns>Player's guardian power name</returns>
        public static string GetGuardianPowerName() {
            return GetPlayer().GetGuardianPowerName();
        }
        /// <returns>Player's guardian power type</returns>
        public static GuardianType GetGuardianType() {
            switch(GetGuardianPowerName()) {
                case "GP_Eikthyr":
                    return GuardianType.Eikthyr;
                case "GP_TheElder":
                    return GuardianType.Elder;
                case "GP_Bonemass":
                    return GuardianType.Bonemass;
                case "GP_Moder":
                    return GuardianType.Moder;
                case "GP_Yagluth":
                    return GuardianType.Yagluth;
                case "GP_Queen":
                    return GuardianType.Queen;
                case "GP_Fader":
                    return GuardianType.Fader;
                default:
                    return GuardianType.None;
            };
        }

        public static CraftingStation GetCurrentCraftingStation() {
            if (SceneBridge.CurrentScene != Scenes.Game) {
                return null;
            }
            return GetPlayer().GetCurrentCraftingStation();
        }

        public static Inventory GetInventory() {
            if (SceneBridge.CurrentScene != Scenes.Game) {
                return null;
            }
            return GetPlayer().GetInventory();
        }

        public static List<ItemDrop.ItemData> GetInventoryContents() {
            if (SceneBridge.CurrentScene != Scenes.Game) {
                return new List<ItemDrop.ItemData>();
            }
            return GetInventory().GetAllItems();
        }
    }
}
