using System;
using UnityEngine;
using UnityEngine.UI;

using EldenUI.Bridges;
using EldenUI.Managers;
using EldenUI.UI;

namespace EldenUI {
    public class ResourceBar : MonoBehaviour {

        private RectTransform m_mainTransform;

        //Images
        private Image m_backgroundImage;
        private Image m_foregroundImage;
        private Image m_foreground_decorationImage;
        private Image m_overlay_LeftImage;

        //Transforms
        private RectTransform m_backgroundTransform;
        private RectTransform m_foregroundTransform;
        private RectTransform m_foregroundDecorationTransform;
        private RectTransform m_overlay_LeftTransform;

        //
        public Func<float> m_valueGetter;
        public Func<float> m_maxValueGetter;
        public Func<float> m_sizeMultiplierGetter;
        public Func<Color> m_colorGetter;

        public static ResourceBar CreateResourceBar(string name, GameObject parent, Func<Color> colorGetter, Func<float> valueGetter, Func<float> maxValueGetter, Func<float> sizeMultiplierGetter) {
            GameObject barObject = new GameObject(name);
            RectTransform barTransform = barObject.AddComponent<RectTransform>();
            ResourceBar resourceBar = barObject.AddComponent<ResourceBar>();

            barTransform.anchorMin = AnchorPoints.LeftCenter;
            barTransform.anchorMax = AnchorPoints.LeftCenter;
            barTransform.pivot = AnchorPoints.LeftCenter;
            barTransform.sizeDelta = Vector2.one;
            barTransform.SetParent(parent.transform);
            barTransform.anchoredPosition = Vector2.zero;

            resourceBar.m_valueGetter = valueGetter;
            resourceBar.m_maxValueGetter = maxValueGetter;
            resourceBar.m_sizeMultiplierGetter = sizeMultiplierGetter;
            resourceBar.m_colorGetter = colorGetter;
            resourceBar.m_mainTransform = barTransform;

            return resourceBar;
        }

        public static ResourceBar CreateHealthBar(GameObject parent) {
            try {
                return ResourceBar.CreateResourceBar(
                        name:"Health bar",
                        parent: parent,
                        colorGetter:          () => ConfigurationManager.Entries.HealthColor.Value,
                        valueGetter:          () => PlayerBridge.GetPlayer().GetHealth(),
                        maxValueGetter:       () => PlayerBridge.GetPlayer().GetMaxHealth(),
                        sizeMultiplierGetter: () => ConfigurationManager.Entries.HealthResourceBarSizePer100.Value
                    );
            }
            catch (System.Exception exception) {
                Debug.LogError("Failed to create a health bar. => " + exception);
                return null;
            }
        }

        public static ResourceBar CreateStaminaBar(GameObject parent) {
            try {
                return ResourceBar.CreateResourceBar(
                        name: "Stamina bar",
                        parent: parent,
                        colorGetter:          () => ConfigurationManager.Entries.StaminaColor.Value,
                        valueGetter:          () => PlayerBridge.GetPlayer().GetStamina(),
                        maxValueGetter:       () => PlayerBridge.GetPlayer().GetMaxStamina(),
                        sizeMultiplierGetter: () => ConfigurationManager.Entries.StaminaResourceBarSizePer100.Value
                    );
            }
            catch (System.Exception exception) {
                Debug.LogError("Failed to create a stamina bar. => " + exception);
                return null;
            }
        }

        public static ResourceBar CreateEitrBar(GameObject parent) {
            try {
                return ResourceBar.CreateResourceBar(
                        name: "Eitr bar",
                        parent: parent,
                        colorGetter:          () => ConfigurationManager.Entries.EitrColor.Value,
                        valueGetter:          () => PlayerBridge.GetPlayer().GetEitr(),
                        maxValueGetter:       () => PlayerBridge.GetPlayer().GetMaxEitr(),
                        sizeMultiplierGetter: () => ConfigurationManager.Entries.EitrResourceBarSizePer100.Value
                        );
            }
            catch (System.Exception exception) {
                Debug.LogError("Failed to create an eitr bar. => " + exception);
                return null;
            }
        }

