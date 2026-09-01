using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace EldenUI {
    public static class ItemDataExtensions {
        public static int GetQuality(this ItemDrop.ItemData itemData) {
            return itemData.m_quality;
        }
    }
}
