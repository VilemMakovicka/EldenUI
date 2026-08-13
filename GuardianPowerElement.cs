using System;
using UnityEngine;
using UnityEngine.UI;
using EldenUI.Bridges;
using EldenUI.Managers;

namespace EldenUI {
    public class GuardianPowerElement : MonoBehaviour {
        private Image m_GuardianIconImage;
        public RectTransform m_transform;
        public Image m_backgroundImage;
        public Image m_frameImage;
        public RectTransform m_iconTransform;

        private static Func<float> m_guardianPowerSizeGetter;
        private static Func<float> m_guardianPowerMarginGetter;
        private static Func<Color> m_backgroundColorGetter;
        private static Func<Color> m_foregroundColorGetter;

        public static GuardianPowerElement Create(GameObject parent) {
            GameObject GuardianPowerObject = new GameObject("Guardian power");
            GuardianPowerElement guardianPowerElement = GuardianPowerObject.AddComponent<GuardianPowerElement>();
            guardianPowerElement.m_transform = GuardianPowerObject.AddComponent<RectTransform>();
            guardianPowerElement.m_transform.SetParent(parent.transform);
            guardianPowerElement.m_transform.anchorMin = new Vector2(0, 1);
            guardianPowerElement.m_transform.anchorMax = new Vector2(0, 1);
            guardianPowerElement.m_transform.pivot = new Vector2(0, 1);

            m_guardianPowerSizeGetter = () => ConfigurationManager.Entries.GuardianPowerSize.Value;
            m_guardianPowerMarginGetter = () => ConfigurationManager.Entries.GuardianPowerMargin.Value;
            m_foregroundColorGetter = () => ConfigurationManager.Entries.ElementForegroundColor.Value;
            m_backgroundColorGetter = () => ConfigurationManager.Entries.ElementBackgroundColor.Value;

            guardianPowerElement.m_backgroundImage = guardianPowerElement.CreateImageObject("Background image", GuardianPowerObject, Vector2.zero, Vector2.zero, Vector2.one, AnchorPoints.Center, Vector2.zero);
            RectTransform backgroundTransform = guardianPowerElement.m_backgroundImage.GetComponent<RectTransform>();
            backgroundTransform.anchorMin = Vector2.zero;
            backgroundTransform.anchorMax = Vector2.one;
            guardianPowerElement.m_backgroundImage.sprite = AssetManager.Assets.GuardianPowerBackground.Value;//(Sprite)EldenUI_Plugin.runtimeAssets["sprites/guardian_power_background.png"];
            Image iconImage = guardianPowerElement.CreateImageObject("Icon image", GuardianPowerObject, Vector2.zero, AnchorPoints.Center, AnchorPoints.Center, AnchorPoints.Center, Vector2.zero);
            guardianPowerElement.m_backgroundImage.type = Image.Type.Sliced;

            guardianPowerElement.m_frameImage = guardianPowerElement.CreateImageObject("Overlay image", GuardianPowerObject, Vector2.zero, Vector2.zero, Vector2.one, AnchorPoints.Center, Vector2.zero);
            RectTransform overlayTransform = guardianPowerElement.m_backgroundImage.GetComponent<RectTransform>();
            overlayTransform.anchorMin = Vector2.zero;
            overlayTransform.anchorMax = Vector2.one;
            guardianPowerElement.m_frameImage.sprite = AssetManager.Assets.GuardianPowerOverlay.Value;
            guardianPowerElement.m_frameImage.type = Image.Type.Sliced;

            guardianPowerElement.m_GuardianIconImage = iconImage;
            guardianPowerElement.m_iconTransform = iconImage.GetComponent<RectTransform>();

            return guardianPowerElement;
        }

        private void Update() {
            if (PlayerBridge.GetPlayer() == null) {
                return;
            }

            try {
                PlayerBridge.GetPlayer().GetGuardianPowerHUD(out var guardianPower, out var cooldown);
                m_GuardianIconImage.sprite = AssetManager.GetCurrentGuardianIcon();

                m_transform.sizeDelta = Vector2.one * m_guardianPowerSizeGetter();
                m_transform.anchoredPosition = new Vector2(m_guardianPowerMarginGetter(), -m_guardianPowerMarginGetter());
                m_backgroundImage.color = m_backgroundColorGetter();
                m_frameImage.color = m_foregroundColorGetter();
                m_iconTransform.sizeDelta = Vector2.one * m_guardianPowerSizeGetter() * 0.8f;
            }
            catch (Exception exception) {
                LogManager.LogError($"Failed to update guardian power element! => {exception}");
            }
        }

        // TODO: create a class for generating UI elements so I don't have to copy this over like a dumbass
        private Image CreateImageObject(string name, GameObject parent, Vector2 anchoredPosition, Vector2 anchorMinPoint, Vector2 anchorMaxPoint, Vector2 pivotPoint, Vector2 size) {
            GameObject imageObject = new GameObject(name);
            RectTransform imageTransform = imageObject.AddComponent<RectTransform>();
            imageTransform.SetParent(parent.transform);
            imageTransform.anchorMin = anchorMinPoint;
            imageTransform.anchorMax = anchorMaxPoint;
            imageTransform.pivot = pivotPoint;
            imageTransform.sizeDelta = size;
            imageTransform.anchoredPosition = anchoredPosition;
            Image image = imageObject.AddComponent<Image>();
            return image;
        }
    }
}
