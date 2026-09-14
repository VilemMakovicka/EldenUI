using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using EldenUI.Bridges.Items;

namespace EldenUI {
    public class HierarchicalDictionary : IEnumerable {
        /// <summary>
        /// Root dictionary containing all data this object holds. Once initialized, it cannot be overwritten by a new dictionary.
        /// </summary>
        private readonly Dictionary<string, object> data = new Dictionary<string, object>();

        public void Add(string key, object value) {
            this[key] = value;
        }

        /// <summary>
        /// Enables the "[path]" syntax
        /// </summary>
        /// <param name="path">Names of children put together by dots "." pointing to a value in the data hierarchy tree. For example "player.health" points to a value called "health" under a data holder called "player"</param>
        /// <returns></returns>
        public object this[string path] {
            get => GetValue(path);
            set => SetValue(path, value);
        }

        public void SetValue(string path, object value) {
            string[] segments = path.Split('.');
            var current = data;

            for (int i = 0; i < segments.Length - 1; i++) {
                string segment = segments[i];
                if (!current.TryGetValue(segment, out var nextNode) || !(nextNode is HierarchicalDictionary child)) {
                    child = new HierarchicalDictionary();
                    current[segment] = child;
                }
                current = child.data;
            }

            current[segments[segments.Length - 1]] = value;
        }

        public object GetValue(string path) {
            string[] segments = path.Split('.');
            object current = this;

            foreach (string segment in segments) {
                if (current is HierarchicalDictionary dict && dict.data.TryGetValue(segment, out var next)) {
                    current = next;
                }
                else {
                    throw new KeyNotFoundException($"Key '{segment}' in path '{path}' was not found.");
                }
            }

            return current;
        }

        /// <summary>
        /// Tries to find a value based off a specified path in the dictionary tree. If value is not found, returns a specified default/fallback value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path"></param>
        /// <param name="defaultValue"></param>
        /// <returns>Value with the specified path. If path doesn't exist, returns a default value.</returns>
        public T GetValueOrDefault<T>(string path, T defaultValue) {
            if(path == null) return defaultValue;

            string[] segments = path.Split('.');
            object current = this;

            foreach (string segment in segments) {
                if (current is HierarchicalDictionary dict && dict.data.TryGetValue(segment, out var next)) {
                    current = next;
                }
                else {
                    return defaultValue;
                }
            }

            return (T)current;
        }

        public T Get<T>(string path) {
            var val = this[path];
            if (val is Func<T> function) return function();
            return (T)val!;
        }

        public IEnumerator GetEnumerator() => data.GetEnumerator();

        public override string ToString() {
            return ToString(indent: 0);
        }

        private string ToString(int indent) {
            StringBuilder stringBuilder = new StringBuilder();
            int keyColumnWidth = (data.Keys.OrderByDescending(key => (data[key] is HierarchicalDictionary) ? 0 : key.Length).First() ?? "").Length;

            void AddIndent(int indent) => stringBuilder.Append(' ', indent * 2);

            foreach(var node in data) {
                AddIndent(indent);

                if (node.Value is HierarchicalDictionary nodeHD) {
                    stringBuilder.AppendLine($"{node.Key} {{");

                    stringBuilder.Append(nodeHD.ToString(indent + 1));

                    AddIndent(indent);
                    
                    stringBuilder.AppendLine("}");
                }
                else {
                    string ColorizeString(string text, Color color) {
                        return $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{text}</color>";
                    }

                    ColorUtility.TryParseHtmlString("#BC4645", out Color valueNameColor);
                    ColorUtility.TryParseHtmlString("#45bc67", out Color typeNameColor);

                    stringBuilder.Append($"[{ColorizeString(node.Key, valueNameColor)}]".PadRight(keyColumnWidth + $"[{ColorizeString("", valueNameColor)}]".Length, '.'));
                    stringBuilder.Append(" ");
                    stringBuilder.Append(node.Value.GetType() switch {
                        Type t when t == typeof(string)        => $"[{ColorizeString("string",  typeNameColor)}] {node.Value}",
                        Type t when t == typeof(Sprite)        => $"[{ColorizeString("sprite",  typeNameColor)}] {((Sprite)node.Value).name}",
                        Type t when t == typeof(TMP_FontAsset) => $"[{ColorizeString("font",    typeNameColor)}] {((TMP_FontAsset)node.Value).name}",
                        Type t when t == typeof(Func<float>)   => $"[{ColorizeString("f_float", typeNameColor)}] {((Func<float>)node.Value).Invoke()}",
                        Type t when t == typeof(Func<int>)     => $"[{ColorizeString("f_int",   typeNameColor)}] {((Func<int>)node.Value).Invoke()}",
                        Type t when t == typeof(Func<List<ItemInfo>>)  => $"[{ColorizeString("f_list",  typeNameColor)}] List holding <{((Func<List<ItemInfo>>)node.Value).Invoke().Count}> items",
                        _ => "!Unknown type or value!"
                    });
                    stringBuilder.AppendLine();
                }
            }

            return stringBuilder.ToString();
        }
    }
}
