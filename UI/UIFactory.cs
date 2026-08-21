using System;
using UnityEngine;
using EldenUI.Managers;
using TMPro;

namespace EldenUI.UI {
    public static class UIFactory {
        public static ImageUIElement CreateImage(out ImageUIElement element, Sprite sprite, ImageType type, Vector2 anchorMin, Vector2 anchorMax) {
            GameObject obj = new GameObject("Image");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            element = obj.AddComponent<ImageUIElement>();
            element.Initialize(sprite, sprite.rect.size, type, anchorMin, anchorMax);
            element.transform.anchoredPosition = Vector2.zero;

            return element;
        }

        public static ImageUIElement CreateImage(Sprite sprite, ImageType type, Vector2 anchorMin, Vector2 anchorMax) {
            return CreateImage(out var doomed, sprite, type, anchorMin, anchorMax);
        }

        public static ImageUIElement CreateImage(Sprite sprite, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, ImageType type) {
            GameObject obj = new GameObject("Image");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            var element = obj.AddComponent<ImageUIElement>();
            element.Initialize(sprite, sprite.rect.size, type, anchorMin, anchorMax);
            element.transform.anchoredPosition = Vector2.zero;

            element.Position = position;
            element.Size = size;
            return element;
        }

        public static ImageUIElement CreateImage(Sprite sprite, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size, ImageType type) {
            GameObject obj = new GameObject("Image");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            var element = obj.AddComponent<ImageUIElement>();
            element.Initialize(sprite, sprite.rect.size, type, anchorMin, anchorMax);
            element.transform.anchoredPosition = Vector2.zero;

            element.Position = position;
            element.Size = size;
            element.Pivot = pivot;
            return element;
        }

        public static ResourceBarUIElement CreateResourceBar(out ResourceBarUIElement element, Func<Color> resourceColorGetter, Func<float> resourceAmountGetter, Func<float> maximumAmountGetter, Func<float> sizePer100Getter) {
            GameObject obj = new GameObject("Resource bar");
            LogManager.LogWarning("Creating a resource bar...");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            element = obj.AddComponent<ResourceBarUIElement>();
            element.Initialize(resourceColorGetter, resourceAmountGetter, maximumAmountGetter, sizePer100Getter);
            element.AnchorMin = AnchorPoints.LeftCenter;
            element.AnchorMax = AnchorPoints.LeftCenter;
            element.Pivot = AnchorPoints.LeftCenter;

            element.transform.anchoredPosition = Vector2.zero;
            return element;
        }

        public static EmptyUIElement CreateEmptyElement(out EmptyUIElement element) {
            GameObject obj = new GameObject("Empty");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            element = obj.AddComponent<EmptyUIElement>();
            element.Initialize();

            element.transform.anchoredPosition = Vector2.zero;
            return element;
        }

        public static MaskUIElement CreateMaskElement(out MaskUIElement element, Vector2 size, Vector2 anchorMin, Vector2 anchorMax) {
            GameObject obj = new GameObject("Mask");
            LogManager.LogWarning("Creating a mask element...");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            element = obj.AddComponent<MaskUIElement>();
            element.Initialize(size, anchorMin, anchorMax);

            element.transform.anchoredPosition = Vector2.zero;
            return element;
        }

        public static BossBarUIElement CreateBossBar(out BossBarUIElement element, string bossName, Func<float> healthPercentageGetter) {
            GameObject obj = new GameObject("Boss bar");
            LogManager.LogWarning("Creating a boss bar...");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            element = obj.AddComponent<BossBarUIElement>();
            element.Initialize(bossName, healthPercentageGetter);

            return element; //TODO
        }

        public static TextUIElement CreateTextElement(out TextUIElement element, Func<string> textGetter, float fontSize, HorizontalAlignmentOptions horizontalAlignment, VerticalAlignmentOptions verticalAlignment, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot) {
            GameObject obj = new GameObject("Text");
            LogManager.LogWarning("Creating a text element...");
            obj.transform.SetParent(UIManager.GetRootObject().transform);

            element = obj.AddComponent<TextUIElement>();
            element.Initialize(textGetter, fontSize, horizontalAlignment, verticalAlignment, anchorMin, anchorMax, pivot);

            return element;
        }
    }
}
