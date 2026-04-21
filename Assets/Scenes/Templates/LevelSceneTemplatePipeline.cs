#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.SceneTemplate;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class LevelSceneTemplatePipeline : ISceneTemplatePipeline
{
    private const string DefaultSavePath = "Assets/Scenes/Levels";

    public virtual bool IsValidTemplateForInstantiation(SceneTemplateAsset sceneTemplateAsset)
    {
        return true;
    }

    public virtual void BeforeTemplateInstantiation(SceneTemplateAsset sceneTemplateAsset, bool isAdditive, string sceneName)
    {
    }

    public virtual void AfterTemplateInstantiation(SceneTemplateAsset sceneTemplateAsset, Scene scene, bool isAdditive, string sceneName)
    {
        // Ensure the default directory exists
        if (!Directory.Exists(DefaultSavePath))
        {
            Directory.CreateDirectory(DefaultSavePath);
            AssetDatabase.Refresh();
        }

        // Build the default file path using the scene name
        string defaultFileName = string.IsNullOrEmpty(sceneName) ? "NewLevel" : sceneName;
        string defaultPath = $"{DefaultSavePath}/{defaultFileName}.unity";

        // Open a save panel defaulting to Assets/Scenes/Levels
        string absoluteDefaultDir = Path.GetFullPath(DefaultSavePath);
        string chosenPath = EditorUtility.SaveFilePanel(
            "Save Level Scene",
            absoluteDefaultDir,
            defaultFileName,
            "unity"
        );

        // User cancelled the dialog — leave the scene unsaved
        if (string.IsNullOrEmpty(chosenPath))
        {
            Debug.LogWarning("LevelSceneTemplatePipeline: Save dialog cancelled. Scene was not saved.");
            return;
        }

        // Convert absolute path back to a project-relative path (Assets/...)
        string projectRoot = Path.GetFullPath(Application.dataPath + "/..");
        if (chosenPath.StartsWith(projectRoot))
        {
            chosenPath = chosenPath.Substring(projectRoot.Length + 1); // +1 to remove leading separator
        }

        // Ensure the chosen directory exists (user may have navigated elsewhere)
        string chosenDir = Path.GetDirectoryName(chosenPath);
        if (!string.IsNullOrEmpty(chosenDir) && !Directory.Exists(chosenDir))
        {
            Directory.CreateDirectory(chosenDir);
            AssetDatabase.Refresh();
        }

        // Save and keep the scene open in the editor
        EditorSceneManager.SaveScene(scene, chosenPath);
        AssetDatabase.Refresh();

        Debug.Log($"LevelSceneTemplatePipeline: Scene saved to {chosenPath}");
    }
}
#endif