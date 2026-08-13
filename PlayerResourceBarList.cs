using UnityEngine;

using EldenUI.Bridges;
using EldenUI.Managers;
using EldenUI.UI;

namespace EldenUI {
    public class PlayerResourceBarList : MonoBehaviour {
        public ResourceBar m_healthBar;
        public ResourceBar m_staminaBar;
        public ResourceBar m_eitrBar;
        public GuardianPowerElement m_guardianPowerElement;
        public RectTransform m_listTransform;

        ResourceBarUIElement _healthBar_;
        ResourceBarUIElement _staminaBar_;
        ResourceBarUIElement _eitrBar_;

        public static PlayerResourceBarList Create(GameObject parent) {
            float barMargin = ConfigurationManager.Entries.ResourceBarMargin.Value;
            float barHeight = ConfigurationManager.Entries.ResourceBarHeight.Value;
            float guardianMargin = ConfigurationManager.Entries.GuardianPowerMargin.Value;
            float guardianSize = ConfigurationManager.Entries.GuardianPowerSize.Value;


            GameObject listObject = new GameObject("Player resource bar list");
            PlayerResourceBarList barList = listObject.AddComponent<PlayerResourceBarList>();




            barList.m_listTransform = listObject.AddComponent<RectTransform>();
            barList.m_listTransform.SetParent(parent.transform);
            barList.m_listTransform.anchorMin = AnchorPoints.TopLeft;
            barList.m_listTransform.anchorMax = AnchorPoints.TopLeft;
            barList.m_listTransform.pivot = AnchorPoints.TopLeft;
            barList.m_listTransform.anchoredPosition = Vector2.zero;
            barList.m_listTransform.sizeDelta = new Vector2(0, guardianSize + guardianMargin * 2);

            UIFactory.CreateResourceBar(out barList._healthBar_, () => ConfigurationManager.Entries.HealthColor.Value, () => PlayerBridge.GetHealth(), () => PlayerBridge.GetMaxHealth(), () => ConfigurationManager.Entries.HealthResourceBarSizePer100.Value);
            UIFactory.CreateResourceBar(out barList._staminaBar_, () => ConfigurationManager.Entries.StaminaColor.Value, () => PlayerBridge.GetStamina(), () => PlayerBridge.GetMaxStamina(), () => ConfigurationManager.Entries.StaminaResourceBarSizePer100.Value);
            UIFactory.CreateResourceBar(out barList._eitrBar_, () => ConfigurationManager.Entries.EitrColor.Value, () => PlayerBridge.GetEitr(), () => PlayerBridge.GetMaxEitr(), () => ConfigurationManager.Entries.EitrResourceBarSizePer100.Value);

            barList.m_guardianPowerElement = GuardianPowerElement.Create(parent: listObject);
            barList.m_healthBar = ResourceBar.CreateHealthBar(parent: listObject);
            barList.m_staminaBar = ResourceBar.CreateStaminaBar(parent: listObject);
            barList.m_eitrBar = ResourceBar.CreateEitrBar(parent: listObject);

            return barList;
        }

        private void Update() {
            if(m_healthBar == null || m_staminaBar == null || m_eitrBar == null || PlayerBridge.GetPlayer() == null) {
                return;
            }

            float barMargin = ConfigurationManager.Entries.ResourceBarMargin.Value;
            float barHeight = ConfigurationManager.Entries.ResourceBarHeight.Value;
            float guardianMargin = ConfigurationManager.Entries.GuardianPowerMargin.Value;
            float guardianSize = ConfigurationManager.Entries.GuardianPowerSize.Value;

            Vector2 healthBarPosition;
            Vector2 staminaBarPosition;
            Vector2 eitrBarPosition;

            float lerpMultiplier = 6;
            if (PlayerBridge.GetPlayer().GetMaxEitr() != 0) {
                healthBarPosition = new Vector2(guardianSize + guardianMargin * 2, barHeight + barMargin);
                staminaBarPosition = new Vector2(guardianSize + guardianMargin * 2, 0);
                eitrBarPosition = new Vector2(guardianSize + guardianMargin * 2, -(barHeight + barMargin));
                m_eitrBar.setOpacity(1);
            }
            else {
                healthBarPosition = new Vector2(guardianSize + guardianMargin * 2, barMargin / 2 + barHeight / 2);
                staminaBarPosition = new Vector2(guardianSize + guardianMargin * 2, -(barMargin / 2 + barHeight / 2));
                eitrBarPosition = new Vector2(guardianSize + guardianMargin * 2, 0);
                m_eitrBar.setOpacity(0);
            }

            m_healthBar.GetTransform().anchoredPosition  = Vector2.Lerp(m_healthBar.GetTransform().anchoredPosition,  healthBarPosition,  Time.deltaTime * lerpMultiplier);
            m_staminaBar.GetTransform().anchoredPosition = Vector2.Lerp(m_staminaBar.GetTransform().anchoredPosition, staminaBarPosition, Time.deltaTime * lerpMultiplier);
            m_eitrBar.GetTransform().anchoredPosition    = Vector2.Lerp(m_eitrBar.GetTransform().anchoredPosition,    eitrBarPosition,    Time.deltaTime * lerpMultiplier);
            m_listTransform.sizeDelta                    = Vector2.Lerp(m_listTransform.sizeDelta, new Vector2(0, guardianSize + guardianMargin * 2), Time.deltaTime * lerpMultiplier);
        }
    }
}
