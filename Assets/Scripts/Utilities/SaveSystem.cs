#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;

namespace Powerfish.Utilities
{
    [InitializeOnLoad]
    public static class SaveSystem
    {
        private static DateTime lastSaveTime = DateTime.UtcNow;
        private const double saveInterval = 1.0;

        static SaveSystem()
        {
            EditorApplication.update += () =>
            {
                if (Application.isPlaying) return;

                if ((DateTime.UtcNow - lastSaveTime).TotalMinutes >= saveInterval)
                {
                    SaveProject();
                    lastSaveTime = DateTime.UtcNow;
                }
            };
        }

        private static void SaveProject()
        {
            if (Application.isPlaying) return;

            var activeScene = EditorSceneManager.GetActiveScene();
            if (activeScene.isDirty)
            {
                EditorSceneManager.SaveScene(activeScene);
                AssetDatabase.SaveAssets();
            }
        }
    }
}
#endif