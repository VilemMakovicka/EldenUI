using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using System.Reflection;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EldenUI.Managers;
using EldenUI.Attributes;
using EldenUI.Events;

namespace EldenUI
{
    [BepInPlugin("VilemMakovicka.EldenUI", "EldenUI", "0.0.0")]
    [BepInProcess("valheim.exe")]
    public class EldenUI_Plugin : BaseUnityPlugin {
        private readonly Harmony harmony = new Harmony("VilemMakovicka.EldenUI");

        private void Awake() {
            LogManager.Initialize(Logger);

            harmony.PatchAll();

            EventManager.SceneChanged.RegisterMethods(GetStaticMethodsByAttribute<OnSceneChangedAttribute>());
            EventManager.Update.RegisterMethods(GetStaticMethodsByAttribute<OnUpdateAttribute>());
            EventManager.Awake.RegisterMethods(GetStaticMethodsByAttribute<OnAwakeAttribute>());

            try {
                EventManager.Awake.Trigger();
            } catch (Exception ex) {
                LogManager.LogError($"Error trying to trigger all awake methods! => {ex.Message}");
            }
        }

        private List<MethodInfo> GetStaticMethodsByAttribute<T>() where T : Attribute {
            return Assembly.GetExecutingAssembly()
                .GetTypes()
                .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                .Where(m => m.GetCustomAttribute<T>() != null)
                .ToList();
        }

        private void Update() {
            EventManager.Update.Trigger();
        }

        [OnSceneChanged]
        private static void AlterMainMenuGUI(string sceneName) {
            if(sceneName != SceneNames.MainMenu) return;

            UIManager.DisableVanillaHUD();
            Templates.TemplateManager.BuildTemplate("Workbench.xml");
        }

        [OnSceneChanged]
        private static void AlterGameGUI(string sceneName) {
            if (sceneName != SceneNames.Game) return;

            UIManager.DisableVanillaHUD();
            Templates.TemplateManager.BuildTemplate("Game.xml");
        }

        [HarmonyPatch(typeof(Hud), "UpdateGuardianPower")]
        class UpdateGuardianPower_Patch {
            static bool Prefix(
                Hud __instance,
                Player player,
                ref GameObject ___m_gpRoot,
                ref Image ___m_gpIcon,
                ref TextMeshProUGUI ___m_gpName,
                ref TextMeshProUGUI ___m_gpCooldown,
                ref Color ___s_colorRedBlueZeroAlpha
            ) {
                player.GetGuardianPowerHUD(out var se, out var cooldown);

                if ((bool)se) {
                    if (!___m_gpRoot.gameObject.activeSelf) {
                        ___m_gpRoot.gameObject.SetActive(true);
                    }

                    ___m_gpIcon.sprite = se.m_icon;
                    ___m_gpIcon.color = (cooldown <= 0f) ? Color.green : ___s_colorRedBlueZeroAlpha;
                    ___m_gpName.text = "Power: " + Localization.instance.Localize(se.m_name);

                    if (cooldown > 0f) {
                        ___m_gpCooldown.text = StatusEffect.GetTimeString(cooldown) + " remaining";
                    }
                    else {
                        ___m_gpCooldown.text = "READY TO SHRED!";
                    }
                }
                else if (___m_gpRoot.gameObject.activeSelf) {
                    ___m_gpRoot.gameObject.SetActive(false);
                }

                return false;
            }
        }
    }
}

//      A ___ A
//    /         \
//   |  O     O  |
//    \    w    /
//    # KOCICKA #
