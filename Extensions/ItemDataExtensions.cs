using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using EldenUI.Bridges.Items;
using static ItemDrop;
using static ItemDrop.ItemData;

namespace EldenUI {
    public static class ItemDataExtensions {
        public static int GetQuality(this ItemData itemData) {
            return itemData.m_quality;
        }

        public static ItemType GetItemType(this ItemData itemData){
            return itemData.m_shared.m_itemType;
        }

        public static string GetName(this ItemData itemData) {
            return Localization.instance.Localize(itemData.m_shared.m_name);
        }

        public static string GetDescription(this ItemData itemData) {
            return Localization.instance.Localize(itemData.m_shared.m_description);
        }

        public static ItemInfo AsItemInfo(this ItemData itemData) {
            return ItemInfo.GatherInfoAboutItem(itemData);
        }

        public static List<ItemInfo> AsItemInfoList(this List<ItemData> itemDataList) {
            return itemDataList.ConvertAll(itemData => itemData.AsItemInfo());
        }
    }
}
