using System;
using System.Collections.Generic;

namespace EldenUI {
    public static class DictionaryExtensions {
        public static HierarchicalDictionary AsHierarchicalDictionary<T>(this Dictionary<string, T> dictionary) {
            HierarchicalDictionary hd = new();
            foreach (var (key, value) in dictionary){
                hd[key] = value;
            }
            return hd;
        }

        public static void ForEach<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, Action<KeyValuePair<TKey, TValue>> action) {
            dictionary.ForEach(kvp => action(kvp));
        }
    }
}
