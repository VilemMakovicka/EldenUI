using BepInEx.Logging;

namespace EldenUI.Managers {
    class LogManager {
        private static ManualLogSource m_logger = new ManualLogSource("init");
        public static void Initialize(ManualLogSource mainLogger) {
            m_logger = mainLogger;
        }

        public static void LogInfo(string text) => m_logger.LogInfo(text);
        public static void LogWarning(string text) => m_logger.LogWarning(text);
        public static void LogError(string text) => m_logger.LogError(text);
    }
}
