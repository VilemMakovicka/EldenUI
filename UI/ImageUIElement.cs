using UnityEngine;
using UnityEngine.UI;
using EldenUI.Managers;

namespace EldenUI.UI {
    public class ImageUIElement : UIElement {
        private Image m_image;
        private RectMask2D m_mask;

        public void Initialize(Sprite sprite, Vector2 size, ImageType type, Vector2 anchorMin, Vector2 anchorMax) {
            try {
                base.Initialize();

                m_image = gameObject.AddComponent<Image>();
                m_image.sprite = sprite;
                Size = size;
                RenderingType = type;
                AnchorMin = anchorMin;
                AnchorMax = anchorMax;
            }
            catch {
                LogManager.LogError("Failed to initialize an image element!");
            }
        }

        /// <summary>
        /// The Image.Type of this element's Image
        /// </summary>
        public ImageType RenderingType {
            get {
                switch (m_image.type) {
                    case Image.Type.Filled:
                        return ImageType.Filled;
                    case Image.Type.Simple:
                        return ImageType.Simple;
                    case Image.Type.Sliced:
                        return ImageType.Sliced;
                    case Image.Type.Tiled:
                        return ImageType.Tiled;
                }

                return ImageType.Simple;
            }
            set {
                switch (value) {
                    case ImageType.Filled:
                        m_image.type = Image.Type.Filled;
                        break;
                    case ImageType.Simple:
                        m_image.type = Image.Type.Simple;
                        break;
                    case ImageType.Sliced:
                        m_image.type = Image.Type.Sliced;
                        break;
                    case ImageType.Tiled:
                        m_image.type = Image.Type.Tiled;
                        break;
                }
            }
        }

        public void SetColor(Color color) {
            m_image.color = color;
        }
        
        public void SetSprite(Sprite sprite) {
            m_image.sprite = sprite;
        }

        public RectMask2D Mask {
            get {
                if (m_mask == null) m_mask = gameObject.AddComponent<RectMask2D>();
                return m_mask;
            }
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
            get => MaskPadding.w;
            set => MaskPadding = new Vector4(value, MaskPadding.y, MaskPadding.z, MaskPadding.w);
        }

        public float MaskRight {
            get => MaskPadding.x;
            set => MaskPadding = new Vector4(MaskPadding.x, MaskPadding.y, value, MaskPadding.w);
        }

        public float MaskTop {
            get => MaskPadding.y;
            set => MaskPadding = new Vector4(MaskPadding.x, MaskPadding.y, MaskPadding.z, value);
        }

        public float MaskBottom {
            set => MaskPadding = new Vector4(MaskPadding.x, value, MaskPadding.z, MaskPadding.w);
            get => MaskPadding.z;
        }

    }
}
