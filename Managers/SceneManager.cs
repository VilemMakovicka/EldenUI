using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EldenUI.Attributes;

namespace EldenUI.Managers {
    public static class SceneManager {
        private static UnityEngine.SceneManagement.Scene m_lastFrameScene;
        private static List<MethodInfo> s_SceneChangedMethods;

        [OnAwake]
        private static void Initialize() {
            m_lastFrameScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();

            s_SceneChangedMethods = Assembly.GetExecutingAssembly()
                .GetTypes()
                .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                .Where(m => m.GetCustomAttribute<OnSceneChangedAttribute>() != null)
                .ToList();
        }

        /// <summary>
        /// Checks current scene every frame. 
        /// If the last frame had a different scene, and event is called and each method that has the [OnSceneChanged] attribute is called with the scene being passed through.
        /// Any class that has a method with this attribute has to have a Scene paramter => MethodName(Scene scene) {}
        /// </summary>
        [OnUpdate]
        private static void TrackSceneChanges() {
            UnityEngine.SceneManagement.Scene currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();

            if (currentScene != m_lastFrameScene) {
                foreach (MethodInfo method in s_SceneChangedMethods)
                    method.Invoke(null, new object[] { currentScene });
            }

            m_lastFrameScene = currentScene;
        }
    }
}
