using System;
using UnityEngine;
using EldenUI.Managers;
using System.Collections.Generic;

namespace EldenUI.UI {
    public class BossBarUIElement : UIElement {
        private Func<float> m_healthPercentageGetter;

        private ImageUIElement m_backgroundImage;
        private MaskUIElement m_backgroundMask;
        private ImageUIElement m_foregroundImage;
        private MaskUIElement m_foregroundMask;
        private ImageUIElement m_overlay1Image;

        public void Initialize(string name, Func<float> healthPercentageGetter) {
            base.Initialize();
            m_healthPercentageGetter = healthPercentageGetter;

            this.AddChildren(
                UIFactory.CreateMaskElement(out m_backgroundMask, AssetManager.Assets.BarForeground.Value.rect.size, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter).AddChildren(
                    UIFactory.CreateImage(out m_backgroundImage, AssetManager.Assets.BarForeground.Value, ImageType.Simple, AnchorPoints.LeftCenter, AnchorPoints.RightCenter)),
                UIFactory.CreateMaskElement(out m_foregroundMask, AssetManager.Assets.BarForeground.Value.rect.size, AnchorPoints.LeftCenter, AnchorPoints.LeftCenter).AddChildren(
                    UIFactory.CreateImage(out m_foregroundImage, AssetManager.Assets.BarForeground.Value, ImageType.Simple, new Vector2(0, 0.5f), new Vector2(1, 0.5f))),
                UIFactory.CreateImage(out m_overlay1Image, AssetManager.Assets.BarOverlayRight.Value, ImageType.Sliced, new Vector2(0, 0.5f), new Vector2(0, 0.5f)),
                UIFactory.CreateTextElement(out TextUIElement testTextElement, () => name, 32, TMPro.HorizontalAlignmentOptions.Left, TMPro.VerticalAlignmentOptions.Bottom, AnchorPoints.BottomLeft, AnchorPoints.BottomLeft, AnchorPoints.BottomLeft)
            );

            foreach (UIElement element in new List<UIElement> { m_backgroundMask, m_backgroundImage, m_foregroundMask, m_foregroundImage, m_overlay1Image }) {
                element.AnchorMin = AnchorPoints.LeftCenter;
                element.AnchorMax = AnchorPoints.LeftCenter;
                element.Pivot = AnchorPoints.LeftCenter;
                element.Position = Vector2.zero;
            }

            AnchorMin = AnchorPoints.Center;
            AnchorMax = AnchorPoints.Center;
            Position = Vector2.zero;
        }

        private void Update() {
            float barWidth = Screen.width / 2;

            Size = new Vector2(barWidth, 1);

            m_foregroundImage.SetColor(ConfigurationManager.Entries.HealthColor.Value);
            m_backgroundImage.SetColor(ConfigurationManager.Entries.ElementBackgroundColor.Value);
            m_backgroundMask.MaskRight = m_backgroundMask.Width - barWidth;
            m_foregroundMask.MaskRight = m_foregroundMask.Width - m_healthPercentageGetter() * barWidth;
            m_overlay1Image.Width = m_healthPercentageGetter() * barWidth;
            m_overlay1Image.Height = m_foregroundMask.Height;
        }
    }
}
