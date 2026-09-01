using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using System.Reflection;
using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using EldenUI.UI;
using EldenUI.Managers;
using EldenUI.Attributes;

namespace EldenUI
{
    [BepInPlugin("VilemMakovicka.EldenUI", "EldenUI", "0.0.0")]
    [BepInProcess("valheim.exe")]
    public class EldenUI_Plugin : BaseUnityPlugin {
        private readonly Harmony harmony = new Harmony("VilemMakovicka.EldenUI");

        private static List<MethodInfo> s_updateMethods;
        private static List<MethodInfo> s_awakeMethods;
        private static List<MethodInfo> s_bossChangeMethods;

        public static event System.Action OnAwake;
        public static event System.Action OnUpdate;

        private void Awake() {
            LogManager.Initialize(Logger);

            harmony.PatchAll();

            s_updateMethods = Assembly.GetExecutingAssembly()
                .GetTypes()
                .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                .Where(m => m.GetCustomAttribute<OnUpdateAttribute>() != null)
                .ToList();

            s_awakeMethods = Assembly.GetExecutingAssembly()
                .GetTypes()
                .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                .Where(m => m.GetCustomAttribute<OnAwakeAttribute>() != null)
                .ToList();

            s_bossChangeMethods = Assembly.GetExecutingAssembly()
               .GetTypes()
               .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
               .Where(m => m.GetCustomAttribute<OnActiveBossChangedAttribute>() != null)
               .ToList();

            foreach (var method in s_awakeMethods)
                method.Invoke(null, null);
        }

        public static void SubscribeUpdate(System.Action listener) {
            OnUpdate += listener;
        }

        public static void UnsubscribeUpdate(System.Action listener) {
            OnUpdate += listener;
        }

        Character lastFrameBoss;
        private void Update() {
            OnUpdate?.Invoke();

            foreach (var method in s_updateMethods) {
                method.Invoke(null, null);
            }

            try {
                if (EnemyHud.instance != null) {
                    Character currentBoss = EnemyHud.instance.GetActiveBoss();
                    if (lastFrameBoss == null || lastFrameBoss != currentBoss) {
                        foreach (var method in s_bossChangeMethods) {
                            method.Invoke(null, new object[] { currentBoss });
                        }
                        lastFrameBoss = currentBoss;
                    }
                }
            }
            catch {
                LogManager.LogError("Failed to call events listening to Boss information");
            }
        }

        [OnActiveBossChanged]
        private static void bossUIUpdate(Character boss) {
            if (boss == null) return;
            UIFactory.CreateBossBar(out BossBarUIElement asfhsdnglnsgjnlkdjn, boss.GetHoverName(), () => boss.GetHealthPercentage());
        }

        [OnSceneChanged]
        private static void AlterMainMenuGUI(Scene scene) {
            if(scene.name != SceneNames.MainMenu) return;

            Managers.UIManager.DisableVanillaHUD();
            //Templates.TemplateManager.BuildTemplate("Template.MainMenu.xml");
            Templates.TemplateManager.BuildTemplate("Workbench.xml");
        }

        [OnSceneChanged]
        private static void AlterGameGUI(Scene scene) {
            if (scene.name != SceneNames.Game) return;

            Managers.UIManager.DisableVanillaHUD();
            Templates.TemplateManager.BuildTemplate("Game.xml");

            /*
            GameObject HudRootElement = UIManager.GetRootObject();
            HudRootElement.transform.Find("crosshair").gameObject.SetActive(false);

            GameObject TopLeftRootElement = new GameObject("Top left");
            RectTransform TopLeftRootElementRectTransform = TopLeftRootElement.AddComponent<RectTransform>();
            TopLeftRootElementRectTransform.transform.SetParent(HudRootElement.transform);
            TopLeftRootElementRectTransform.anchorMin = new Vector2(0.0f, 0.0f);
            TopLeftRootElementRectTransform.anchorMax = new Vector2(1.0f, 1.0f);
            TopLeftRootElementRectTransform.pivot = new Vector2(0.5f, 0.5f);
            TopLeftRootElementRectTransform.anchoredPosition = new Vector2(0.0f, 0.0f);
            TopLeftRootElementRectTransform.offsetMin = new Vector2(0.0f, 0.0f);
            TopLeftRootElementRectTransform.offsetMax = new Vector2(0.0f, 0.0f);

            
            GameObject mapObject = GameObject.Find("MiniMap").transform.Find("large").gameObject;
            RectTransform mapTransform = mapObject.GetComponent<RectTransform>();
            mapTransform.offsetMax = Vector2.zero;
            mapTransform.offsetMin = Vector2.zero;

            GameObject mapTextureObject = mapObject.transform.Find("map").gameObject;
            RectTransform mapTextureTransform = mapObject.GetComponent<RectTransform>();
            mapTextureTransform.offsetMin = Vector2.zero;
            mapTextureTransform.offsetMax = Vector2.zero;
            
            mapTransform.SetAsLastSibling();

            PlayerResourceBarList.Create(TopLeftRootElement);*/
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
