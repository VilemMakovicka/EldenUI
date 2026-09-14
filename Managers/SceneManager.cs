using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EldenUI.Attributes;
using EldenUI.Events;

namespace EldenUI.Managers {
    public static class SceneManager {
        private static string m_lastFrameScene;
        private static List<MethodInfo> s_SceneChangedMethods;

        [OnAwake]
        private static void Initialize() {
            m_lastFrameScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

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
            var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

            if (CinematicsManager.s_instance != null && CinematicsManager.IsPlaying()) {
                currentScene = SceneNames.Cinematic;
            }

            try {
                if (currentScene != m_lastFrameScene) {
                    EventManager.SceneChanged.Trigger(currentScene);
                }
            }
            catch (Exception ex) {
                LogManager.LogError(ex.Message);
            }

            m_lastFrameScene = currentScene;
        }
    }
}
