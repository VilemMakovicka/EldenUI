using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenUI {
    public class HierarchicalDictionary : IEnumerable {
        private readonly Dictionary<string, object> data = new Dictionary<string, object>();

        public void Add(string key, object value) {
            this[key] = value;
        }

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

        public T Get<T>(string path) {
            var val = this[path];
            if (val is Func<T> function) return function();
            return (T)val!;
        }

        public IEnumerator GetEnumerator() => data.GetEnumerator();

        public override string ToString() {
            return ToString(0);
        }

        private string ToString(int indent) {
            StringBuilder stringBuilder = new StringBuilder();

            void AddIndent(int indent) {
                stringBuilder.Append(' ', indent * 4);
            }

            foreach(var node in data) {
                AddIndent(indent * 4);

                if (node.Value is HierarchicalDictionary nodeHD) {
                    stringBuilder.AppendLine($"{node.Key} {{");

                    stringBuilder.Append(nodeHD.ToString(indent + 1));

                    AddIndent(indent * 4);
                    
                    stringBuilder.AppendLine("}");
                }
                else {
                    int keyColumnWidth = (data.Keys.OrderByDescending(key => key.Length).First() ?? "").Length;

                    AddIndent(indent * 4);

                    stringBuilder.Append($"[<color=#BC4645>{node.Key}</color>]".PadRight(keyColumnWidth));
                    stringBuilder.Append($" {node.Value}");
                    stringBuilder.AppendLine();
                }
            }

            return stringBuilder.ToString();
        }
    }
}
