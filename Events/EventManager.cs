namespace EldenUI.Events {
    public static class EventManager {
        public static Event Awake = new();
        public static Event Update = new();
        public static Event<string> SceneChanged = new();
    }
}