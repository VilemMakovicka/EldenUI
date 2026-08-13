using System.Collections.Generic;

namespace EldenUI.Bridges {
    public static class PlayerBridge {
        /// <returns>Player's player component</returns>
        public static Player GetPlayer() {
            return Player.m_localPlayer;
        }
        /// <returns>Player's maximum eitr amount</returns>
        public static float GetMaxEitr() {
            return GetPlayer().GetMaxEitr();
        }
        /// <returns>Player's current eitr amount</returns>
        public static float GetEitr() {
            return GetPlayer().GetEitr();
        }
        /// <returns>Player's maximum health amount</returns>
        public static float GetMaxHealth() {
            return GetPlayer().GetMaxHealth();
        }
        /// <returns>Player's maximum health amount</returns>
        public static float GetHealth() {
            return GetPlayer().GetHealth();
        }
        /// <returns>Player's maximum health amount</returns>
        public static float GetMaxStamina() {
            return GetPlayer().GetMaxStamina();
        }
        /// <returns>Player's maximum health amount</returns>
        public static float GetStamina() {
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
                    return EldenUI.GuardianType.Eikthyr;
                case "GP_TheElder":
                    return EldenUI.GuardianType.Elder;
                case "GP_Bonemass":
                    return EldenUI.GuardianType.Bonemass;
                case "GP_Moder":
                    return EldenUI.GuardianType.Moder;
                case "GP_Yagluth":
                    return EldenUI.GuardianType.Yagluth;
                case "GP_Queen":
                    return EldenUI.GuardianType.Queen;
                case "GP_Fader":
                    return EldenUI.GuardianType.Fader;
                default:
                    return EldenUI.GuardianType.None;
            };
        }
    }
}
