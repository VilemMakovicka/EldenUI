using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenUI {
    public static class DictionaryExtensions {
        public static HierarchicalDictionary AsHierarchicalDictionary<T>(this Dictionary<string, T> dictionary) {
            var hd = new HierarchicalDictionary();

            foreach(var kpv in dictionary) {
                hd[kpv.Key] = kpv.Value;
            }

            return hd;
        }
    }
}
