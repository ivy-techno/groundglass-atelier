using TMPro;
using UnityEditor;
using UnityEngine;

namespace GroundglassAtelier.Adapters.Quest.Editor
{
    /// <summary>
    /// Keeps the batch-built project independent of TMP's interactive resource
    /// importer. SDF atlases are generated in the Editor and serialized so the
    /// Quest player never depends on runtime font rasterisation.
    /// </summary>
    internal static class TmpResourceBootstrap
    {
        private const string ResourcesFolder = "Assets/Resources";
        private const string SettingsPath = ResourcesFolder + "/TMP Settings.asset";
        private const string FontFolder =
            "Assets/Resources/GroundglassAtelier/Fonts";
        private const string RegularSourcePath =
            FontFolder + "/EBGaramond-Regular.ttf";
        private const string MediumSourcePath =
            FontFolder + "/EBGaramond-Medium.ttf";
        private const string RegularAssetPath =
            FontFolder + "/EBGaramond-Regular-SDF.asset";
        private const string MediumAssetPath =
            FontFolder + "/EBGaramond-Medium-SDF.asset";
        private const string ShaderPath =
            "Assets/Resources/GroundglassAtelier/Shaders/TMP_SDF-Mobile.shader";
        private const string AtelierCharacters =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 " +
            ".,;:!?/()[]&'-\u2014";

        [InitializeOnLoadMethod]
        private static void EnsureResources()
        {
            EnsureSettingsAsset();
            EnsureFontAsset(RegularSourcePath, RegularAssetPath, "EB Garamond Regular SDF");
            EnsureFontAsset(MediumSourcePath, MediumAssetPath, "EB Garamond Medium SDF");
            AssetDatabase.SaveAssets();
        }

        private static void EnsureSettingsAsset()
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(SettingsPath) != null) return;

            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
                AssetDatabase.CreateFolder("Assets", "Resources");

            var settings = ScriptableObject.CreateInstance<TMP_Settings>();
            settings.name = "TMP Settings";
            var serialized = new SerializedObject(settings);
            serialized.FindProperty("assetVersion").stringValue = "2";
            serialized.FindProperty("m_ClearDynamicDataOnBuild").boolValue = false;
            serialized.FindProperty("m_EnableRaycastTarget").boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(settings, SettingsPath);
            Debug.Log("Created deterministic TMP Settings for Groundglass Atelier batch builds.");
        }

        private static void EnsureFontAsset(
            string sourcePath,
            string assetPath,
            string assetName)
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null) return;

            var source = AssetDatabase.LoadAssetAtPath<Font>(sourcePath);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
            if (source == null || shader == null)
            {
                Debug.LogError(
                    "Could not create " + assetName +
                    "; its source font or mobile SDF shader is missing.");
                return;
            }

            // Loading the serialized shader makes TMP's mobile SDF reference
            // deterministic before it creates the font material.
            if (Shader.Find("TextMeshPro/Mobile/Distance Field") == null)
            {
                Debug.LogError("The bundled TextMesh Pro mobile SDF shader was not imported.");
                return;
            }

            var fontAsset = TMP_FontAsset.CreateFontAsset(
                source,
                96,
                9,
                UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                false);
            if (fontAsset == null)
            {
                Debug.LogError("TextMesh Pro could not create " + assetName + ".");
                return;
            }

            fontAsset.name = assetName;
            if (!fontAsset.TryAddCharacters(AtelierCharacters, out var missingCharacters))
                Debug.LogWarning(assetName + " is missing characters: " + missingCharacters);

            var material = fontAsset.material;
            var atlasTextures = fontAsset.atlasTextures;
            fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;
            AssetDatabase.CreateAsset(fontAsset, assetPath);

            if (atlasTextures != null)
            {
                foreach (var atlasTexture in atlasTextures)
                {
                    if (atlasTexture != null)
                        AssetDatabase.AddObjectToAsset(atlasTexture, fontAsset);
                }
            }

            if (material != null)
                AssetDatabase.AddObjectToAsset(material, fontAsset);

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("Created serialized " + assetName + " for Quest.");
        }
    }
}
