#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace Puentes.Hashi.Editor
{
    public static class HashiSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Hashi.unity";

        [MenuItem("Puentes/Crear Escena Hashi")]
        public static void CreateAndOpenHashiScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.11f, 0.16f, 1f);
            cam.orthographic = true;
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            // EventSystem using the new Input System
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // Game Controller (builds the complete UI dynamically at runtime)
            new GameObject("HashiGameController", typeof(HashiGameController));

            // Save scene
            EditorSceneManager.SaveScene(scene, ScenePath);

            // Put Hashi scene first in Build Settings
            var buildScenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (existing.path != ScenePath)
                    buildScenes.Add(existing);
            }
            EditorBuildSettings.scenes = buildScenes.ToArray();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[Puentes] Escena creada y abierta: {ScenePath}");
        }

        [MenuItem("Puentes/Aplicar Icono del Programa")]
        public static void ApplyAppIcon()
        {
            const string iconPath = "Assets/Textures/AppIcon.png";
            AssetDatabase.ImportAsset(iconPath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(iconPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 512;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            if (tex == null)
            {
                Debug.LogError($"[Puentes] No se encontró el icono en {iconPath}");
                return;
            }

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { tex }, IconKind.Any);

            int[] sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application);
            if (sizes != null && sizes.Length > 0)
            {
                var icons = new Texture2D[sizes.Length];
                for (int i = 0; i < icons.Length; i++) icons[i] = tex;
                PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, IconKind.Application);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[Puentes] Icono del programa aplicado correctamente.");
        }
    }
}
#endif
