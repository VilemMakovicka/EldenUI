using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenUI.Bridges.Items {
    public class WeaponItemInfo : ItemInfo{
        protected int quality;

        public WeaponItemInfo(ItemDrop.ItemData item) : base(item) {
            this.attributes["attack.blunt"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_blunt.ToString();
            this.attributes["attack.pierce"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_pierce.ToString();
            this.attributes["attack.slash"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_slash.ToString();

            this.attributes["attack.fire"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_fire.ToString();
            this.attributes["attack.poison"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_poison.ToString();
            this.attributes["attack.frost"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_frost.ToString();
            this.attributes["attack.spirit"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_spirit.ToString();
            this.attributes["attack.lightning"] = item.GetDamage(item.GetQuality(), Game.m_worldLevel).m_lightning.ToString();

            this.quality = item.GetQuality();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>the quality (upgrade level) of this item</returns>
        public int GetQuality() {
            return quality;
        }

        public override string GetName() {
            int upgradeLevel = quality - 1;
            return $"{base.GetName()} +{upgradeLevel}";
        }

        public override string GetDescription() {
            return base.GetDescription();
        }
    }
}