        public void setOpacity(float value) {
            Color newColor = m_foreground_decorationImage.color;
            newColor.a = value;
            m_foreground_decorationImage.color = newColor;
        }

        private void Awake() {
            float barHeight = ConfigurationManager.Entries.ResourceBarHeight.Value;

            Sprite barSprite = AssetManager.Assets.BarForeground.Value;

            m_backgroundImage = CreateImageObject("Background", this.gameObject, Vector2.zero, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, new Vector2(0, barHeight));
            m_foregroundImage = CreateImageObject("Foreground", this.gameObject, Vector2.zero, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, new Vector2(0, barHeight));
            m_overlay_LeftImage = CreateImageObject("Overlay left", this.gameObject, Vector2.zero, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, new Vector2(barHeight, barHeight));
            m_foreground_decorationImage = CreateImageObject("Foreground decoration", this.gameObject, Vector2.zero, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter, new Vector2(barHeight, barHeight));

            m_backgroundImage.color = ConfigurationManager.Entries.ElementBackgroundColor.Value;

            m_backgroundImage.sprite = AssetManager.Assets.BarForeground.Value;//(Sprite)EldenUI_Plugin.runtimeAssets["sprites/bar_foreground.png"];
            m_backgroundImage.type = Image.Type.Tiled;
            m_foregroundImage.sprite = AssetManager.Assets.BarForeground.Value;//(Sprite)EldenUI_Plugin.runtimeAssets["sprites/bar_foreground.png"];
            m_foregroundImage.type = Image.Type.Tiled;

            m_foreground_decorationImage.sprite = AssetManager.Assets.BarOverlayRight.Value;//(Sprite)EldenUI_Plugin.runtimeAssets["sprites/bar_foreground_right_edge.png"];
            m_foreground_decorationImage.type = Image.Type.Sliced;

            m_overlay_LeftImage.sprite = AssetManager.Assets.BarOverlayLeft.Value;//(Sprite)EldenUI_Plugin.runtimeAssets["sprites/bar_overlay_left_edge.png"];
            m_overlay_LeftImage.color = ConfigurationManager.Entries.ElementForegroundColor.Value;
            m_overlay_LeftImage.type = Image.Type.Sliced;

            m_backgroundTransform = m_backgroundImage.GetComponent<RectTransform>();
            m_foregroundTransform = m_foregroundImage.GetComponent<RectTransform>();
            m_foregroundDecorationTransform = m_foreground_decorationImage.GetComponent<RectTransform>();
            m_overlay_LeftTransform = m_overlay_LeftImage.GetComponent<RectTransform>();

            //
        }

        private void Update() {
            if (PlayerBridge.GetPlayer() == null) {
                return;
            }

            float sizeMultiplier = m_sizeMultiplierGetter();
            float value = m_valueGetter();
            float valueMax = m_maxValueGetter();

            this.SetValue(value * sizeMultiplier, valueMax * sizeMultiplier);
            this.SetColor(m_colorGetter());
        }

        public RectTransform GetTransform() {
            return m_mainTransform;
        }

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

        protected void SetColor(Color color) {
            m_foregroundImage.color = color;
        }

        protected void SetValue(float currentValue, float maxValue) {
            float barHeight = ConfigurationManager.Entries.ResourceBarHeight.Value;

            m_mainTransform.sizeDelta = new Vector2(maxValue, barHeight);
            m_backgroundTransform.sizeDelta = new Vector2(maxValue, barHeight);
            m_foregroundTransform.sizeDelta = new Vector2(currentValue, barHeight);
            m_overlay_LeftTransform.sizeDelta = new Vector2(maxValue, barHeight);

            m_foregroundDecorationTransform.sizeDelta = new Vector2(currentValue, barHeight);
        }
    }
}
