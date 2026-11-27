using System.Collections.Generic;
using System.Linq;
using Hypnagogia.Utils;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;
using Zenject;

namespace FattestInc {
    [InitializeOnLoad]
    internal static class EditorToolbarSaveSwitcher {
        const string EditorSavesKey = "EditorSaves";
        static Dictionary<string, string> editorSaves = new();

        const string CreateSavePath = "Energy Idler/Create Editor Save";
        const string SavesPath = "Energy Idler/Editor Saves";

        static EditorToolbarSaveSwitcher() {
            LoadEditorSaves();
            EditorApplication.playModeStateChanged += _ => {
                MainToolbar.Refresh(CreateSavePath);
                MainToolbar.Refresh(SavesPath);
            };
        }

        [MainToolbarElement(CreateSavePath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        static MainToolbarElement CreateSaveButton() {
            var icon = EditorGUIUtility.IconContent("SaveAs").image as Texture2D;
            var content = new MainToolbarContent(icon, "Create New Editor Save (Play Mode only)");
            return new MainToolbarButton(content, CreateNewSave) {
                enabled = EditorApplication.isPlaying
            };
        }

        [MainToolbarElement(SavesPath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        static MainToolbarElement CreateSavesDropdown() {
            var content = new MainToolbarContent("Saves", "Load or delete Editor saves (Play Mode only)");
            return new MainToolbarDropdown(content, ShowSavesMenu) {
                enabled = EditorApplication.isPlaying
            };
        }

        static void CreateNewSave() {
            string defaultName = "EditorSave_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string saveName = EditorInputDialog.Show("Get save name", "Provide save file name", defaultName);

            if (string.IsNullOrEmpty(saveName))
                return;

            if (editorSaves.ContainsKey(saveName)) {
                Debug.LogError("Save Already exists: " + saveName);
                return;
            }

            var saveHelper = ProjectContext.Instance.Container.Resolve<SaveHelper>();
            var saveData = saveHelper.GetSaveData();
            editorSaves[saveName] = JsonUtility.ToJson(saveData);
            SaveEditorSaves();
            Debug.Log("Editor Save Created: " + saveName);
        }

        static void ShowSavesMenu(Rect dropdownRect) {
            var menu = new GenericMenu();
            if (editorSaves.Count == 0)
                menu.AddDisabledItem(new GUIContent("No editor saves yet"));

            foreach (var save in editorSaves) {
                menu.AddItem(new GUIContent(save.Key + "/Load"), false, LoadSave, save.Key);
                menu.AddItem(new GUIContent(save.Key + "/Delete"), false, DeleteSave, save.Key);
            }

            menu.DropDown(dropdownRect);
        }

        static void LoadSave(object saveName) {
            string key = saveName as string;
            if (!editorSaves.TryGetValue(key, out string data))
                return;

            Debug.Log("Loaded Editor Save: " + key);
            var saveHelper = ProjectContext.Instance.Container.Resolve<SaveHelper>();
            var saveData = JsonUtility.FromJson<SaveData>(data);
            saveHelper.LoadFromSaveData(saveData);
            saveHelper.SaveGame();

            var scenesLoaderHelper = ProjectContext.Instance.Container.Resolve<ScenesLoaderHelper>();
            scenesLoaderHelper.RestartGame();
        }

        static void DeleteSave(object saveName) {
            string key = saveName as string;
            if (!editorSaves.ContainsKey(key))
                return;

            editorSaves.Remove(key);
            SaveEditorSaves();
            Debug.Log("Editor Save Deleted: " + key);
        }

        static void LoadEditorSaves() {
            string json = EditorPrefs.GetString(EditorSavesKey, "{}");
            editorSaves = JsonUtility.FromJson<SerializableDictionary<string, string>>(json).ToDictionary();
        }

        static void SaveEditorSaves() {
            var serializableDict = new SerializableDictionary<string, string>(editorSaves);
            string json = JsonUtility.ToJson(serializableDict);
            EditorPrefs.SetString(EditorSavesKey, json);
        }
    }
}