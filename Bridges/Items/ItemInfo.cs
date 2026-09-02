using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenUI.Bridges.Items {
    public class ItemInfo {
        protected ItemDrop.ItemData item;
        protected string name;
        protected string description;
        protected Dictionary<string, string> attributes = new Dictionary<string, string>();

        public ItemInfo(ItemDrop.ItemData item) {
            this.item = item;
            this.name = item.GetName();
            this.description = item.GetDescription();
        }

        public static ItemInfo GatherInfoAboutItem(ItemDrop.ItemData item) {
            return item.GetItemType() switch {
                ItemDrop.ItemData.ItemType.OneHandedWeapon => new WeaponItemInfo(item),
                ItemDrop.ItemData.ItemType.TwoHandedWeapon => new WeaponItemInfo(item),
                ItemDrop.ItemData.ItemType.TwoHandedWeaponLeft => new WeaponItemInfo(item),
                _ => null
            };
        }

        public virtual string GetName() {
            return name;
        }

        public virtual string GetDescription() {
            return description;
        }

        public virtual Dictionary<string, string> GetAttributes() {
            return attributes;
        }
    }
}
