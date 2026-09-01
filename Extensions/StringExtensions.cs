using UnityEngine;
using System.Collections.Generic;

namespace EldenUI {
    public static class StringExtensions {
        public static Vector2 ToVector2(this string text) {
            string[] numbers = text.Replace(" ", "").Split(',');

            if (numbers.Length > 1) {
                return new Vector2(float.Parse(numbers[0]), float.Parse(numbers[1]));
            }
            else try {
                return new Vector2(float.Parse(text), float.Parse(text));
            }
            catch {
                Managers.LogManager.LogWarning($"Failed to convert the value \"{text}\" to Vector2");
            }

            return Vector2.zero;
        }
    }
}
