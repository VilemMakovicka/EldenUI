using System.IO;
using UnityEngine;
using BepInEx;
using BepInEx.Configuration;
using EldenUI.Attributes;

namespace EldenUI.Managers {
    class ConfigurationManager {
        private static ConfigFile m_configurationFile;

        public static class Entries {
            //General
            public static ConfigEntry<Color> UnimportantTextColor;
            public static ConfigEntry<Color> ElementBackgroundColor;
            public static ConfigEntry<Color> ElementForegroundColor;
            public static ConfigEntry<Color> DepletedColor;

            //Main menu
            public static ConfigEntry<float> MainMenu_Whole_YOffset;
            public static ConfigEntry<float> MainMenu_Logo_XOffset;

            //In game - guardian power
            public static ConfigEntry<float> GuardianPowerMargin;
            public static ConfigEntry<float> GuardianPowerSize;
            
            //In game - resource bars
            public static ConfigEntry<float> ResourceBarHeight;
            public static ConfigEntry<float> ResourceBarMargin;
            public static ConfigEntry<Color> StaminaColor;
            public static ConfigEntry<float> StaminaResourceBarSizePer100;
            public static ConfigEntry<Color> HealthColor;
            public static ConfigEntry<float> HealthResourceBarSizePer100;
            public static ConfigEntry<Color> EitrColor;
            public static ConfigEntry<float> EitrResourceBarSizePer100;
        }

        [OnAwake]
        public static void Initialize() {
            Reload();
        }

        public static void Reload() {
            m_configurationFile = new ConfigFile(Path.Combine(Paths.ConfigPath, "EldenUI.cfg"), true);

            //General
            Entries.UnimportantTextColor = m_configurationFile.Bind(
                section: "General", 
                key: "Unimportant text color", 
                defaultValue: new Color(0.75f, 0.75f, 0.75f, 1.0f), 
                description: "Color of secondary texts like the game version number");

            Entries.ElementBackgroundColor = m_configurationFile.Bind(
                section: "General",
                key: "Element background color",
                defaultValue: new Color(0.2f, 0.2f, 0.2f, 1.0f),
                description: "Background color of any elements that do not have their own background color");

            Entries.ElementForegroundColor = m_configurationFile.Bind(
                section: "General",
                key: "Element foreground color",
                defaultValue: new Color(0.85f, 0.8f, 0.6f, 1.0f),
                description: "Foreground color of any elements that do not have their own foreground color");

            Entries.HealthColor = m_configurationFile.Bind(
                section: "General",
                key: "Health color",
                defaultValue: new Color(0.45f, 0.0f, 0.0f, 1.0f),
                description: "Color representing health in all elements");

            Entries.StaminaColor = m_configurationFile.Bind(
                section: "General",
                key: "Stamina color",
                defaultValue: new Color(0.0f, 0.35f, 0.0f, 1.0f),
                description: "Color representing stamina in all elements");

            Entries.EitrColor = m_configurationFile.Bind(
                section: "General",
                key: "Eitr color",
                defaultValue: new Color(0.0f, 0.3f, 0.5f, 1.0f),
                description: "Color representing eitr in all elements");

            Entries.DepletedColor = m_configurationFile.Bind(
                section: "General",
                key: "Depleted color",
                defaultValue: new Color(1.0f, 1.0f, 0.0f, 1.0f),
                description: "Color representing a resource that was freshly depleted (delayed yellow bar)");

            //Main menu
            Entries.MainMenu_Whole_YOffset = m_configurationFile.Bind(
                section: "Main menu",
                key: "Vertical offset",
                defaultValue: -80.0f,
                description: "Offsets the entire main menu vertically");

            Entries.MainMenu_Logo_XOffset = m_configurationFile.Bind(
                section: "Main menu",
                key: "Logo horizontal offset",
                defaultValue: -15.0f,
                description: "Offsets the logo horizontally");

            //In game - guardian power
            Entries.GuardianPowerMargin = m_configurationFile.Bind(
                section: "In game - guardian power",
                key: "Guardian power margin",
                defaultValue: 20.0f,
                description: "Margin around the guardian power icon");

            Entries.GuardianPowerSize = m_configurationFile.Bind(
                section: "In game - guardian power",
                key: "Guardian power size",
                defaultValue: 100.0f,
                description: "Size of Guardian power icon");

            //In game - resource bars

            Entries.ResourceBarHeight = m_configurationFile.Bind(
                section: "In game - resource bars",
                key: "Resource bar height",
                defaultValue: 15.0f,
                description: "Height of all resource bars of the player (health, stamina, eitr...)");

            Entries.ResourceBarMargin = m_configurationFile.Bind(
                section: "In game - resource bars",
                key: "Resource bar margin",
                defaultValue: 5.0f,
                description: "Margin in between individual resource bars");

            Entries.HealthResourceBarSizePer100 = m_configurationFile.Bind(
                section: "In game - resource bars",
                key: "Health size per 100 units",
                defaultValue: 4.0f,
                description: "Health bar size in relative units per 100 health (if you have 100 health, the bar will be this value long in relative units - I cannot determine how many pixels that will be as there is a UI size slider in the settings which change the relative unit size)");

            Entries.StaminaResourceBarSizePer100 = m_configurationFile.Bind(
                section: "In game - resource bars",
                key: "Stamina size per 100 units",
                defaultValue: 4.0f,
                description: "Stamina bar size in relative units per 100 stamina (if you have 100 stamina, the bar will be this value long in relative units - I cannot determine how many pixels that will be as there is a UI size slider in the settings which change the relative unit size)");

            Entries.EitrResourceBarSizePer100 = m_configurationFile.Bind(
                section: "In game - resource bars",
                key: "Eitr size per 100 units",
                defaultValue: 4.0f,
                description: "Eitr bar size in relative units per 100 eitr (if you have 100 eitr, the bar will be this value long in relative units - I cannot determine how many pixels that will be as there is a UI size slider in the settings which change the relative unit size)");
        }
    }
}
