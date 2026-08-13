using UnityEngine;
using UnityEngine.UI;
using EldenUI.Managers;

namespace EldenUI.UI {
    public class MaskUIElement : UIElement {
        private Image m_image;
        private RectMask2D m_mask;

        public void Initialize(Vector2 size, Vector2 anchorMin, Vector2 anchorMax) {
            try {
                base.Initialize();

                m_image = gameObject.AddComponent<Image>();
                m_mask = gameObject.AddComponent<RectMask2D>();
                m_image.enabled = false;

                Size = size;
                AnchorMin = anchorMin;
                AnchorMax = anchorMax;
            }
            catch {
                LogManager.LogError("Failed to initialize a mask element!");
            }
        }

        public RectMask2D Mask {
            get => m_mask;
        }

        public Vector4 MaskPadding {
            get {
                return Mask.padding;
            }
            set {
                Mask.padding = value;
            }
        }

        public float MaskLeft {
            get => MaskPadding.x;
            set => MaskPadding = new Vector4(value, MaskPadding.y, MaskPadding.z, MaskPadding.w);
        }

        public float MaskRight {
            get => MaskPadding.z;
            set => MaskPadding = new Vector4(MaskPadding.x, MaskPadding.y, value, MaskPadding.w);
        }

        public float MaskTop {
            get => MaskPadding.w;
            set => MaskPadding = new Vector4(MaskPadding.x, MaskPadding.y, MaskPadding.z, value);
        }

        public float MaskBottom {
            get => MaskPadding.y;
            set => MaskPadding = new Vector4(MaskPadding.x, value, MaskPadding.z, MaskPadding.w);
        }

    }
}
