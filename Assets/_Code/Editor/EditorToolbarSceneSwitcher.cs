using System.Linq;
using FattestInc.Utils;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace FattestInc {
    [InitializeOnLoad]
    internal static class EditorToolbarSceneSwitcher {
        const string PlayFirstScenePath = "Energy Idler/Play First Scene";
        const string BuildScenesPath = "Energy Idler/Build Scenes";

        static EditorToolbarSceneSwitcher() {
            EditorApplication.playModeStateChanged += _ => {
                MainToolbar.Refresh(PlayFirstScenePath);
                MainToolbar.Refresh(BuildScenesPath);
            };
        }

        [MainToolbarElement(PlayFirstScenePath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        static MainToolbarElement CreatePlayButton() {
            var icon = EditorGUIUtility.IconContent("PlayButton").image as Texture2D;
            var content = new MainToolbarContent(icon, "Start First scene");
            return new MainToolbarButton(content, EditorScenesUtils.StartFirstScene) {
                enabled = EditorApplication.isPlaying == false
            };
        }

        [MainToolbarElement(BuildScenesPath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        static MainToolbarElement CreateScenesDropdown() {
            var content = new MainToolbarContent("Build Scenes", "Open a scene from Build Settings");
            return new MainToolbarDropdown(content, ShowScenesMenu) {
                enabled = EditorApplication.isPlaying == false
            };
        }

        static void ShowScenesMenu(Rect dropdownRect) {
            var menu = new GenericMenu();
            foreach (var scene in EditorBuildSettings.scenes) {
                bool isLoaded = EditorScenesUtils.IsSceneLoaded(scene.path);
                menu.AddItem(new GUIContent(GetNameFromScenePath(scene.path)), isLoaded, StartScene, scene.path);
            }

            menu.DropDown(dropdownRect);
        }

        static void StartScene(object pathText) {
            EditorScenesUtils.StartScene(pathText as string);
        }

        static string GetNameFromScenePath(string path) {
            return path.Split('/').Last();
        }
    }
}
