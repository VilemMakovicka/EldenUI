using EldenUI.Managers;

namespace EldenUI.Bridges {
    class SceneBridge {
        public static string CurrentSceneName => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        public static Scenes CurrentScene => GetCurrentScene(); //Remove later

        public static Scenes GetCurrentScene() => CurrentSceneName switch {
            "start" => Scenes.MainMenu,
            "loading" => Scenes.Loading,
            "main" => Scenes.Game,
            _ => Scenes.Null
        };
    }

    public enum Scenes {
        MainMenu,
        Loading,
        Game,
        Null
    }
}
