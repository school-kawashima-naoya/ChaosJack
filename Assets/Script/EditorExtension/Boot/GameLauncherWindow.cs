using ChaosJack.Unity;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EditorExtension.Boot
{
    /// <summary>
    /// ゲームの設定を編集し、どのシーンを開いていても最初のシーンからゲームを起動するEditorWindow
    /// </summary>
    public sealed class GameLauncherWindow : EditorWindow
    {
        private const string IsLaunchedKey         = "ChaosJack.GameLauncher.IsLaunched";
        private const string PreviousStartSceneKey = "ChaosJack.GameLauncher.PreviousStartScenePath";

        private GameSettingData setting;
        private Editor          settingEditor;
        private Vector2         scrollPosition;

        [MenuItem("ChaosJack/Game Launcher")]
        public static void Open()
        {
            GetWindow<GameLauncherWindow>("Game Launcher");
        }

        [InitializeOnLoadMethod]
        private static void RegisterRestoreStartScene()
        {
            EditorApplication.playModeStateChanged += RestoreStartScene;
        }

        private void OnEnable()
        {
            setting = FindSetting();
        }

        private void OnDisable()
        {
            DestroyImmediate(settingEditor);
        }

        private void OnGUI()
        {
            if (setting == null)
                setting = FindSetting();

            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.ObjectField("Game Setting", setting, typeof(GameSettingData), false);

            if (setting == null)
            {
                EditorGUILayout.HelpBox("GameSettingData のアセットがありません。", MessageType.Warning);
                return;
            }

            using (var scroll = new EditorGUILayout.ScrollViewScope(scrollPosition))
            {
                scrollPosition = scroll.scrollPosition;
                Editor.CreateCachedEditor(setting, null, ref settingEditor);
                settingEditor.OnInspectorGUI();
            }

            EditorGUILayout.Space();
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                if (GUILayout.Button("停止", GUILayout.Height(32)))
                    EditorApplication.isPlaying = false;
            }
            else
            {
                if (GUILayout.Button("ゲームを起動", GUILayout.Height(32)))
                    Launch();
            }
        }

        private static GameSettingData FindSetting()
        {
            return AssetDatabase.FindAssets($"t:{nameof(GameSettingData)}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<GameSettingData>)
                .FirstOrDefault();
        }

        private static void Launch()
        {
            var firstScenePath = EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled)?.path;
            var firstScene     = AssetDatabase.LoadAssetAtPath<SceneAsset>(firstScenePath);
            if (firstScene == null)
            {
                Debug.LogError("Build Settings に有効なシーンがありません。");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            AssetDatabase.SaveAssets();

            SessionState.SetBool  (IsLaunchedKey, true);
            SessionState.SetString(PreviousStartSceneKey, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));

            EditorSceneManager.playModeStartScene = firstScene;
            EditorApplication.isPlaying           = true;
        }

        private static void RestoreStartScene(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(IsLaunchedKey, false))
                return;

            var previousStartScenePath = SessionState.GetString(PreviousStartSceneKey, "");
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(previousStartScenePath);
            SessionState.EraseBool  (IsLaunchedKey);
            SessionState.EraseString(PreviousStartSceneKey);
        }
    }
}
