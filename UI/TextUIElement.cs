using System;
using UnityEngine;
using EldenUI.Managers;
using TMPro;

namespace EldenUI.UI {
    public class TextUIElement : UIElement {
        private TextMeshProUGUI m_textComponent;
        private Func<string> m_textGetter;

        public void Initialize(Func<string> textGetter, float fontSize, HorizontalAlignmentOptions horizontalAlignment, VerticalAlignmentOptions verticalAlignment, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot) {
            base.Initialize();

            m_textGetter = textGetter;

            m_textComponent = gameObject.AddComponent<TextMeshProUGUI>();
            m_textComponent.text = m_textGetter();
            m_textComponent.font = AssetManager.Assets.CrimsonTextFont.Value;
            //m_textComponent.color = ConfigurationManager.Entries.ElementForegroundColor.Value;
            m_textComponent.fontSize = fontSize;

            m_textComponent.horizontalAlignment = horizontalAlignment;
            m_textComponent.verticalAlignment = verticalAlignment;
            AnchorMin = anchorMin;
            AnchorMax = anchorMax;
            Pivot = pivot;
        }

        private void Update() {
            m_textComponent.text = m_textGetter();
        }
    }
}
