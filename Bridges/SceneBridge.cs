using EldenUI.Managers;

namespace EldenUI.Bridges {
    class SceneBridge {
        public static string CurrentSceneName => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        public static SceneType CurrentSceneType => CurrentSceneName switch {
            "start" => SceneType.MainMenu,
            "loading" => SceneType.Loading,
            "main" => SceneType.Game,
            _ => SceneType.Null
        };
    }

    public enum SceneType {
        MainMenu,
        Loading,
        Game,
        Null
    }
}
