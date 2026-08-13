using System;
using UnityEngine;
using EldenUI.Managers;
using System.Collections.Generic;

namespace EldenUI.UI {
    public class ResourceBarUIElement : UIElement {
        private Func<Color> m_resourceColorGetter;
        private Func<float> m_resrouceAmountGetter;
        private Func<float> m_maxAmountGetter;
        private Func<float> m_sizePer100Getter;

        private ImageUIElement m_backgroundImage;
        private MaskUIElement m_backgroundMask;
        private ImageUIElement m_foregroundImage;
        private MaskUIElement m_foregroundMask;
        private ImageUIElement m_overlay1Image;

        public void Initialize(Func<Color> resourceColorGetter, Func<float> resourceAmountGetter, Func<float> maximumAmountGetter, Func<float> sizePer100Getter) {
            base.Initialize();
            LogManager.LogWarning("Initializing resource bar...");

            m_resourceColorGetter = resourceColorGetter;
            m_resrouceAmountGetter = resourceAmountGetter;
            m_maxAmountGetter = maximumAmountGetter;
            m_sizePer100Getter = sizePer100Getter;

            this.AddChildren(
                UIFactory.CreateMaskElement(out m_backgroundMask, AssetManager.Assets.BarForeground.Value.rect.size, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter).AddChildren(
                    UIFactory.CreateImage(out m_backgroundImage, AssetManager.Assets.BarForeground.Value, ImageType.Simple, AnchorPoints.LeftCenter, AnchorPoints.RightCenter)),
                UIFactory.CreateMaskElement(out m_foregroundMask, AssetManager.Assets.BarForeground.Value.rect.size, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter).AddChildren(
                    UIFactory.CreateImage(out m_foregroundImage, AssetManager.Assets.BarForeground.Value, ImageType.Simple, new Vector2(0, 0.5f), new Vector2(1, 0.5f))),
                UIFactory.CreateImage(out m_overlay1Image, AssetManager.Assets.BarOverlayRight.Value, ImageType.Sliced, new Vector2(0, 0.5f), new Vector2(0, 0.5f))
            );

            foreach(UIElement element in new List<UIElement> { m_backgroundMask, m_backgroundImage, m_foregroundMask, m_foregroundImage, m_overlay1Image }) {
                element.AnchorMin = AnchorPoints.LeftCenter;
                element.AnchorMax = AnchorPoints.LeftCenter;
                element.Pivot = AnchorPoints.LeftCenter;
                element.Position = Vector2.zero;
            }
        }

        private void Update() {
            try {
                m_foregroundImage.SetColor(m_resourceColorGetter());
                m_backgroundImage.SetColor(ConfigurationManager.Entries.ElementBackgroundColor.Value);
                m_backgroundMask.MaskRight = m_backgroundMask.Width - m_maxAmountGetter() * m_sizePer100Getter();
                m_foregroundMask.MaskRight = m_foregroundMask.Width - m_resrouceAmountGetter() * m_sizePer100Getter();
                m_overlay1Image.Width = m_resrouceAmountGetter() * m_sizePer100Getter();
                m_overlay1Image.Height = m_foregroundMask.Height;
            }
            catch {
                //LogManager.LogError("Failed to update resource bar");
            }
        }
    }
}
