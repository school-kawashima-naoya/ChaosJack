using ChaosJack.Unity.Blackjack.Card;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace EditorExtension.Card
{
    /// <summary>
    /// png, jpg, psd形式のスプライトからCard ScriptableObjectを生成するEditorWindow
    /// </summary>
    public class CardGeneratorWindowBase<CardT> : EditorWindow 
        where CardT : CardDataBase
    {
        private DefaultAsset _spriteFolder;
        private DefaultAsset _outputFolder;

        private void OnGUI()
        {
            GUILayout.Label("Card ScriptableObject Generator", EditorStyles.boldLabel);

            _spriteFolder = (DefaultAsset)EditorGUILayout.ObjectField(
                "Sprite Folder", _spriteFolder, typeof(DefaultAsset), false);

            _outputFolder = (DefaultAsset)EditorGUILayout.ObjectField(
                "Output Folder", _outputFolder, typeof(DefaultAsset), false);

            if (GUILayout.Button("Generate Cards"))
            {
                Generate();
            }
        }

        private void Generate()
        {
            if (_spriteFolder == null || _outputFolder == null)
            {
                Debug.LogError("Folders not set.");
                return;
            }

            string spritePath = AssetDatabase.GetAssetPath(_spriteFolder);
            string outputPath = AssetDatabase.GetAssetPath(_outputFolder);

            List<Sprite> sprites = CollectSprites(spritePath);

            foreach (var sprite in sprites)
            {
                CreateCardAsset(sprite, outputPath);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Generated {sprites.Count} cards.");
        }

        private List<Sprite> CollectSprites(string folderPath)
        {
            List<Sprite> result = new();
            string[] files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);

            foreach (string file in files)
            {
                if (file.EndsWith(".png") || file.EndsWith(".jpg") || file.EndsWith(".psd"))
                {
                    string assetPath = file.Replace(Application.dataPath, "Assets");
                    Sprite sprite    = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);

                    if (sprite != null)
                        result.Add(sprite);
                }
            }

            return result;
        }

        private void CreateCardAsset(Sprite sprite, string outputFolder)
        {
            var card = CreateInstance<CardT>();

            SerializedObject serializedObject = new(card);
            serializedObject.FindProperty("frontSprite").objectReferenceValue = sprite;
            serializedObject.ApplyModifiedProperties();

            string outputPath = $"{outputFolder}/{sprite.name}.asset";
            AssetDatabase.CreateAsset(card, outputPath);
        }
    }
}