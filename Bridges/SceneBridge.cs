using EldenUI.Managers;

namespace EldenUI.Bridges {
    class SceneBridge {
        public static string GetCurrentSceneName() {
            try {
                return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            }
            catch {
                LogManager.LogError("Could not get current scene's name!");
                return null;
            }
        }
    }
}
