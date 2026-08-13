using System;
using UnityEngine;
using EldenUI.Managers;
using System.Collections;
using System.Collections.Generic;

namespace EldenUI.UI {
    public class UIElement : MonoBehaviour{
        private RectTransform m_transform;
        private GameObject    m_gameObject;

        /// <summary>
        /// set values upon creation by its factory.
        /// can/should be expanded upon by its subclasses
        /// </summary>
        protected void Initialize() {
            m_gameObject = this.gameObject;
        }

        /// <summary>
        /// override .transform so that it returns RectTransform instead of Transform.
        /// </summary>
        public new RectTransform transform {
            get {
                if(m_transform == null) {
                    TryGetComponent(out m_transform);
                }

                if (m_transform == null) {
                    m_transform = gameObject.AddComponent<RectTransform>();
                }

                return m_transform;
            }
        }

        public Vector2 Size {
            get => transform.sizeDelta;
            set => transform.sizeDelta = value;
        }

        public void SetParent(RectTransform parent) => transform.SetParent(parent);
        public void SetParent(GameObject parent)    => transform.SetParent(parent.transform);
        public void SetParent(UIElement parent)     => transform.SetParent(parent.transform);

        public Vector2 AnchorMax {
            set {
                transform.anchorMax = value;
            }
        }

        public Vector2 AnchorMin {
            set {
                transform.anchorMin = value;
            }
        }

        public Vector2 Pivot {
            get => transform.pivot;
            set => transform.pivot = value;
        }

        public Vector2 Position {
            get => transform.anchoredPosition;
            set => transform.anchoredPosition = value;
        }

        public float Width {
            get => Size.x;
            set => Size = new Vector2(value, Size.y);
        }

        public float Height {
            get => Size.y;
            set => Size = new Vector2(Size.x, value);
        }
    }
}
