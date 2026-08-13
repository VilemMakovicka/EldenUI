using UnityEngine;

namespace EldenUI {
    public static class AnchorPoints {
        /// <summary> (0.0f, 1.0f) </summary>
        public static readonly Vector2 TopLeft      = new Vector2(0.0f, 1.0f);
        /// <summary> (0.5f, 1.0f) </summary>
        public static readonly Vector2 TopCenter    = new Vector2(0.5f, 1.0f);
        /// <summary> (1.0f, 1.0f) </summary>
        public static readonly Vector2 TopRight     = new Vector2(1.0f, 1.0f);
        /// <summary> (0.0f, 0.5f) </summary>
        public static readonly Vector2 LeftCenter   = new Vector2(0.0f, 0.5f);
        /// <summary> (0.5f, 0.5f) </summary>
        public static readonly Vector2 Center       = new Vector2(0.5f, 0.5f);
        /// <summary> (1.0f, 0.5f) </summary>
        public static readonly Vector2 RightCenter  = new Vector2(1.0f, 0.5f);
        /// <summary> (0.0f, 0.0f) </summary>
        public static readonly Vector2 BottomLeft   = new Vector2(0.0f, 0.0f);
        /// <summary> (0.5f, 0.0f) </summary>
        public static readonly Vector2 BottomCenter = new Vector2(0.5f, 0.0f);
        /// <summary> (1.0f, 0.0f) </summary>
        public static readonly Vector2 BottomRight  = new Vector2(1.0f, 0.0f);
    }
}
